using PRUEBA1_HUGO_NUÑEZ_UNIDAD_II.Entities;

namespace PRUEBA1_HUGO_NUÑEZ_UNIDAD_II.DomainService

{
    public class PacienteDomainService
    {
        public void ValidarPaciente(Paciente paciente)
        {
            // Validaciones de que los cosos no esten vacios

            //nombre
            if (string.IsNullOrWhiteSpace(paciente.NombreCompleto))
                throw new Exception("El nombre o puede estar vacio");

            //identidad
            if (string.IsNullOrWhiteSpace(paciente.NumeroIdentidad)
                || paciente.NumeroIdentidad.Length != 13)
                throw new Exception("El numero de identidad debe tener 13 caracteres y sin guiones!!!!");

            // phone
            if (string.IsNullOrWhiteSpace(paciente.Telefono)
                || paciente.Telefono.Length < 8)
                throw new Exception("El telefono debe estar completo y tener minimo 8 digitos ");

            // fecha
            if (paciente.FechaNacimiento > DateTime.Now)
                throw new Exception("La fecha de nacimiento no puede ser mayor a la actual");
        }















    }
}
