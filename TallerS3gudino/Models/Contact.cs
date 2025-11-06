using System;

namespace TallerS3gudino.Models
{
    public class Contact
    {
        public string IdentificationType { get; set; }
        public string CI { get; set; }
        public string RUC { get; set; }
        public string Pasaporte { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public DateTime Fecha { get; set; }
        public string Correo { get; set; }
        public decimal Salario { get; set; }
    }
}