// =============================================================================
// EventSphere — Main Bicep Template
// Deploys the complete Azure infrastructure for EventSphere
//
// Architecture:
// - Bicep is Azure-native IaC (compiles to ARM, no state file management)
// - Modules provide reusability and clear separation of concerns
// - Parameters vary by environment (dev vs prod)
// - All sensitive values are stored in Key Vault — never hardcoded
//
// Deployment:
//   az login
//   az group create --name eventsphere-rg-dev --location eastus
//   az deployment group create \
//     --resource-group eventsphere-rg-dev \
//     --template-file main.bicep \
//     --parameters @parameters/dev.parameters.json
// =============================================================================

targetScope = 'resourceGroup'

// ---------------------------------------------------------------------------
// Parameters
// ---------------------------------------------------------------------------

@description('Environment name (dev, staging, prod)')
@allowed(['dev', 'staging', 'prod'])
param environment string

@description('Azure region for all resources')
param location string = resourceGroup().location

@description('Project name prefix for resource naming')
param projectName string = 'eventsphere'

@description('SQL Server administrator login')
param sqlAdminLogin string

@description('SQL Server administrator password — stored in Key Vault after deployment')
@secure()
param sqlAdminPassword string

@description('Application Insights connection string — populated by appinsights module')
param appInsightsConnectionString string = ''

// ---------------------------------------------------------------------------
// Variables — resource naming convention
// Follows Azure naming conventions: {project}-{environment}-{resource}
// ---------------------------------------------------------------------------

var resourcePrefix = '${projectName}-${environment}'
var tags = {
  Project: 'EventSphere'
  Environment: environment
  ManagedBy: 'Bicep'
  CreatedAt: utcNow('yyyy-MM-dd')
}

// ---------------------------------------------------------------------------
// Modules
// ---------------------------------------------------------------------------

// 1. Application Insights & Log Analytics (deploy first — other services reference it)
module monitoring 'modules/appinsights.bicep' = {
  name: 'monitoring'
  params: {
    resourcePrefix: resourcePrefix
    location: location
    tags: tags
  }
}

// 2. Key Vault (deploy second — referenced by all services for secrets)
module keyVault 'modules/keyvault.bicep' = {
  name: 'keyvault'
  params: {
    resourcePrefix: resourcePrefix
    location: location
    tags: tags
    environment: environment
  }
}

// 3. Azure SQL Server (shared SQL server, separate databases per service)
module sql 'modules/sql.bicep' = {
  name: 'sql'
  params: {
    resourcePrefix: resourcePrefix
    location: location
    tags: tags
    environment: environment
    adminLogin: sqlAdminLogin
    adminPassword: sqlAdminPassword
  }
}

// 4. Azure Cache for Redis
module redis 'modules/redis.bicep' = {
  name: 'redis'
  params: {
    resourcePrefix: resourcePrefix
    location: location
    tags: tags
    environment: environment
  }
}

// 5. Azure Service Bus
module serviceBus 'modules/servicebus.bicep' = {
  name: 'servicebus'
  params: {
    resourcePrefix: resourcePrefix
    location: location
    tags: tags
    environment: environment
  }
}

// 6. Azure Container Apps Environment (hosts all microservices)
module containerApps 'modules/containerapp.bicep' = {
  name: 'containerApps'
  params: {
    resourcePrefix: resourcePrefix
    location: location
    tags: tags
    environment: environment
    logAnalyticsWorkspaceId: monitoring.outputs.logAnalyticsWorkspaceId
  }
}

// ---------------------------------------------------------------------------
// Outputs — referenced by GitHub Actions for deployment
// ---------------------------------------------------------------------------

output containerAppsEnvironmentId string = containerApps.outputs.environmentId
output keyVaultUri string = keyVault.outputs.vaultUri
output appInsightsConnectionString string = monitoring.outputs.connectionString
output sqlServerFqdn string = sql.outputs.serverFqdn
output serviceBusNamespace string = serviceBus.outputs.namespaceName
output redisCacheName string = redis.outputs.cacheName
