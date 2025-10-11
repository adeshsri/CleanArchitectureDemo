using MediatR;
using MyAppcoreCA.Interfaces;
using MyAppcoreCA.Models;
using MyApplicationCA.Contracts.Resilience;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApplicationCA.Queries
{
    public record GetSuperHeroDataQuery() : IRequest<List<SuperHeroData>>;
    public class GetSuperHeroDataHanler(IExternalVendorRepository externalVendorRepository) : IRequestHandler<GetSuperHeroDataQuery, List<SuperHeroData>>
    {
        public async Task<List<SuperHeroData>> Handle(GetSuperHeroDataQuery request, CancellationToken cancellationToken)
        {
            //return await resiliencePolicy.ExecuteAsync(async () => { return await externalVendorRepository.GetData(); });
            return await externalVendorRepository.GetData();
        }

    }
}
