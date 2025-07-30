

using Examen.Application.Interfaces.Repositories;
using Examen.Domain.Entities;
using Examen.Persistence.Base;
using Examen.Persistence.Context;

namespace Examen.Persistence.Repositories
{
    public class FacturasRepository: BaseRepository<Factura>, IFacturasRepository
    {
        public FacturasRepository(ExamenContext context) : base(context)
        {
        }
        
    }
}
