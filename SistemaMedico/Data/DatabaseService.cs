
using SQLite;
using System.Collections.ObjectModel;

namespace SistemaMedico.Data
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Paciente>().Wait();
        }

        // Guardar paciente
        public Task<int> GuardarPaciente(Paciente paciente)
        {
            return _database.InsertAsync(paciente);
        }

        // Obtener todos los pacientes
        public Task<List<Paciente>> ObtenerPacientes()
        {
            return _database.Table<Paciente>().ToListAsync();
        }
    }
}
