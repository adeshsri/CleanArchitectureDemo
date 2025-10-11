using MyAppcoreCA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAppcoreCA.Interfaces
{
    public interface IExternalVendorRepository
    {
        Task<List<SuperHeroData>> GetData();
    }
}
