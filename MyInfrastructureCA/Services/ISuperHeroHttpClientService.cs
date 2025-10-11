using MyAppcoreCA.Models;

namespace MyInfrastructureCA.Services
{
    public interface ISuperHeroHttpClientService
    {
        Task<List<SuperHeroData>> GetData();
    }
}