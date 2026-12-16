using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Ulesannete.Core.Domain;
using Ulesannete.Core.Dto;

namespace Ulesannete.Core.ServiceInterface
{
    public interface IHaldurServices
    {
        Task<Haldur> Create(HaldurDto dto);
        Task<Haldur> Details(Guid id);
        Task<Haldur> Update(HaldurDto dto);
        Task<Haldur> Delete(Guid id);
    }
}
