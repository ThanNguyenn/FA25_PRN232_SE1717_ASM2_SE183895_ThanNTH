using EVServiceCenter.Repositories.ThanNTH.Models;
using EVServiceCenter.Services.ThanNTH;

namespace EVServiceCenter.GraphQLWebAPI.ThanNTH.GraphQLs;

public class Mutations
{
    private readonly IServiceProviders _serviceProviders;

    public Mutations(IServiceProviders serviceProviders)
    {
        _serviceProviders = serviceProviders;
    }

    public async Task<int> CreateCenterPartThanNth(CenterPartThanNth centerPartThanNth)
    {
        return await _serviceProviders.CenterPartThanNthService.CreateAsync(centerPartThanNth);
    }

    public async Task<int> UpdateCenterPartThanNth(CenterPartThanNth centerPartThanNth)
    {
        return await _serviceProviders.CenterPartThanNthService.UpdateAsync(centerPartThanNth);
    }

    public async Task<bool> DeleteCenterPartThanNth(int id)
    {
        return await _serviceProviders.CenterPartThanNthService.DeleteAsync(id);
    }
}
