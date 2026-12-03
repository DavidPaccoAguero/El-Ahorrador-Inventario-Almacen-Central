using System.Data;
using ElAhorrador.Datos.Infraestructura;
using ElAhorrador.Datos.Repositorios;
using ElAhorrador.Entidades;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio;
using ElAhorrador.Negocio.Rotacion;
using ElAhorrador.Presentacion;
using ElAhorrador.Seguridad;

internal static class Validar
{
    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Length != 2 || !args[1].StartsWith("QA_S13_", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Indique servidor y una base de verificación con prefijo QA_S13_.");

        var conexion = new ConexionSql($@"Server={args[0]};Database={args[1]};Integrated Security=True;TrustServerCertificate=True;");
        var app = new ServiciosAplicacion(new RepositorioSistemaSql(conexion), new RepositorioUsuariosSql(conexion),
            new RepositorioCatalogosSql(conexion), new RepositorioInventarioSql(conexion),
            new RepositorioRevisionSql(conexion), new SelectorRotacion(), new RepositorioAdministracionSql(conexion));
        Exigir(app.Sistema.VerificarSalud().Exito, "Salud SQL a través del DAC");

        var jefe = Sesion.IniciarDesde(new Usuario { IdUsuario = 1, NombreUsuario = "jefe.qa",
            NombreCompleto = "Jefe de prueba", Rol = RolUsuario.JefeAlmacen, Estado = true });
        const string clave = "TemporalQA_1357";
        app.Administracion.GuardarCuenta(jefe, new DatosCuenta(0, "prueba.qa", "Cuenta de integración", false, true, clave));
        var acceso = app.Usuarios.IniciarSesion("prueba.qa", clave);
        Exigir(acceso.Exito && acceso.Usuario is not null, "Autenticación PBKDF2 desde Negocio y DAC");
        Exigir(!app.Usuarios.IniciarSesion("prueba.qa", "incorrecta").Exito, "Contraseña incorrecta rechazada");
        var auxiliar = Sesion.IniciarDesde(acceso.Usuario!);
        try
        {
            app.Administracion.Cuentas(auxiliar);
            throw new Exception("El auxiliar pudo consultar las cuentas.");
        }
        catch (InvalidOperationException) { Console.WriteLine("OK · El auxiliar no administra cuentas"); }
        var cuenta = app.Administracion.Cuentas(jefe).Select("NombreUsuario = 'prueba.qa'").Single();
        const string claveNueva = "TemporalQA_2468";
        app.Administracion.GuardarCuenta(jefe, new DatosCuenta((int)cuenta["IdUsuario"], "prueba.qa", "Cuenta de integración", false, true, claveNueva));
        Exigir(!app.Usuarios.IniciarSesion("prueba.qa", clave).Exito &&
            app.Usuarios.IniciarSesion("prueba.qa", claveNueva).Exito, "Restablecimiento de contraseña");

        var unidades = app.Catalogos.ListarUnidadesMedida(jefe, true);
        var kg = unidades.Single(u => u.Simbolo == "kg");
        var g = unidades.Single(u => u.Simbolo == "g");
        var l = unidades.Single(u => u.Simbolo == "L");
        ResultadoEquivalencia Equivalencia(int destino) => app.Inventario.CalcularEquivalenciaInformativa(jefe,
            new SolicitudEquivalencia { Cantidad=1, IdUnidadOrigen=kg.IdUnidadMedida, IdUnidadDestino=destino });
        var conversion = Equivalencia(g.IdUnidadMedida);
        Exigir(conversion.Exito && conversion.Mensaje.Contains("g"), "Equivalencia de 1 kg en g");
        Exigir(!Equivalencia(l.IdUnidadMedida).Exito, "Conversión de masa a volumen rechazada");
        Console.WriteLine(conversion.Mensaje);

        app.Administracion.GuardarZona(jefe, new DatosZona(0, "QA Zona", "Zona de integración", 1, true, true, false, false));
        var zona = app.Administracion.Catalogo(jefe, CatalogoAdministrable.Zonas).Select("Nombre='QA Zona'").Single();
        app.Administracion.GuardarUbicacion(jefe, new DatosUbicacion(0, "QA-UB", "QA Ubicación", "", (int)zona["IdZona"], 1, true));
        var ub = app.Administracion.Catalogo(jefe, CatalogoAdministrable.Ubicaciones).Select("Codigo='QA-UB'").Single();
        app.Administracion.GuardarUnidad(jefe, new DatosUnidad(0, "QA Paquete", "qa-paq", "", "PRESENTACION", null, true, true));
        var um = app.Administracion.Catalogo(jefe, CatalogoAdministrable.Unidades).Select("Simbolo='qa-paq'").Single();
        app.Administracion.GuardarExistencia(jefe, 1, (int)um["IdUnidadMedida"], (int)ub["IdUbicacion"], true);
        var filas = app.Administracion.Catalogo(jefe, CatalogoAdministrable.Existencias);
        Exigir(filas.AsEnumerable().Any(r => r.Field<int>("IdUnidadMedida") == (int)um["IdUnidadMedida"]), "Alta de zona, ubicación, unidad y asociación");

        var historial = app.Administracion.Historial(jefe, new FiltroHistorial(DateTime.Today.AddDays(-45), DateTime.Today, "SALIDA", "", "", ""));
        Exigir(historial.Rows.Count > 0, "Historial filtrado por tipo desde Negocio y DAC");

        var conexionFallida = new ConexionSql($@"Server={args[0]};Database=NoExisteQA_S13;Integrated Security=True;Connect Timeout=2;TrustServerCertificate=True;");
        var fallo = new RepositorioSistemaSql(conexionFallida).VerificarSalud();
        Exigir(!fallo.Exito && !fallo.Mensaje.Contains("NoExisteQA"), "Conexión fallida sin mensaje técnico al usuario");

        using var frm = new FrmPrincipal(app, jefe);
        frm.CreateControl();
        foreach (string seccion in new [] { "productos", "entradas", "stock", "salidas", "ajustes", "perdidas", "administracion" })
            frm.NavegarA(seccion);
        Exigir(frm.Controls.Count > 0, "Construcción de las siete vistas WinForms por navegación normal");
    }

    private static void Exigir(bool condicion, string mensaje)
    {
        if (!condicion) throw new InvalidOperationException(mensaje);
        Console.WriteLine("OK · " + mensaje);
    }
}
