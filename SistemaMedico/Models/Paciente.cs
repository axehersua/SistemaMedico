
using SQLite;

namespace SistemaMedico
{
    public class Paciente
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string Cedula { get; set; } = "";

        public DateTime FechaNacimiento { get; set; }

        public string Telefono { get; set; } = "";
        public string MedicoAsignado { get; set; } = "";
    }
}


