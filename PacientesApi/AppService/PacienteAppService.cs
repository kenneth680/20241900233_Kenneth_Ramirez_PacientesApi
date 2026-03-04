using PacientesApi.Modelos;
using PacientesApi.DomainServices;

namespace PacientesApi.AppServices
{
    public class PacienteAppService
    {
        private readonly PacienteDomainService _domainService;

        // Lista con pacientes 
        private static List<Paciente> _pacientes = new List<Paciente>
        {
            new Paciente
            {
                Id = 1,
                NombreCompleto = "Kenneth Edgardo Ramirez",
                NumeroIdentidad = "0313200600455",
                FechaNacimiento = new DateTime(2006, 1, 16),
                Telefono = "338601599",
                Activo = true
            },
            new Paciente
            {
                Id = 2,
                NombreCompleto = "Chauder Morazan ",
                NumeroIdentidad = "0313123456789",
                FechaNacimiento = new DateTime(1985, 8, 22),
                Telefono = "99261617",
                Activo = true
            },
            new Paciente
            {
                Id = 3,
                NombreCompleto = "Juan Orlando Hernandez",
                NumeroIdentidad = "0101200098765",
                FechaNacimiento = new DateTime(1968, 10, 28),
                Telefono = "97259189",
                Activo = false
            }
        };

        public PacienteAppService(PacienteDomainService domainService)
        {
            _domainService = domainService;
        }

        public List<Paciente> ObtenerTodos()
        {
            return _pacientes;
        }

        // Obtener paciente por ID
        public Paciente ObtenerPorId(int id)
        {
            return _pacientes.FirstOrDefault(p => p.Id == id);
        }

        // Agregar nuevo paciente
        public (bool exito, string mensaje) Agregar(Paciente paciente)
        {
            var (esValido, mensaje) = _domainService.Validar(paciente);
            if (!esValido) return (false, mensaje);

            paciente.Id = _pacientes.Count > 0 ? _pacientes.Max(p => p.Id) + 1 : 1;
            _pacientes.Add(paciente);
            return (true, "Paciente agregado correctamente.");
        }

        // Actualizar paciente existente
        public (bool exito, string mensaje) Actualizar(int id, Paciente paciente)
        {
            var existente = _pacientes.FirstOrDefault(p => p.Id == id);
            if (existente == null) return (false, "Paciente no encontrado.");

            var (esValido, mensaje) = _domainService.Validar(paciente);
            if (!esValido) return (false, mensaje);

            existente.NombreCompleto = paciente.NombreCompleto;
            existente.NumeroIdentidad = paciente.NumeroIdentidad;
            existente.FechaNacimiento = paciente.FechaNacimiento;
            existente.Telefono = paciente.Telefono;
            existente.Activo = paciente.Activo;
            return (true, "Paciente actualizado correctamente.");
        }

        // Eliminar paciente
        public (bool exito, string mensaje) Eliminar(int id)
        {
            var existente = _pacientes.FirstOrDefault(p => p.Id == id);
            if (existente == null) return (false, "Paciente no encontrado.");

            _pacientes.Remove(existente);
            return (true, "Paciente eliminado correctamente.");
        }
    }
}