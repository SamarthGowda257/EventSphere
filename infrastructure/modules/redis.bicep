// =============================================================================
// Module: Azure Cache for Redis
//
// Topology designed for EventSphere caching strategy:
// - Basic tier (C0) for dev/test to save costs
// - Standard tier (C2+) for production (replication + HA)
// - Used for: Seat locks (distributed concurrency), Event catalogs, Session data
// - Access controlled via VNet in production (no public endpoint)
// =============================================================================

param resourcePrefix string
param location string
param tags object
param environment string

// Sku Name: Basic (no replication) vs Standard (replication)
var skuName = environment == 'prod' ? 'Standard' : 'Basic'
// Sku Family: C (Basic/Standard) vs P (Premium)
var skuFamily = 'C'
// Sku Capacity: 0 = 250MB (Basic), 2 = 2.5GB (Standard)
var skuCapacity = environment == 'prod' ? 2 : 0

resource redisCache 'Microsoft.Cache/redis@2023-08-01' = {
  name: '${resourcePrefix}-redis'
  location: location
  tags: tags
  properties: {
    sku: {
      name: skuName
      family: skuFamily
      capacity: skuCapacity
    }
    enableNonSslPort: false
    minimumTlsVersion: '1.2'

    // Disable public network access in prod - will be exposed via Private Endpoint
    publicNetworkAccess: environment == 'prod' ? 'Disabled' : 'Enabled'

    redisConfiguration: {
      'maxmemory-policy': 'allkeys-lru'
      'maxfragmentationmemory-reserved': '50'
      'maxmemory-reserved': '50'
    }
  }
}

// ---------------------------------------------------------------------------
// Outputs
// ---------------------------------------------------------------------------

output cacheName string = redisCache.name
output cacheId string = redisCache.id
output hostName string = redisCache.properties.hostName
output sslPort int = redisCache.properties.sslPort
