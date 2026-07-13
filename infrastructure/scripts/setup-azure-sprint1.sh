#!/usr/bin/env bash
# =============================================================================
# EventSphere — Azure Infrastructure Setup Script
# Sprint 1: Authentication Service
#
# Prerequisites:
#   1. Azure CLI installed: brew install azure-cli
#   2. Logged in: az login
#   3. .NET SDK 8+ installed: brew install --cask dotnet
#   4. RSA key pair generated (see Step 0 below)
#
# Resources created (Student / Free Tier):
#   - Resource Group
#   - Azure SQL Server + Database (Basic, 5 DTU, 2 GB) ~$5/mo
#   - App Service Plan (Free F1, 60 min CPU/day)        $0/mo
#   - App Service (Web App, .NET 8)                     $0/mo
#   - Key Vault (Standard)                              $0–$0.03/mo
#   - Application Insights                              $0 (5 GB/mo free)
#
# Run this script section-by-section — do NOT run as one block.
# =============================================================================

set -euo pipefail

# ─── Configuration — edit these ───────────────────────────────────────────────
LOCATION="eastus"
RESOURCE_GROUP="rg-eventsphere-dev"
SQL_SERVER_NAME="eventsphere-sql-dev"            # globally unique
SQL_DB_NAME="AuthDb"
SQL_ADMIN_USER="esadmin"
SQL_ADMIN_PASSWORD="EventSphere_Azure_2024!"     # min 8 chars, upper+lower+number+symbol
APP_PLAN_NAME="plan-eventsphere-free"
APP_SERVICE_NAME="eventsphere-auth-dev"          # becomes eventsphere-auth-dev.azurewebsites.net
KEY_VAULT_NAME="kv-eventsphere-dev"              # 3-24 chars, globally unique
APP_INSIGHTS_NAME="ai-eventsphere-dev"
DOTNET_RUNTIME="DOTNETCORE|8.0"

# ─── Step 0: Generate RSA Key Pair (LOCAL — run once) ─────────────────────────
# Run this on your development machine. Output is two .pem files.
# The private key goes to Key Vault. The public key can stay in the repo.
# NEVER commit private.pem to git.
step_0_generate_rsa_keys() {
  mkdir -p services/auth-service/src/EventSphere.AuthService.API/keys
  openssl genrsa -out services/auth-service/src/EventSphere.AuthService.API/keys/private.pem 4096
  openssl rsa -in  services/auth-service/src/EventSphere.AuthService.API/keys/private.pem \
              -pubout -out services/auth-service/src/EventSphere.AuthService.API/keys/public.pem
  echo "✅ RSA key pair generated."
  echo "   Private: services/auth-service/src/EventSphere.AuthService.API/keys/private.pem"
  echo "   Public:  services/auth-service/src/EventSphere.AuthService.API/keys/public.pem"
  echo "   ⚠️  Ensure private.pem is in .gitignore BEFORE committing!"
}

# ─── Step 1: Resource Group ────────────────────────────────────────────────────
step_1_resource_group() {
  echo "Creating Resource Group: $RESOURCE_GROUP in $LOCATION..."
  az group create \
    --name     "$RESOURCE_GROUP" \
    --location "$LOCATION"
  echo "✅ Resource Group created."
}

# ─── Step 2: Application Insights ─────────────────────────────────────────────
step_2_app_insights() {
  echo "Creating Application Insights: $APP_INSIGHTS_NAME..."
  az monitor app-insights component create \
    --app              "$APP_INSIGHTS_NAME" \
    --location         "$LOCATION" \
    --resource-group   "$RESOURCE_GROUP" \
    --kind             web \
    --application-type web

  # Capture the connection string for later
  AI_CONNECTION_STRING=$(az monitor app-insights component show \
    --app            "$APP_INSIGHTS_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --query          connectionString \
    --output         tsv)

  echo "✅ Application Insights created."
  echo "   Connection string: $AI_CONNECTION_STRING"
  export AI_CONNECTION_STRING
}

# ─── Step 3: Azure SQL Server + Database ──────────────────────────────────────
step_3_sql_database() {
  echo "Creating Azure SQL Server: $SQL_SERVER_NAME..."
  az sql server create \
    --name            "$SQL_SERVER_NAME" \
    --resource-group  "$RESOURCE_GROUP" \
    --location        "$LOCATION" \
    --admin-user      "$SQL_ADMIN_USER" \
    --admin-password  "$SQL_ADMIN_PASSWORD"

  echo "Allowing Azure services to access SQL Server..."
  az sql server firewall-rule create \
    --server         "$SQL_SERVER_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --name           AllowAzureServices \
    --start-ip-address 0.0.0.0 \
    --end-ip-address   0.0.0.0

  echo "Creating SQL Database (Basic, 5 DTU)..."
  az sql db create \
    --server         "$SQL_SERVER_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --name           "$SQL_DB_NAME" \
    --edition        Basic \
    --capacity       5

  SQL_CONNECTION_STRING="Server=tcp:${SQL_SERVER_NAME}.database.windows.net,1433;Initial Catalog=${SQL_DB_NAME};Persist Security Info=False;User ID=${SQL_ADMIN_USER};Password=${SQL_ADMIN_PASSWORD};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

  echo "✅ Azure SQL created."
  export SQL_CONNECTION_STRING
}

# ─── Step 4: Key Vault ────────────────────────────────────────────────────────
step_4_key_vault() {
  echo "Creating Key Vault: $KEY_VAULT_NAME..."
  az keyvault create \
    --name           "$KEY_VAULT_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --location       "$LOCATION" \
    --sku            standard \
    --enable-rbac-authorization false   # use access policies

  echo "Storing secrets in Key Vault..."

  # Connection string (Key Vault secret names must use hyphens, not colons)
  az keyvault secret set \
    --vault-name "$KEY_VAULT_NAME" \
    --name       "ConnectionStrings--DefaultConnection" \
    --value      "$SQL_CONNECTION_STRING"

  # RSA Private Key PEM content
  # Read the file content and store as a single secret
  PRIVATE_KEY_PEM=$(cat services/auth-service/src/EventSphere.AuthService.API/keys/private.pem)
  az keyvault secret set \
    --vault-name "$KEY_VAULT_NAME" \
    --name       "Jwt--PrivateKeyPem" \
    --value      "$PRIVATE_KEY_PEM"

  PUBLIC_KEY_PEM=$(cat services/auth-service/src/EventSphere.AuthService.API/keys/public.pem)
  az keyvault secret set \
    --vault-name "$KEY_VAULT_NAME" \
    --name       "Jwt--PublicKeyPem" \
    --value      "$PUBLIC_KEY_PEM"

  # Application Insights connection string
  az keyvault secret set \
    --vault-name "$KEY_VAULT_NAME" \
    --name       "ApplicationInsights--ConnectionString" \
    --value      "$AI_CONNECTION_STRING"

  echo "✅ Key Vault created and secrets stored."
}

# ─── Step 5: App Service (Free F1) ────────────────────────────────────────────
step_5_app_service() {
  echo "Creating App Service Plan (Free F1)..."
  az appservice plan create \
    --name           "$APP_PLAN_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --sku            F1 \
    --is-linux

  echo "Creating Web App: $APP_SERVICE_NAME..."
  az webapp create \
    --name           "$APP_SERVICE_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --plan           "$APP_PLAN_NAME" \
    --runtime        "$DOTNET_RUNTIME"

  echo "Enabling System-Assigned Managed Identity..."
  az webapp identity assign \
    --name           "$APP_SERVICE_NAME" \
    --resource-group "$RESOURCE_GROUP"

  # Capture the Principal ID for Key Vault access
  PRINCIPAL_ID=$(az webapp identity show \
    --name           "$APP_SERVICE_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --query          principalId \
    --output         tsv)

  echo "✅ App Service created. Managed Identity: $PRINCIPAL_ID"
  export PRINCIPAL_ID
}

# ─── Step 6: Grant App Service Access to Key Vault ────────────────────────────
step_6_key_vault_access() {
  echo "Granting App Service access to Key Vault secrets..."
  az keyvault set-policy \
    --name            "$KEY_VAULT_NAME" \
    --resource-group  "$RESOURCE_GROUP" \
    --object-id       "$PRINCIPAL_ID" \
    --secret-permissions get list

  echo "✅ Key Vault access policy set."
}

# ─── Step 7: Configure App Service Settings ───────────────────────────────────
step_7_app_settings() {
  KEY_VAULT_URI="https://${KEY_VAULT_NAME}.vault.azure.net/"

  echo "Configuring App Service application settings..."
  az webapp config appsettings set \
    --name           "$APP_SERVICE_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --settings \
      ASPNETCORE_ENVIRONMENT=Production \
      "KeyVault__Uri=${KEY_VAULT_URI}" \
      "Jwt__Issuer=https://auth.eventsphere.com" \
      "Jwt__Audience=eventsphere-api" \
      "Jwt__AccessTokenExpiryMinutes=15" \
      "Jwt__KeyId=eventsphere-key-v1" \
      "Cors__AllowedOrigins__0=https://${APP_SERVICE_NAME}.azurewebsites.net"

  echo "✅ App Service settings configured."
  echo "   Key Vault URI: $KEY_VAULT_URI"
}

# ─── Step 8: Apply EF Core Migration ──────────────────────────────────────────
# Run this AFTER dotnet SDK is installed and from the auth-service directory.
step_8_apply_migration() {
  echo "Applying EF Core migration to Azure SQL..."
  cd services/auth-service

  dotnet ef database update \
    --project src/EventSphere.AuthService.Infrastructure \
    --startup-project src/EventSphere.AuthService.API \
    --connection "$SQL_CONNECTION_STRING"

  echo "✅ Migration applied."
  cd -
}

# ─── Step 9: Build & Deploy ───────────────────────────────────────────────────
step_9_deploy() {
  echo "Publishing .NET application..."
  cd services/auth-service
  dotnet publish src/EventSphere.AuthService.API \
    --configuration Release \
    --output ./publish

  echo "Deploying to Azure App Service..."
  cd publish
  zip -r ../deploy.zip .
  cd ..

  az webapp deploy \
    --name           "$APP_SERVICE_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --src-path       deploy.zip \
    --type           zip

  rm -f deploy.zip
  cd -

  echo "✅ Deployed."
  echo "   URL: https://${APP_SERVICE_NAME}.azurewebsites.net"
}

# ─── Step 10: Verify Deployment ───────────────────────────────────────────────
step_10_verify() {
  APP_URL="https://${APP_SERVICE_NAME}.azurewebsites.net"

  echo "Waiting 30 seconds for app to start..."
  sleep 30

  echo "Checking /health/live..."
  curl -f "${APP_URL}/health/live" && echo "✅ Liveness OK"

  echo "Checking /health/ready (SQL connectivity)..."
  curl -f "${APP_URL}/health/ready" && echo "✅ Readiness OK"

  echo ""
  echo "🚀 EventSphere Auth Service is LIVE!"
  echo "   Swagger:  ${APP_URL}/swagger"
  echo "   Register: POST ${APP_URL}/api/v1/auth/register"
  echo "   Login:    POST ${APP_URL}/api/v1/auth/login"
  echo "   JWKS:     GET  ${APP_URL}/.well-known/jwks.json"
  echo ""
  echo "📱 Update Expo app:"
  echo "   Set EXPO_PUBLIC_API_URL=${APP_URL} in .env.local"
}

# ─── GitHub Actions Secret Setup ──────────────────────────────────────────────
step_github_secrets() {
  echo "Creating GitHub Actions service principal..."
  AZURE_CREDENTIALS=$(az ad sp create-for-rbac \
    --name           "eventsphere-github-actions" \
    --role           contributor \
    --scopes         "/subscriptions/$(az account show --query id -o tsv)/resourceGroups/${RESOURCE_GROUP}" \
    --sdk-auth)

  echo ""
  echo "Add these secrets to your GitHub repo:"
  echo "  Settings → Secrets and variables → Actions → New repository secret"
  echo ""
  echo "Secret name: AZURE_CREDENTIALS"
  echo "Secret value:"
  echo "$AZURE_CREDENTIALS"
  echo ""
  echo "Variable name: AUTH_SERVICE_APP_NAME"
  echo "Variable value: $APP_SERVICE_NAME"
}

# ─── Main — run steps in order ────────────────────────────────────────────────
echo "EventSphere Azure Setup — Sprint 1"
echo "==================================="
echo ""
echo "Run each function manually in order:"
echo "  step_0_generate_rsa_keys"
echo "  step_1_resource_group"
echo "  step_2_app_insights"
echo "  step_3_sql_database"
echo "  step_4_key_vault"
echo "  step_5_app_service"
echo "  step_6_key_vault_access"
echo "  step_7_app_settings"
echo "  step_8_apply_migration    # requires dotnet CLI"
echo "  step_9_deploy             # requires dotnet CLI"
echo "  step_10_verify"
echo "  step_github_secrets       # run last"
