using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Morph.Contracts.Service;

namespace Morph.DataAccess.Abstractions.Repositories
{
    public interface IFacilityTypeRepository
    {
        Task<IEnumerable<FacilityType>> GetByParentId(int parentId);
    }
}
