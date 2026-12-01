// Zadon Estates — Azure Infrastructure
// Deploy: az deployment group create --resource-group rg-zadon-estates-prod --template-file main.bicep --parameters @environments/prod.parameters.json

targetScope = 'resourceGroup'

@description('Environment name: dev, staging, prod')
@allowed(['dev', 'staging', 'prod'])
param environment string

@description('Azure region (must be India region for DPDP compliance)')
@allowed(['centralindia', 'southindia'])
param location string = 'centralindia'

@description('Base name for all resources')
param appName string = 'zadon-estates'

var resourcePrefix = '${appName}-${environment}'
var tags = {
  Application: 'Zadon Estates'
  Environment: environment
  ManagedBy: 'Bicep'
}

// Container Apps Environment
module containerAppsEnv 'modules/container-apps-env.bicep' = {
  name: 'containerAppsEnv'
  params: {
    name: '${resourcePrefix}-env'
    location: location
    tags: tags
  }
}

// PostgreSQL Flexible Server
module postgres 'modules/postgres.bicep' = {
  name: 'postgres'
  params: {
    serverName: '${resourcePrefix}-pg'
    location: location
    tags: tags
    sku: environment == 'prod' ? 'Standard_D4s_v3' : 'Standard_B2ms'
  }
}

// Redis Cache
module redis 'modules/redis.bicep' = {
  name: 'redis'
  params: {
    name: '${resourcePrefix}-redis'
    location: location
    tags: tags
    capacity: environment == 'prod' ? 1 : 0
  }
}

// Key Vault
module keyVault 'modules/keyvault.bicep' = {
  name: 'keyVault'
  params: {
    name: '${resourcePrefix}-kv'
    location: location
    tags: tags
  }
}

// Storage Account (blobs + private docs)
module storage 'modules/storage.bicep' = {
  name: 'storage'
  params: {
    name: replace('${resourcePrefix}st', '-', '')
    location: location
    tags: tags
  }
}
