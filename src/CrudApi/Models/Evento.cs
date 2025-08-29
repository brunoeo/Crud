using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CrudApi.Models
{
    public class Evento
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        // Chave estrangeira
        public int TipoId { get; set; }

        // Propriedade de navegação
        public Tipo Tipo { get; set; }

    }
}