using EVServiceCenter.BlazorWebApp.ThanNTH.Models;
using GraphQL;
using GraphQL.Client.Abstractions;

namespace EVServiceCenter.BlazorWebApp.ThanNTH.GraphQLClients;

public class GraphQLConsumer
{
    private readonly IGraphQLClient _graphQLClient;
    public GraphQLConsumer(IGraphQLClient graphQLClient)
    {
        _graphQLClient = graphQLClient;
    }

    public async Task<List<CenterPartThanNth>> GetCenterPartThanNths()
    {
        var query = @"query CenterPartThanNths {
    centerPartThanNths {
        centerPartThanNthid
        partId
        availableQuantity
        minimumQuantity
        description
        partStatus
        centerId
    }
}
";

        var response = await _graphQLClient.SendQueryAsync<CenterPartThanNthsGraphQlResponse>(query);
        var result = response.Data.centerPartThanNths.ToList();
        return result;
    }

    public async Task<int> CreateCenterPartThanNth(CenterPartThanNth centerPartThanNth)
    {
        try
        {
            var graphQLRequest = new GraphQLRequest()
            {
                Query = @"mutation CreateCenterPartThanNth ($input: CenterPartThanNthInput!){
    createCenterPartThanNth(centerPartThanNth: $input)
}
",
                Variables = new { input = centerPartThanNth }
            };

            var response = await _graphQLClient.SendMutationAsync<CreateCenterPartThanNthGraphQlResponse>(graphQLRequest);
            var result = response.Data.createCenterPartThanNth;
            return result;

        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<int> UpdateCenterPartThanNth(CenterPartThanNth centerPartThanNth)
    {
        try
        {
            var graphQLRequest = new GraphQLRequest()
            {
                Query = @"mutation UpdateCenterPartThanNth ($input: CenterPartThanNthInput!){
    updateCenterPartThanNth(centerPartThanNth: $input)
}
",
                Variables = new { input = centerPartThanNth }
            };

            var response = await _graphQLClient.SendMutationAsync<UpdateCenterPartThanNthGraphQlResponse>(graphQLRequest);
            var result = response.Data.updateCenterPartThanNth;
            return result;

        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<List<PartThanNth>> GetPartThanNths()
    {
        try
        {
            var query = @"query Parts {
        parts {
            partThanNthid
            partName
            price
        }
    }";

            var response = await _graphQLClient.SendQueryAsync<PartThanNthsGraphQlResponse>(query);
            return response.Data.parts.ToList();
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<List<ServiceCenterHieupt>> GetServiceCenterHieupts()
    {
        try
        {
            var query = @"query Centers {
    centers {
        serviceCenterHieuptId
        serviceCenterName
        address
    }
}
";

            var response = await _graphQLClient.SendQueryAsync<ServiceCenterHieuptsGraphQlResponse>(query);
            return response.Data.centers.ToList();
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<CenterPartThanNth> GetCenterPartThanNthById(int id)
    {
        try
        {
            var query = $@"
query {{
    centerPartThanNth(id: {id}) {{
        centerPartThanNthid
        partId
        centerId
        availableQuantity
        minimumQuantity
        description
        partStatus
        isDeleted
        createDate
        updateDate
        center {{
            serviceCenterHieuptId
            serviceCenterName
            address
            status
            timeOpen
            timeClose
            rating
            phoneNumber
            email
            isDeleted
        }}
        part {{
            partThanNthid
            partName
            price
            companyName
            description
        }}
    }}
}}";
            var response = await _graphQLClient.SendQueryAsync<CenterPartThanNthGraphQlResponse>(query);
            return response.Data.centerPartThanNth;
        }
        catch (Exception)
        {

            throw;
        }

    }
}