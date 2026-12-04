using System;
using System.Collections.Generic;

namespace ElAhorrador.PruebasUnitarias
{
    internal sealed class FalloPruebaException : Exception
    {
        public FalloPruebaException(string mensaje) : base(mensaje)
        {
        }
    }

    internal static class Verificador
    {
        public static void EsVerdadero(bool condicion, string mensaje)
        {
            if (!condicion)
            {
                throw new FalloPruebaException(mensaje);
            }
        }

        public static void EsFalso(bool condicion, string mensaje)
        {
            if (condicion)
            {
                throw new FalloPruebaException(mensaje);
            }
        }

        public static void SonIguales<T>(T esperado, T obtenido, string mensaje)
        {
            if (!EqualityComparer<T>.Default.Equals(esperado, obtenido))
            {
                throw new FalloPruebaException($"{mensaje} (Esperado: '{esperado}', Obtenido: '{obtenido}')");
            }
        }

        public static void NoEsNulo(object? valor, string mensaje)
        {
            if (valor is null)
            {
                throw new FalloPruebaException(mensaje);
            }
        }

        public static void Contiene(string texto, string subcadena, string mensaje)
        {
            if (texto is null || !texto.Contains(subcadena, StringComparison.OrdinalIgnoreCase))
            {
                throw new FalloPruebaException($"{mensaje} (No se encontró '{subcadena}')");
            }
        }

        public static void NoContiene(string texto, string subcadena, string mensaje)
        {
            if (texto is not null && texto.Contains(subcadena, StringComparison.OrdinalIgnoreCase))
            {
                throw new FalloPruebaException($"{mensaje} (Se encontró texto no permitido '{subcadena}')");
            }
        }
    }

    internal sealed class EjecutorPruebas
    {
        public int TotalEjecutadas { get; private set; }
        public int Aprobadas { get; private set; }
        public List<string> CodigosFallidos { get; } = new();

        public void ImprimirSeccion(string titulo)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"--- {titulo} ---");
            Console.ResetColor();
        }

        public void Ejecutar(string codigo, string descripcion, Action metodoPrueba)
        {
            TotalEjecutadas++;
            try
            {
                metodoPrueba();
                Aprobadas++;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("[APROBADO] ");
                Console.ResetColor();
                Console.WriteLine($"{codigo}: {descripcion}");
            }
            catch (Exception ex)
            {
                CodigosFallidos.Add(codigo);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("[FALLIDO]  ");
                Console.ResetColor();
                Console.WriteLine($"{codigo}: {descripcion}");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"           Detalle: {ex.Message}");
                Console.ResetColor();
            }
        }

        public void ImprimirResumen()
        {
            int fallidas = CodigosFallidos.Count;
            double porcentaje = TotalEjecutadas == 0 ? 0.0 : (Aprobadas * 100.0) / TotalEjecutadas;

            Console.WriteLine();
            Console.WriteLine("======================================================================");
            Console.WriteLine("RESUMEN DE EJECUCION - PRUEBAS EL AHORRADOR");
            Console.WriteLine("======================================================================");
            Console.WriteLine($"  Casos planificados : {TotalEjecutadas}");
            Console.WriteLine($"  Casos aprobados    : {Aprobadas}");
            Console.WriteLine($"  Casos fallidos     : {fallidas}");
            Console.WriteLine($"  Porcentaje         : {porcentaje:0.0} %");

            if (fallidas > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  Casos con fallo    : {string.Join(", ", CodigosFallidos)}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  Estado final       : 100 % APROBADO");
                Console.ResetColor();
            }

            Console.WriteLine("======================================================================");
        }
    }
}
