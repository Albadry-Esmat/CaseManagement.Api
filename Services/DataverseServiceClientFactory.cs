using CaseManagement.Api.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.PowerPlatform.Dataverse.Client;
using Microsoft.Xrm.Sdk;

namespace CaseManagement.Api.Services;

public class DataverseServiceClientFactory
{
    private readonly IOrganizationService _service;

    public DataverseServiceClientFactory(
        IOptions<DataverseOptions> options)
    {
        var dataverseOptions = options.Value;

        if (string.IsNullOrWhiteSpace(dataverseOptions.Url))
        {
            throw new InvalidOperationException(
                "Dataverse:Url is missing.");
        }

        if (string.IsNullOrWhiteSpace(dataverseOptions.ClientId))
        {
            throw new InvalidOperationException(
                "Dataverse:ClientId is missing.");
        }

        if (string.IsNullOrWhiteSpace(dataverseOptions.ClientSecret))
        {
            throw new InvalidOperationException(
                "Dataverse:ClientSecret is missing.");
        }

        if (string.IsNullOrWhiteSpace(dataverseOptions.TenantId))
        {
            throw new InvalidOperationException(
                "Dataverse:TenantId is missing.");
        }

        var connectionString =
            "AuthType=ClientSecret;" +
            $"Url={dataverseOptions.Url};" +
            $"ClientId={dataverseOptions.ClientId};" +
            $"ClientSecret={dataverseOptions.ClientSecret};" +
            $"TenantId={dataverseOptions.TenantId};" +
            "RequireNewInstance=false;";

        var serviceClient =
            new ServiceClient(connectionString);

        if (!serviceClient.IsReady)
        {
            throw new InvalidOperationException(
                $"Failed to connect to Dataverse: " +
                $"{serviceClient.LastError}");
        }

        _service = serviceClient;
    }

    public IOrganizationService Create()
    {
        return _service;
    }
}