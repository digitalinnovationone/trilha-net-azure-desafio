targetScope = 'subscription'

@minLength(1)
@maxLength(64)
@description('Name of the environment that can be used as part of naming resource convention')
param environmentName string

@minLength(1)
@description('Primary location for all resources')
param location string

// Optional parameters
@description('Principal ID of the user')
param principalId string = ''

// Tags to be applied to all resources
var tags = {
  'azd-env-name': environmentName
}

var resourceToken = toLower(uniqueString(subscription().id, environmentName, location))

// Create resource group
resource rg 'Microsoft.Resources/resourceGroups@2021-04-01' = {
  name: 'rg-${environmentName}'
  location: location
  tags: tags
}

// Deploy core infrastructure
module resources 'core/main.bicep' = {
  name: 'resources'
  scope: rg
  params: {
    environmentName: environmentName
    location: location
    principalId: principalId
    resourceToken: resourceToken
  }
}

// Outputs
output AZURE_LOCATION string = location
output AZURE_TENANT_ID string = tenant().tenantId
output RESOURCE_GROUP_NAME string = rg.name
output API_BASE_URL string = resources.outputs.API_BASE_URL
output DATABASE_CONNECTION_STRING string = resources.outputs.DATABASE_CONNECTION_STRING
output STORAGE_ACCOUNT_CONNECTION_STRING string = resources.outputs.STORAGE_ACCOUNT_CONNECTION_STRING
