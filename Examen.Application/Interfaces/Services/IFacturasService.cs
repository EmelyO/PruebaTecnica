

using Examen.Application.Dtos;
using Examen.Domain.Entities;

namespace Examen.Application.Interfaces.Services
{
    public interface IFacturasService : IBaseService<Factura, AddFacturaDto, UpdateFacturaDto>
    {
    }
}
