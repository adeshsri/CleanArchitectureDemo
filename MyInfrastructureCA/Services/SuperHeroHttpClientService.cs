using MyAppcoreCA.Interfaces;
using MyAppcoreCA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MyInfrastructureCA.Services
{
    public class SuperHeroHttpClientService(HttpClient httpClient) : ISuperHeroHttpClientService
    {
        public async Task<List<SuperHeroData>> GetData()
        {
            return await httpClient.GetFromJsonAsync<List<SuperHeroData>>("SuperHero");
        }
    }
}
