using PacientesApi.Modelos;

namespace PacientesApi.DomainServices
{
    public class PacienteDomainService
    {
        public (bool esValido, string mensaje) Validar(Paciente paciente)
        {
            if (string.IsNullOrWhiteSpace(paciente.NombreCompleto))
                return (false, "El  espacio de nombre no puede estar vacio.");

            if (string.IsNullOrWhiteSpace(paciente.NumeroIdentidad))
                return (false, "El numero de identidad no puede estar vacio.");

            if (paciente.NumeroIdentidad.Length != 13)
                return (false, "El numero de identidad debe tener exactamente 13 caracteres.");

            if (string.IsNullOrWhiteSpace(paciente.Telefono))
                return (false, "El telefono no puede estar vacio.");

            if (paciente.Telefono.Length < 8)
                return (false, "El telefono debe tener al menos 8 digitos.");

            if (paciente.FechaNacimiento > DateTime.Now)
                return (false, "La fecha de nacimiento esta incorrecta.");

            return (true, "OK");
        }
    }
}