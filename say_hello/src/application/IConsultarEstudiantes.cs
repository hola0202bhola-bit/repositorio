// src/application/IConsultarEstudiantes.cs
using System.Collections.Generic;
using SayHello.Core.Entities; // Corrected namespace

namespace SayHello.Application
{
    public interface IConsultarEstudiantes
    {
        List<Estudiante> ObtenerTodos();
    }
}
