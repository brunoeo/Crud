using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CrudApi.Models
{
    public class Tipo
    {
        public int Id { get; set; }
        public string Descricao { get; set; }

        // Relacionamento 1:N com Evento
        public ICollection<Evento> Eventos { get; set; }
    }
}