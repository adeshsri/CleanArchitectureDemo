using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyAppcoreCA.Models;
using MyApplicationCA.Queries;

namespace MyApiCA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExternalVendorController(IMediator mediatR) : ControllerBase
    {
        [HttpGet("GetSuperHero")]
        public async Task<IActionResult> GetSuperHeroData()
        {
            var result = await mediatR.Send(new GetSuperHeroDataQuery());
            return Ok(result);

        }

       
    }
}
