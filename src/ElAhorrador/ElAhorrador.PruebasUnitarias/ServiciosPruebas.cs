using System;
using System.Collections.Generic;
using ElAhorrador.Entidades;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio.Rotacion;
using ElAhorrador.Negocio.Servicios;
using ElAhorrador.PruebasUnitarias.Dobles;
using ElAhorrador.Seguridad;

namespace ElAhorrador.PruebasUnitarias
{
    internal static class ServiciosPruebas
    {
        private static Sesion CrearSesionJefe()
        {
            return Sesion.IniciarDesde(new Usuario
            {
                IdUsuario = 1, NombreUsuario = "d.pacco", NombreCompleto = "David Pacco",
                Rol = RolUsuario.JefeAlmacen, Estado = true
            });
        }

        private static Sesion CrearSesionAuxiliar()
        {
            return Sesion.IniciarDesde(new Usuario
            {
                IdUsuario = 2, NombreUsuario = "e.buendia", NombreCompleto = "Erick Buendia",
                Rol = RolUsuario.AuxiliarAlmacen, Estado = true
            });
        }

        public static void CP17_ServicioUsuarios_InicioExitosoYLimpiaMemoria()
        {
            var repo = new RepositorioUsuariosDoble();
            (byte[] hash, byte[] sal, int iter) = CriptografiaContrasena.CrearVerificador("Admin123*");
            repo.Usuarios["d.pacco"] = new Usuario
            {
                IdUsuario = 1, NombreUsuario = "d.pacco", NombreCompleto = "David Pacco",
                Rol = RolUsuario.JefeAlmacen, ContrasenaHash = hash, SalContrasena = sal,
                Iteraciones = iter, Estado = true
            };

            var servicio = new ServicioUsuarios(repo);
            ResultadoSesion res = servicio.IniciarSesion("d.pacco", "Admin123*");

            Verificador.EsVerdadero(res.Exito, "El inicio de sesión con credenciales válidas debe tener éxito.");
            Verificador.NoEsNulo(res.Usuario, "Debe devolver el objeto Usuario.");

            foreach (byte b in res.Usuario!.ContrasenaHash)
            {
                Verificador.SonIguales((byte)0, b, "El hash en memoria debe limpiarse a cero.");
            }

            foreach (byte b in res.Usuario.SalContrasena)
            {
                Verificador.SonIguales((byte)0, b, "La sal en memoria debe limpiarse a cero.");
            }
        }

        public static void CP18_ServicioUsuarios_RechazaAccesosInvalidos()
        {
            var repo = new RepositorioUsuariosDoble();
            (byte[] hash, byte[] sal, int iter) = CriptografiaContrasena.CrearVerificador("Admin123*");
            repo.Usuarios["inactivo"] = new Usuario
            {
                IdUsuario = 3, NombreUsuario = "inactivo", NombreCompleto = "Cuenta Baja",
                Rol = RolUsuario.AuxiliarAlmacen, ContrasenaHash = hash, SalContrasena = sal,
                Iteraciones = iter, Estado = false
            };
            repo.Usuarios["d.pacco"] = new Usuario
            {
                IdUsuario = 1, NombreUsuario = "d.pacco", NombreCompleto = "David Pacco",
                Rol = RolUsuario.JefeAlmacen, ContrasenaHash = hash, SalContrasena = sal,
                Iteraciones = iter, Estado = true
            };

            var servicio = new ServicioUsuarios(repo);

            Verificador.EsFalso(servicio.IniciarSesion("noexiste", "Admin123*").Exito, "Usuario inexistente debe ser rechazado.");
            Verificador.EsFalso(servicio.IniciarSesion("inactivo", "Admin123*").Exito, "Cuenta inactiva debe ser rechazada.");
            Verificador.EsFalso(servicio.IniciarSesion("d.pacco", "ClaveMala*").Exito, "Contraseña incorrecta debe ser rechazada.");
        }

        public static void CP19_ServicioCatalogos_ValidaPermisoYCompatibilidadProducto()
        {
            var repo = new RepositorioCatalogosDoble();
            repo.Categorias.Add(new Categoria { IdCategoria = 2, Nombre = "Bebidas", IdClasificacion = 1, NombreClasificacion = "Alimentos", RequiereAislamiento = false, Estado = true });
            repo.TiposConservacion.Add(new TipoConservacion { IdTipoConservacion = 1, Codigo = "SECO", Nombre = "Seco", Estado = true });
            repo.Unidades.Add(new UnidadMedida { IdUnidadMedida = 1, Nombre = "Unidad", Simbolo = "unidad", HabilitadaControlStock = true, DecimalesPermitidos = 0, Estado = true });
            repo.Ubicaciones.Add(new Ubicacion { IdUbicacion = 1, Codigo = "SEC-01", IdClasificacionZona = 1, NombreClasificacionZona = "Alimentos", RequiereAislamientoZona = false, IdTipoConservacion = 1, NombreConservacion = "Seco", Estado = true });
            repo.Ubicaciones.Add(new Ubicacion { IdUbicacion = 6, Codigo = "LIM-01", IdClasificacionZona = 4, NombreClasificacionZona = "Limpieza", RequiereAislamientoZona = true, IdTipoConservacion = 1, NombreConservacion = "Seco", Estado = true });

            var servicio = new ServicioCatalogos(repo);
            var datos = new DatosNuevoProducto
            {
                Codigo = "AG-900", Nombre = "Agua 900 mL", Descripcion = "Botella", PresentacionFisica = "900 mL",
                IdCategoria = 2, IdTipoConservacion = 1, IdUnidadMedidaInicial = 1, IdUbicacionInicial = 6
            };

            Verificador.EsFalso(servicio.RegistrarProducto(CrearSesionAuxiliar(), datos).Exito, "El Auxiliar no debe poder registrar productos.");
            Verificador.EsFalso(servicio.RegistrarProducto(CrearSesionJefe(), datos).Exito, "No debe permitir alimento en ubicación LIM-01.");

            datos.IdUbicacionInicial = 1;
            Verificador.EsVerdadero(servicio.RegistrarProducto(CrearSesionJefe(), datos).Exito, "El Jefe debe poder registrar producto compatible en SEC-01.");
            Verificador.SonIguales(1, repo.VecesRegistrarProducto, "El repositorio debe haberse invocado una sola vez.");
        }

        public static void CP20_ServicioCatalogos_ImpideCiclosDirectosEIndirectosYHerenciaInvalida()
        {
            var repo = new RepositorioCatalogosDoble();
            repo.Categorias.Add(new Categoria { IdCategoria = 1, Nombre = "Alimentos", IdClasificacion = 1, IdCategoriaSuperior = null, Estado = true });
            repo.Categorias.Add(new Categoria { IdCategoria = 2, Nombre = "Bebidas", IdClasificacion = 1, IdCategoriaSuperior = 1, Estado = true });
            repo.Categorias.Add(new Categoria { IdCategoria = 3, Nombre = "Aguas", IdClasificacion = 1, IdCategoriaSuperior = 2, Estado = true });
            repo.Categorias.Add(new Categoria { IdCategoria = 6, Nombre = "Limpieza", IdClasificacion = 4, IdCategoriaSuperior = null, Estado = true });

            var servicio = new ServicioCatalogos(repo);
            Sesion jefe = CrearSesionJefe();

            var autoCiclo = new DatosModificarCategoria { IdCategoria = 1, Nombre = "Alimentos", Descripcion = "Desc", IdClasificacion = 1, IdCategoriaSuperior = 1 };
            var distintaClase = new DatosModificarCategoria { IdCategoria = 2, Nombre = "Bebidas", Descripcion = "Desc", IdClasificacion = 1, IdCategoriaSuperior = 6 };
            var cicloIndirecto = new DatosModificarCategoria { IdCategoria = 1, Nombre = "Alimentos", Descripcion = "Desc", IdClasificacion = 1, IdCategoriaSuperior = 3 };

            Verificador.EsFalso(servicio.ModificarCategoria(jefe, autoCiclo).Exito, "Debe rechazar categoría superior igual a sí misma.");
            Verificador.EsFalso(servicio.ModificarCategoria(jefe, distintaClase).Exito, "Debe rechazar padre de distinta clasificación.");
            Verificador.EsFalso(servicio.ModificarCategoria(jefe, cicloIndirecto).Exito, "Debe rechazar ciclo indirecto al asignar una descendiente como superior (CU-02 flujo 3b).");
            Verificador.SonIguales(0, repo.VecesModificarCategoria, "No debe invocar al repositorio ante una referencia circular.");
        }

        public static void CP21_ServicioInventario_ValidaEntradasYEquivalencias()
        {
            var repoInv = new RepositorioInventarioDoble();
            var repoCat = new RepositorioCatalogosDoble();
            repoCat.Unidades.Add(new UnidadMedida { IdUnidadMedida = 3, Nombre = "Kilogramo", Simbolo = "kg", Dimension = DimensionMedida.Masa, FactorBase = 1000m, Estado = true });
            repoCat.Unidades.Add(new UnidadMedida { IdUnidadMedida = 4, Nombre = "Gramo", Simbolo = "g", Dimension = DimensionMedida.Masa, FactorBase = 1m, Estado = true });
            repoCat.Unidades.Add(new UnidadMedida { IdUnidadMedida = 5, Nombre = "Litro", Simbolo = "L", Dimension = DimensionMedida.Volumen, FactorBase = 1000m, Estado = true });

            var servicio = new ServicioInventario(repoInv, repoCat, new SelectorRotacion());
            Sesion aux = CrearSesionAuxiliar();

            var entradaDup = new ComandoEntrada
            {
                NumeroConfirmacion = 1, Tipo = TipoEntrada.CompraProveedor, NombreProveedor = "Prov",
                Conductor = "Luis", Placa = "V5A-318", FechaCorte = new DateOnly(2026, 12, 4),
                Detalles = new List<DetalleEntrada>
                {
                    new() { Renglon = 1, IdExistencia = 1, CantidadEsperada = 5, CantidadRecibida = 5, CantidadAceptada = 5 },
                    new() { Renglon = 1, IdExistencia = 2, CantidadEsperada = 5, CantidadRecibida = 5, CantidadAceptada = 5 }
                }
            };

            Verificador.EsFalso(servicio.RegistrarEntrada(aux, entradaDup).Exito, "Debe rechazar renglones duplicados en la entrada.");

            ResultadoEquivalencia eqOk = servicio.CalcularEquivalenciaInformativa(aux, new SolicitudEquivalencia { Cantidad = 1.5m, IdUnidadOrigen = 3, IdUnidadDestino = 4 });
            ResultadoEquivalencia eqErr = servicio.CalcularEquivalenciaInformativa(aux, new SolicitudEquivalencia { Cantidad = 1m, IdUnidadOrigen = 3, IdUnidadDestino = 5 });

            Verificador.EsVerdadero(eqOk.Exito, "La equivalencia 1.5 kg a g debe ser válida.");
            Verificador.SonIguales(1500m, eqOk.CantidadConvertida, "1.5 kg debe equivaler a 1500 g.");
            Verificador.EsFalso(eqErr.Exito, "La conversión entre masa y volumen debe rechazarse.");
        }

        public static void CP22_ServicioInventario_ConfirmarSalidaRechazaAsignacionesInvalidas()
        {
            var repoInv = new RepositorioInventarioDoble();
            var servicio = new ServicioInventario(repoInv, new RepositorioCatalogosDoble(), new SelectorRotacion());
            Sesion aux = CrearSesionAuxiliar();

            var comandoConNegativo = new ComandoSalida
            {
                NumeroConfirmacion = 1, IdLocalDestino = 1, ResponsableRecepcion = "Rosa",
                Conductor = "Luis", Placa = "V5A-318",
                Detalles = new List<ItemDetalleSalida>
                {
                    new() { IdProducto = 1, IdExistencia = 1, DescripcionProducto = "AG-625", DecimalesPermitidos = 0, CantidadEntregada = 5m }
                },
                Asignaciones = new List<AsignacionGrupoSalida>
                {
                    new() { IdExistencia = 1, IdGrupo = 501, CantidadAsignada = 7m, DecimalesPermitidos = 0 },
                    new() { IdExistencia = 1, IdGrupo = 502, CantidadAsignada = -2m, DecimalesPermitidos = 0 }
                }
            };

            ResultadoRegistro res = servicio.ConfirmarSalida(aux, comandoConNegativo);

            Verificador.EsFalso(res.Exito, "ConfirmarSalida debe rechazar cantidades asignadas negativas o cero.");
            Verificador.SonIguales(0, repoInv.VecesConfirmarSalida, "No debe invocar al repositorio con asignaciones inválidas.");
        }

        public static void CP23_ServicioRevisionInventario_NormalizaReferenciaYValidaSesion()
        {
            var repo = new RepositorioRevisionDoble();
            var servicio = new ServicioRevisionInventario(repo);
            Sesion aux = CrearSesionAuxiliar();

            var cmd = new ComandoAjuste
            {
                NumeroConfirmacion = 1, ReferenciaOrigen = " ver-01 ", RenglonOrigen = 1,
                IdExistencia = 1, Direccion = DireccionAjuste.Disminucion, IdGrupoAfectado = 501,
                Cantidad = 1m, Motivo = "Diferencia física"
            };

            ResultadoRegistro ok = servicio.RegistrarAjuste(aux, cmd, 0, true);
            Verificador.EsVerdadero(ok.Exito, "El ajuste válido debe aprobarse.");
            Verificador.SonIguales("VER01", repo.UltimaReferenciaRecibida, "La referencia debe normalizarse antes de persistir.");

            aux.Cerrar();
            Verificador.EsFalso(servicio.RegistrarAjuste(aux, cmd, 0, true).Exito, "Una sesión cerrada no debe poder registrar ajustes.");
        }

        public static void CP24_ServicioAdministracion_ValidaDecisionYVerificacion()
        {
            var repo = new RepositorioAdministracionDoble();
            var servicio = new ServicioAdministracion(repo);
            Sesion jefe = CrearSesionJefe();
            Sesion aux = CrearSesionAuxiliar();

            bool rechazoObs = false;
            try
            {
                servicio.Decidir(jefe, 1, true, "   ");
            }
            catch (InvalidOperationException)
            {
                rechazoObs = true;
            }
            Verificador.EsVerdadero(rechazoObs, "Decidir con observación vacía debe lanzar InvalidOperationException.");

            bool rechazoAux = false;
            try
            {
                servicio.Verificar(aux, 501, DateTime.Today, "Obs válida");
            }
            catch (InvalidOperationException)
            {
                rechazoAux = true;
            }
            Verificador.EsVerdadero(rechazoAux, "El Auxiliar no debe poder verificar vencimientos.");

            servicio.Decidir(jefe, 1, true, "Autorizado tras conteo");
            servicio.Verificar(jefe, 501, DateTime.Today.AddDays(30), "Fecha comprobada en envase");

            Verificador.SonIguales(1, repo.VecesDecidir, "Decidir válido debió invocar al repositorio.");
            Verificador.SonIguales(1, repo.VecesVerificar, "Verificar válido debió invocar al repositorio.");
        }

        public static void CP25_ServicioAdministracion_HistorialValidaRangoFechas()
        {
            var repo = new RepositorioAdministracionDoble();
            var servicio = new ServicioAdministracion(repo);
            Sesion jefe = CrearSesionJefe();

            var rangoInvertido = new FiltroHistorial(
                new DateTime(2026, 12, 10),
                new DateTime(2026, 12, 1),
                "", "", "", "");

            bool rechazoRango = false;
            try
            {
                servicio.Historial(jefe, rangoInvertido);
            }
            catch (InvalidOperationException)
            {
                rechazoRango = true;
            }

            Verificador.EsVerdadero(rechazoRango, "Historial debe rechazar rango de fechas invertido (Desde > Hasta) en capa de Negocio.");
            Verificador.SonIguales(0, repo.VecesHistorial, "No debe invocar al repositorio si las fechas son inválidas.");
        }

        public static void CP26_ServicioAdministracion_GuardarCuentaValidaRolPrimeroYDerivaHash()
        {
            var repo = new RepositorioAdministracionDoble();
            var servicio = new ServicioAdministracion(repo);

            string mensajeErrorAux = string.Empty;
            try
            {
                servicio.GuardarCuenta(CrearSesionAuxiliar(), new DatosCuenta(0, "", "", false, true, ""));
            }
            catch (InvalidOperationException ex)
            {
                mensajeErrorAux = ex.Message;
            }

            Verificador.Contiene(mensajeErrorAux, "Jefe de Almacén", "GuardarCuenta debe denegar primero por rol Jefe antes de validar campos.");

            servicio.GuardarCuenta(CrearSesionJefe(), new DatosCuenta(0, "nuevo.aux", "Nuevo Auxiliar", false, true, "ClaveSegura123*"));

            Verificador.SonIguales(1, repo.VecesGuardarCuenta, "GuardarCuenta válido debió delegar al repositorio.");
            Verificador.SonIguales(string.Empty, repo.UltimaClavePlanaRecibida, "No debe enviarse la contraseña plana al repositorio.");
            Verificador.NoEsNulo(repo.UltimoHashGuardado, "Debe derivarse el hash PBKDF2.");
            Verificador.SonIguales(32, repo.UltimoHashGuardado!.Length, "El hash PBKDF2 debe tener 32 bytes.");
        }

        public static void CP27_ServicioAdministracion_GuardarZonaExigeConservacionEnZonaActiva()
        {
            var repo = new RepositorioAdministracionDoble();
            var servicio = new ServicioAdministracion(repo);
            Sesion jefe = CrearSesionJefe();

            var zonaSinConservacion = new DatosZona(0, "Zona Prueba", "Sin conservación", 1, true, false, false, false);
            bool rechazoZona = false;
            try
            {
                servicio.GuardarZona(jefe, zonaSinConservacion);
            }
            catch (InvalidOperationException)
            {
                rechazoZona = true;
            }

            Verificador.EsVerdadero(rechazoZona, "Una zona activa sin condiciones de conservación debe ser rechazada en Negocio.");
            Verificador.SonIguales(0, repo.VecesGuardarZona, "No debe invocar al repositorio si la zona activa no tiene conservación.");

            var zonaValida = new DatosZona(0, "Zona Secos B", "Secos adicionales", 1, true, true, false, false);
            servicio.GuardarZona(jefe, zonaValida);
            Verificador.SonIguales(1, repo.VecesGuardarZona, "Una zona válida debe delegarse al repositorio.");
        }

        public static void CP28_ServicioAdministracion_GuardarUnidadValidaDimensionYFactor()
        {
            var repo = new RepositorioAdministracionDoble();
            var servicio = new ServicioAdministracion(repo);
            Sesion jefe = CrearSesionJefe();

            bool rechazoEnteraConFactor = false;
            try
            {
                servicio.GuardarUnidad(jefe, new DatosUnidad(0, "Caja", "cj", "Empaque", "UNIDAD", 10m, true, true));
            }
            catch (InvalidOperationException)
            {
                rechazoEnteraConFactor = true;
            }

            bool rechazoMasaSinFactorPositivo = false;
            try
            {
                servicio.GuardarUnidad(jefe, new DatosUnidad(0, "Tonelada", "t", "Masa", "MASA", 0m, true, true));
            }
            catch (InvalidOperationException)
            {
                rechazoMasaSinFactorPositivo = true;
            }

            Verificador.EsVerdadero(rechazoEnteraConFactor, "Una unidad entera no debe admitir factor de equivalencia.");
            Verificador.EsVerdadero(rechazoMasaSinFactorPositivo, "Una unidad de masa debe exigir un factor de equivalencia positivo.");
            Verificador.SonIguales(0, repo.VecesGuardarUnidad, "No debe invocar al repositorio con unidades inválidas.");

            servicio.GuardarUnidad(jefe, new DatosUnidad(0, "Kilogramo", "kg", "Masa", "MASA", 1000m, true, true));
            Verificador.SonIguales(1, repo.VecesGuardarUnidad, "Una unidad válida de masa con factor positivo debe delegarse al repositorio.");
        }
    }
}
