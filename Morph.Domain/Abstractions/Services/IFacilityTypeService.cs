using Morph.Contracts.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Morph.Domain.Abstractions.Services
{
    public interface IFacilityTypeService
    {
        Task<IEnumerable<FacilityType>> GetCore();

        Task<IEnumerable<FacilityType>> GetByParentId(int parentId);   
    }
}
