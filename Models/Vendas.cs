using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace NugetSerializarAtributosC_.Models
{
    public class Vendas
    {

        public int Id { get; set; }
        [JsonProperty("Nome")]
        public string Produto { get; set; }
        public decimal Preco { get; set; }
        public DateTime DataVenda { get; set; }

    }
}