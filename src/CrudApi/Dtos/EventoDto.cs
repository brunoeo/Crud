using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CrudApi.Dtos
{
    public class EventoDto
    {
        public int? Id { get; set; }
        public string Nome { get; set; }
        public int? TipoEventoId { get; set; }
    }
}