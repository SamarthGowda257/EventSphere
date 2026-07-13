// =============================================================================
// Module: Azure SQL
// Creates: SQL Server + per-service databases
//
// Database-per-service pattern:
// Each microservice gets its own SQL database.
// They all live on the same SQL Server (cost optimization for dev/staging)
// In production at scale, consider separate SQL Servers for critical services.
// =============================================================================

param resourcePrefix string
param location string
param tags object
param environment string
param adminLogin string
@secure()
param adminPassword string

// ---------------------------------------------------------------------------
// SQL Server
// ---------------------------------------------------------------------------

resource sqlServer 'Microsoft.Sql/servers@2023-05-01-preview' = {
  name: '${resourcePrefix}-sql'
  location: location
  tags: tags
  properties: {
    administratorLogin: adminLogin
    administratorLoginPassword: adminPassword
    version: '12.0'

    // Minimum TLS version — security requirement
    minimalTlsVersion: '1.2'

    // Public network access controlled by firewall rules
    publicNetworkAccess: environment == 'prod' ? 'Disabled' : 'Enabled'
  }
}

// Allow Azure services to connect (for dev — remove in prod, use Private Endpoint)
resource allowAzureServices 'Microsoft.Sql/servers/firewallRules@2023-05-01-preview' = if (environment != 'prod') {
  parent: sqlServer
  name: 'AllowAzureServices'
  properties: {
    startIpAddress: '0.0.0.0'
    endIpAddress: '0.0.0.0'
  }
}

// ---------------------------------------------------------------------------
// Per-service databases
// SKU: Basic (5 DTU) in dev, General Purpose (4 vCores) in prod
//
// Why not one database for all services?
// - Independent scaling: BookingDb needs more DTUs during events
// - Schema isolation: changes to EventDb can't break BookingDb
// - Independent backups and point-in-time recovery
// ---------------------------------------------------------------------------

var skuName = environment == 'prod' ? 'GP_Gen5_4' : 'Basic'
var skuTier = environment == 'prod' ? 'GeneralPurpose' : 'Basic'
var skuFamily = environment == 'prod' ? 'Gen5' : null
var skuCapacity = environment == 'prod' ? 4 : 5

var databases = [
  'AuthDb'
  'UserDb'
  'EventDb'
  'BookingDb'
  'PaymentDb'
  'AnalyticsDb'
]

resource serviceDatabases 'Microsoft.Sql/servers/databases@2023-05-01-preview' = [for dbName in databases: {
  parent: sqlServer
  name: dbName
  location: location
  tags: tags
  sku: {
    name: skuName
    tier: skuTier
    family: skuFamily
    capacity: skuCapacity
  }
  properties: {
    collation: 'SQL_Latin1_General_CP1_CI_AS'
    maxSizeBytes: environment == 'prod' ? 107374182400 : 2147483648  // 100GB prod, 2GB dev

    // Zone redundancy in production for high availability
    zoneRedundant: environment == 'prod'

    // Backup retention
    requestedBackupStorageRedundancy: environment == 'prod' ? 'Geo' : 'Local'
  }
}]

// ---------------------------------------------------------------------------
// Outputs
// ---------------------------------------------------------------------------

output serverFqdn string = sqlServer.properties.fullyQualifiedDomainName
output serverId string = sqlServer.id
