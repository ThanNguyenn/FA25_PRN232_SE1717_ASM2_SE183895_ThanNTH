using EVServiceCenter.Repositories.ThanNTH.ModelExtensions;
using EVServiceCenter.Repositories.ThanNTH.Models;
using EVServiceCenter.Services.ThanNTH;
using System.Transactions;

namespace EVServiceCenter.GraphQLWebAPI.ThanNTH.GraphQLs;

public class Queries
{
  private readonly IServiceProviders _serviceProviders;

    public Queries(IServiceProviders serviceProviders)
    {
        _serviceProviders = serviceProviders;
    }

    public async Task<List<CenterPartThanNth>> GetCenterPartThanNths()
    {
        return await _serviceProviders.CenterPartThanNthService.GetAllAsync();
    }

    public async Task<CenterPartThanNth> GetCenterPartThanNth(int id)
    {
        return await _serviceProviders.CenterPartThanNthService.GetByIdAsync(id);
    }

    public async Task<PaginationResult<List<CenterPartThanNth>>> SearchWithPaing(CenterPartThanNthSearchRequest centerPartThanNthSearchRequest)
    {
        return await _serviceProviders.CenterPartThanNthService.SaerchWithPagingAsync(centerPartThanNthSearchRequest);
    }

    public async Task<List<PartThanNth>> GetParts()
    {
        return await _serviceProviders.PartThanNthService.GetAllPartsAsync();
    }

    public async Task<List<ServiceCenterHieupt>> GetCenters()
    {
        return await _serviceProviders.ServiceCenterHieuPTService.GetAll();
    }


}
