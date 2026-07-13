// =============================================================================
// Module: Azure Key Vault
//
// Security design:
// - All services use Managed Identity to access Key Vault — no credentials
// - Key Vault Firewall allows only specific IPs/VNets in production
// - Soft delete + purge protection — prevents accidental secret deletion
// - Diagnostic logs sent to Log Analytics (audit who accessed what secret)
// =============================================================================

param resourcePrefix string
param location string
param tags object
param environment string

// Current deployment principal (GitHub Actions Managed Identity)
// Needs Key Vault Administrator to set secrets during deployment
param deploymentPrincipalId string = ''

resource keyVault 'Microsoft.KeyVault/vaults@2023-07-01' = {
  name: '${resourcePrefix}-kv'
  location: location
  tags: tags
  properties: {
    tenantId: subscription().tenantId
    sku: {
      family: 'A'
      name: 'standard'
    }

    // RBAC model over Access Policies — more granular, better audit trail
    enableRbacAuthorization: true

    // Soft delete — 90 days retention (mandatory, cannot be disabled)
    enableSoftDelete: true
    softDeleteRetentionInDays: 90

    // Purge protection — prevents even admins from permanently deleting secrets
    // Enable in production; disable in dev for easier cleanup
    enablePurgeProtection: environment == 'prod'

    // Network rules — restrict in production
    networkAcls: {
      bypass: 'AzureServices'
      defaultAction: environment == 'prod' ? 'Deny' : 'Allow'
      ipRules: []
      virtualNetworkRules: []
    }
  }
}

// Grant deployment principal the ability to manage secrets during CI/CD
resource deploymentRoleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = if (!empty(deploymentPrincipalId)) {
  name: guid(keyVault.id, deploymentPrincipalId, 'KeyVaultSecretsOfficer')
  scope: keyVault
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'b86a8fe4-44ce-4948-aee5-eccb2c155cd7') // Key Vault Secrets Officer
    principalId: deploymentPrincipalId
    principalType: 'ServicePrincipal'
  }
}

output vaultUri string = keyVault.properties.vaultUri
output vaultId string = keyVault.id
output vaultName string = keyVault.name
