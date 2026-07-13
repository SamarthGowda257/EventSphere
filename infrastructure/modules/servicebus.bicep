// =============================================================================
// Module: Azure Service Bus
//
// Topology designed for EventSphere event-driven architecture:
// - Topics (not Queues) used for publish-subscribe pattern
// - Multiple subscriptions per topic (each service = one subscription)
// - SQL filters route messages to correct subscriptions
// - Dead-letter queues enabled for failed message handling
// - Premium tier in production for VNet integration + geo-DR
//
// Topics:
// - booking-events    (published by Booking Service)
// - payment-events    (published by Payment Service)
// - event-events      (published by Event Service)
// - user-events       (published by User Service)
// =============================================================================

param resourcePrefix string
param location string
param tags object
param environment string

// Standard tier has topics; Premium adds VNet integration, geo-DR
var skuName = environment == 'prod' ? 'Premium' : 'Standard'

resource serviceBusNamespace 'Microsoft.ServiceBus/namespaces@2022-10-01-preview' = {
  name: '${resourcePrefix}-sb'
  location: location
  tags: tags
  sku: {
    name: skuName
    tier: skuName
    capacity: environment == 'prod' ? 2 : 1
  }
  properties: {
    minimumTlsVersion: '1.2'
    // Disable local auth in production — use Managed Identity only
    disableLocalAuth: environment == 'prod'
    zoneRedundant: environment == 'prod'
  }
}

// ---------------------------------------------------------------------------
// Topics
// ---------------------------------------------------------------------------

resource bookingEventsTopic 'Microsoft.ServiceBus/namespaces/topics@2022-10-01-preview' = {
  parent: serviceBusNamespace
  name: 'booking-events'
  properties: {
    defaultMessageTimeToLive: 'P7D'  // 7 days TTL
    duplicateDetectionHistoryTimeWindow: 'PT10M'
    enableBatchedOperations: true
    enableDuplicateDetection: true
    maxSizeInMegabytes: 5120
  }
}

resource paymentEventsTopic 'Microsoft.ServiceBus/namespaces/topics@2022-10-01-preview' = {
  parent: serviceBusNamespace
  name: 'payment-events'
  properties: {
    defaultMessageTimeToLive: 'P7D'
    duplicateDetectionHistoryTimeWindow: 'PT10M'
    enableBatchedOperations: true
    enableDuplicateDetection: true
    maxSizeInMegabytes: 5120
  }
}

resource eventEventsTopic 'Microsoft.ServiceBus/namespaces/topics@2022-10-01-preview' = {
  parent: serviceBusNamespace
  name: 'event-events'
  properties: {
    defaultMessageTimeToLive: 'P7D'
    enableBatchedOperations: true
    maxSizeInMegabytes: 5120
  }
}

resource userEventsTopic 'Microsoft.ServiceBus/namespaces/topics@2022-10-01-preview' = {
  parent: serviceBusNamespace
  name: 'user-events'
  properties: {
    defaultMessageTimeToLive: 'P7D'
    enableBatchedOperations: true
    maxSizeInMegabytes: 5120
  }
}

// ---------------------------------------------------------------------------
// Subscriptions for booking-events topic
// ---------------------------------------------------------------------------

resource paymentServiceSubscription 'Microsoft.ServiceBus/namespaces/topics/subscriptions@2022-10-01-preview' = {
  parent: bookingEventsTopic
  name: 'payment-service'
  properties: {
    deadLetteringOnMessageExpiration: true
    maxDeliveryCount: 5    // Retry up to 5 times before dead-lettering
    lockDuration: 'PT1M'  // 1 minute processing lock
    enableBatchedOperations: true
  }
}

resource notificationServiceBookingSubscription 'Microsoft.ServiceBus/namespaces/topics/subscriptions@2022-10-01-preview' = {
  parent: bookingEventsTopic
  name: 'notification-service'
  properties: {
    deadLetteringOnMessageExpiration: true
    maxDeliveryCount: 10  // Notifications are best-effort — more retries
    lockDuration: 'PT1M'
    enableBatchedOperations: true
  }
}

resource analyticsServiceBookingSubscription 'Microsoft.ServiceBus/namespaces/topics/subscriptions@2022-10-01-preview' = {
  parent: bookingEventsTopic
  name: 'analytics-service'
  properties: {
    deadLetteringOnMessageExpiration: true
    maxDeliveryCount: 10
    lockDuration: 'PT2M'
    enableBatchedOperations: true
  }
}

// ---------------------------------------------------------------------------
// Subscriptions for payment-events topic
// ---------------------------------------------------------------------------

resource bookingServicePaymentSubscription 'Microsoft.ServiceBus/namespaces/topics/subscriptions@2022-10-01-preview' = {
  parent: paymentEventsTopic
  name: 'booking-service'
  properties: {
    deadLetteringOnMessageExpiration: true
    maxDeliveryCount: 5
    lockDuration: 'PT1M'
    enableBatchedOperations: true
  }
}

// ---------------------------------------------------------------------------
// Outputs
// ---------------------------------------------------------------------------

output namespaceName string = serviceBusNamespace.name
output namespaceId string = serviceBusNamespace.id
output serviceBusEndpoint string = serviceBusNamespace.properties.serviceBusEndpoint
