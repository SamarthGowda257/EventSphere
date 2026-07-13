// =============================================================================
// Module: Azure Container Apps Environment
//
// Role: Serverless microservices hosting
// - Manages the shared network and Dapr capabilities for all Container Apps
// - Replaces AKS (Kubernetes) to reduce operational overhead
// - Scales services independently, down to zero
// - Integrates with Log Analytics for centralized logging
// =============================================================================

param resourcePrefix string
param location string
param tags object
param environment string
param logAnalyticsWorkspaceId string

// ---------------------------------------------------------------------------
// Managed Environment
// ---------------------------------------------------------------------------

resource containerAppEnv 'Microsoft.App/managedEnvironments@2023-05-01' = {
  name: '${resourcePrefix}-cae'
  location: location
  tags: tags
  properties: {
    appLogsConfiguration: {
      destination: 'log-analytics'
      logAnalyticsConfiguration: {
        customerId: reference(logAnalyticsWorkspaceId, '2022-10-01').customerId
        sharedKey: listKeys(logAnalyticsWorkspaceId, '2022-10-01').primarySharedKey
      }
    }
    // Zone redundancy for production
    zoneRedundant: environment == 'prod'
  }
}

// ---------------------------------------------------------------------------
// Outputs
// ---------------------------------------------------------------------------

output environmentId string = containerAppEnv.id
output environmentName string = containerAppEnv.name
output defaultDomain string = containerAppEnv.properties.defaultDomain
