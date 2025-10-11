using MyAppcoreCA.Interfaces;
using MyAppcoreCA.Models;
using MyInfrastructureCA.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyInfrastructureCA.Repositories
{
    public class ExternalVendorRepository(ISuperHeroHttpClientService superHeroHttpClientService) : IExternalVendorRepository
    {
        public async Task<List<SuperHeroData>> GetData()
        {
            return await superHeroHttpClientService.GetData();
        }
    }
}
