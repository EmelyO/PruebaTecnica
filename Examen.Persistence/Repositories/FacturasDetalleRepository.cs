

using Examen.Application.Interfaces.Repositories;
using Examen.Domain.Entities;
using Examen.Persistence.Base;
using Examen.Persistence.Context;

namespace Examen.Persistence.Repositories
{
    public class FacturasDetalleRepository : BaseRepository<DetalleFactura>, IFacturasDetalleRepository
    {
        public FacturasDetalleRepository(ExamenContext context) : base(context)
        {
        }
    }
}
