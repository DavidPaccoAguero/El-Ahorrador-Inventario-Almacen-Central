using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace ElAhorrador.Seguridad
{
    public static class CriptografiaContrasena
    {
        public const int TamanoSalBytes = 32;
        public const int TamanoHashBytes = 32;
        public const int IteracionesMinimas = 600_000;

        public static (byte[] Hash, byte[] Sal, int Iteraciones) CrearVerificador(
            string contrasenaPlana,
            int iteraciones = IteracionesMinimas)
        {
            if (string.IsNullOrEmpty(contrasenaPlana))
            {
                throw new ArgumentException("La contraseña no puede estar vacía.", nameof(contrasenaPlana));
            }

            if (iteraciones < IteracionesMinimas)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(iteraciones),
                    $"El número mínimo de iteraciones permitido es {IteracionesMinimas}.");
            }

            byte[] sal = RandomNumberGenerator.GetBytes(TamanoSalBytes);
            byte[] claveBytes = Encoding.UTF8.GetBytes(contrasenaPlana);

            try
            {
                byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                    claveBytes,
                    sal,
                    iteraciones,
                    HashAlgorithmName.SHA256,
                    TamanoHashBytes);

                return (hash, sal, iteraciones);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(claveBytes);
            }
        }

        public static bool Verificar(
            string contrasenaPlana,
            byte[] hashAlmacenado,
            byte[] salAlmacenada,
            int iteraciones)
        {
            if (string.IsNullOrEmpty(contrasenaPlana) ||
                hashAlmacenado == null || hashAlmacenado.Length != TamanoHashBytes ||
                salAlmacenada == null || salAlmacenada.Length != TamanoSalBytes ||
                iteraciones < IteracionesMinimas)
            {
                return false;
            }

            byte[] claveBytes = Encoding.UTF8.GetBytes(contrasenaPlana);
            byte[] hashCalculado = Array.Empty<byte>();

            try
            {
                hashCalculado = Rfc2898DeriveBytes.Pbkdf2(
                    claveBytes,
                    salAlmacenada,
                    iteraciones,
                    HashAlgorithmName.SHA256,
                    TamanoHashBytes);

                return CryptographicOperations.FixedTimeEquals(hashCalculado, hashAlmacenado);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(claveBytes);
                if (hashCalculado.Length > 0)
                {
                    CryptographicOperations.ZeroMemory(hashCalculado);
                }
            }
        }
    }
}
