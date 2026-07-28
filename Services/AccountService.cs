using CaseManagement.Api.Models;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace CaseManagement.Api.Services;

public class AccountService
{
    private readonly IOrganizationService _organizationService;

    public AccountService(
        DataverseServiceClientFactory factory)
    {
        _organizationService = factory.Create();
    }

    public async Task<IEnumerable<AccountDto>> GetAllAsync()
    {
        var query = new QueryExpression("account")
        {
            ColumnSet = new ColumnSet(
                "name",
                "accountnumber")
        };

        var result =
            await Task.Run(() =>
                _organizationService.RetrieveMultiple(query));

        return result.Entities.Select(account => new AccountDto
        {
            Id = account.Id,

            Name = account.GetAttributeValue<string>(
                "name"),

            AccountNumber = account.GetAttributeValue<string>(
                "accountnumber")
        });
    }
}