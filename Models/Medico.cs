using ConsultorioAPI.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Text.Json.Serialization;

namespace ConsultorioAPI.Models
{
    public class Medico
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string CRM { get; set; }
        public int ConsultorioId { get; set; }
        public Consultorio? Consultorio { get; set; }
    }
}