
using SQLite;
using System.Collections.ObjectModel;

namespace SistemaMedico
{
    public partial class MainPage : ContentPage
    {
        private SQLiteAsyncConnection? _database;

        private ObservableCollection<Paciente> _pacientes;

        public MainPage()
        {
            InitializeComponent();

            _pacientes = new ObservableCollection<Paciente>();

            ListViewPacientes.ItemsSource = _pacientes;

            InicializarBaseDatos();
        }

        private async void InicializarBaseDatos()
        {
            try
            {
                var rutaBaseDatos = Path.Combine(
                    FileSystem.AppDataDirectory,
                    "pacientes.db"
                );

                _database = new SQLiteAsyncConnection(rutaBaseDatos);

                await _database.CreateTableAsync<Paciente>();

                await CargarPacientes();
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    $"Error al inicializar base de datos: {ex.Message}",
                    "OK"
                );
            }
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            try
            {
                if (_database == null)
                {
                    await DisplayAlert("Error", "La base de datos no está lista.", "OK");
                    return;
                }

                // Validar campos obligatorios
                if (string.IsNullOrWhiteSpace(EntryNombre.Text) ||
                    string.IsNullOrWhiteSpace(EntryApellido.Text) ||
                    string.IsNullOrWhiteSpace(EntryCedula.Text) ||
                    PickerMedico.SelectedItem == null)
                {
                    await DisplayAlert(
                        "Error",
                        "Por favor complete todos los campos obligatorios",
                        "OK"
                    );
                    return;
                }

                // Crear nuevo paciente
                var nuevoPaciente = new Paciente
                {
                    Nombre = EntryNombre.Text,
                    Apellido = EntryApellido.Text,
                    Cedula = EntryCedula.Text,
                    FechaNacimiento = DatePickerNacimiento.Date ?? DateTime.Today,
                    Telefono = EntryTelefono.Text ?? "",
                    MedicoAsignado = PickerMedico.SelectedItem.ToString() ?? ""
                };

                // Guardar en SQLite
                await _database.InsertAsync(nuevoPaciente);

                // Actualizar la lista
                _pacientes.Add(nuevoPaciente);

                await DisplayAlert(
                    "Éxito",
                    "Paciente guardado correctamente",
                    "OK"
                );

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    $"Error al guardar: {ex.Message}",
                    "OK"
                );
            }
        }

        private void OnLimpiarClicked(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            EntryNombre.Text = "";
            EntryApellido.Text = "";
            EntryCedula.Text = "";
            EntryTelefono.Text = "";

            DatePickerNacimiento.Date = DateTime.Today;

            PickerMedico.SelectedItem = null;
        }

        private async void OnVerPacientesClicked(object sender, EventArgs e)
        {
            await CargarPacientes();

            await DisplayAlert(
                "Información",
                $"Total de pacientes: {_pacientes.Count}",
                "OK"
            );
        }

        private async Task CargarPacientes()
        {
            try
            {
                if (_database != null)
                {
                    var pacientes = await _database
                        .Table<Paciente>()
                        .ToListAsync();

                    _pacientes.Clear();

                    foreach (var paciente in pacientes)
                    {
                        _pacientes.Add(paciente);
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    $"Error al cargar pacientes: {ex.Message}",
                    "OK"
                );
            }
        }
    }
}
