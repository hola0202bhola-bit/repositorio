using System.Collections.Generic;
using SayHello.Core.Entities;

namespace SayHello.Application
{
    public class ConsultarEstudiantesService : IConsultarEstudiantes
    {
        public List<Estudiante> ObtenerTodos()
        {
            // For now, returning a hard-coded list of students.
            // In a real application, this would fetch data from a database.
            return new List<Estudiante>
            {
                new Estudiante { Nombre = "Juan Perez", Edad = 20, Carrera = "Ingeniería de Software", Cuatrimestre = 5, Matricula = "S-001" },
                new Estudiante { Nombre = "Maria Lopez", Edad = 22, Carrera = "Diseño Gráfico", Cuatrimestre = 7, Matricula = "S-002" },
                new Estudiante { Nombre = "Carlos Sanchez", Edad = 19, Carrera = "Administración de Empresas", Cuatrimestre = 3, Matricula = "S-003" }
            };
        }
    }
}
