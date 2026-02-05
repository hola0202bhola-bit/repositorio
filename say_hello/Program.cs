using System;
using System.Collections.Generic;
using SayHello.Application;
using SayHello.Core.Entities;

public class Program
{
    public static void Main(string[] args)
    {
        var studentService = new ConsultarEstudiantesService();
        List<Estudiante> estudiantes = studentService.ObtenerTodos();

        Console.WriteLine("Listado de Estudiantes:");
        Console.WriteLine("------------------------");

        foreach (var estudiante in estudiantes)
        {
            Console.WriteLine($"Nombre: {estudiante.Nombre}");
            Console.WriteLine($"Edad: {estudiante.Edad}");
            Console.WriteLine($"Carrera: {estudiante.Carrera}");
            Console.WriteLine($"Cuatrimestre: {estudiante.Cuatrimestre}");
            Console.WriteLine($"Matrícula: {estudiante.Matricula}");
            Console.WriteLine("------------------------");
        }
    }
}