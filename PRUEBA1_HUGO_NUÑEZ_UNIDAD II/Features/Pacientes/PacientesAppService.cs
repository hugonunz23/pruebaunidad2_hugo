using PRUEBA1_HUGO_NUÑEZ_UNIDAD_II.DomainService;
using PRUEBA1_HUGO_NUÑEZ_UNIDAD_II.Entities;

namespace PRUEBA_UNI2_HUGO_NUÑEZ.Features.Pacientes
{
    public class PacientesAppService
    {
        private List<Paciente> pacientes;
        private readonly PacienteDomainService domainService;

        // BOB
        public PacientesAppService()
        {
            domainService = new PacienteDomainService();

            //lista
            pacientes = new List<Paciente>()
            {
                new Paciente
                {
                    Id = 1,
                    NombreCompleto = "Cristiano Ronaldo Dos Santos Aveiro",
                    NumeroIdentidad = "0301200624534",
                    FechaNacimiento = new DateTime(2006,10,1),
                    Telefono = "99366688",
                    Activo = true
                },
                new Paciente
                {
                    Id = 2,
                    NombreCompleto = "Levi Ackerman",
                    NumeroIdentidad = "0301199812345",
                    FechaNacimiento = new DateTime(1998,5,10),
                    Telefono = "81918919",
                    Activo = true
                },
                new Paciente
                {
                    Id = 3,
                    NombreCompleto = "Roberto Gomez Bolaños",
                    NumeroIdentidad = "0301200612345",
                    FechaNacimiento = new DateTime(2006,3,15),
                    Telefono = "75576236",
                    Activo = true
                }
            };
        }

        //retornar lista
        public List<Paciente> ObtenerPacientes()
        {
            return pacientes;
        }

        //id
        public Paciente? ObtenerPacientePorId(int id)
        {
            return pacientes.FirstOrDefault(x => x.Id == id);
        }

        //agg
        public void AgregarPaciente(Paciente paciente)
        {
            domainService.ValidarPaciente(paciente);
            paciente.Id = pacientes.Max(x => x.Id) + 1;

            pacientes.Add(paciente);
        }

        //f5
        public void ActualizarPaciente(Paciente paciente)
        {
            domainService.ValidarPaciente(paciente);

            var pacienteExistente = pacientes.FirstOrDefault(x => x.Id == paciente.Id);

            if (pacienteExistente == null)
                throw new Exception("Paciente no encontrado ");

            pacienteExistente.NombreCompleto = paciente.NombreCompleto;
            pacienteExistente.NumeroIdentidad = paciente.NumeroIdentidad;
            pacienteExistente.FechaNacimiento = paciente.FechaNacimiento;
            pacienteExistente.Telefono = paciente.Telefono;
            pacienteExistente.Activo = paciente.Activo;
        }

        //eliminar
        public void EliminarPaciente(int id)
        {
            var paciente = pacientes.FirstOrDefault(x => x.Id == id);

            if (paciente == null)
                throw new Exception("Paciente no encontrado");

            pacientes.Remove(paciente);
        }
    }
}

    
