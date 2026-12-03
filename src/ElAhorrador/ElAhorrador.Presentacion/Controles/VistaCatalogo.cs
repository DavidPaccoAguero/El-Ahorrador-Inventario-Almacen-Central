using System.Data;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio.Servicios;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion.Controles;

public partial class VistaCatalogo : VistaRegistros
{
    private ServicioAdministracion? _servicio;
    private Sesion? _sesion;
    private CatalogoAdministrable _catalogo;

    public VistaCatalogo()
    {
        InitializeComponent();
    }

    internal void Configurar(ServicioAdministracion servicio, Sesion sesion, CatalogoAdministrable catalogo)
    {
        _servicio = servicio;
        _sesion = sesion;
        _catalogo = catalogo;
        if (catalogo == CatalogoAdministrable.Existencias)
            btnNuevo.Text = "Nueva asociación";
    }

    private ServicioAdministracion Servicio =>
        _servicio ?? throw new InvalidOperationException("El catálogo no está configurado.");

    private Sesion SesionActual =>
        _sesion ?? throw new InvalidOperationException("No hay una sesión asignada al catálogo.");

    private void VistaCatalogo_Load(object? sender, EventArgs e)
    {
        if (_servicio is not null)
            Ejecutar(Cargar);
    }

    private void btnNuevo_Click(object? sender, EventArgs e) => Ejecutar(() => Editar(null));

    private void btnEditar_Click(object? sender, EventArgs e) =>
        Ejecutar(() => Editar(Seleccion ?? throw new InvalidOperationException("Seleccione un registro.")));

    private void btnActualizar_Click(object? sender, EventArgs e) => Ejecutar(Cargar);

    private DataTable Datos(CatalogoAdministrable catalogo) => Servicio.Catalogo(SesionActual, catalogo);

    private void Cargar() => Mostrar(Datos(_catalogo), "IdZona", "IdUbicacion", "IdClasificacion",
        "IdUnidadMedida", "IdTipoConservacion", "IdProducto", "IdExistencia");

    private void Editar(DataRow? fila)
    {
        switch (_catalogo)
        {
            case CatalogoAdministrable.Zonas: EditarZona(fila); break;
            case CatalogoAdministrable.Ubicaciones: EditarUbicacion(fila); break;
            case CatalogoAdministrable.Unidades: EditarUnidad(fila); break;
            case CatalogoAdministrable.Existencias: EditarExistencia(fila); break;
        }
    }

    private void EditarZona(DataRow? fila)
    {
        using var d = new DialogoRegistro(fila is null ? "Nueva zona" : "Editar zona");
        var nombre = d.Texto("Nombre", fila?.Field<string>("Nombre"), 80);
        var descripcion = d.Texto("Descripción", fila?.Field<string>("Descripcion"), 250);
        var clase = d.Lista("Clasificación", Datos(CatalogoAdministrable.Clasificaciones),
            "IdClasificacion", "Nombre", fila?.Field<int>("IdClasificacion"));
        var seco = d.Casilla("Seco", fila?.Field<bool>("Seco") ?? true);
        var refrigerado = d.Casilla("Refrigerado", fila?.Field<bool>("Refrigerado") ?? false);
        var congelado = d.Casilla("Congelado", fila?.Field<bool>("Congelado") ?? false);
        var activo = d.Casilla("Zona activa", fila?.Field<bool>("Estado") ?? true);
        d.Abrir(this, () => Servicio.GuardarZona(SesionActual, new DatosZona(fila?.Field<int>("IdZona") ?? 0,
            nombre.Text, descripcion.Text, Id(clase), activo.Checked, seco.Checked, refrigerado.Checked, congelado.Checked)), Cargar);
    }

    private void EditarUbicacion(DataRow? fila)
    {
        using var d = new DialogoRegistro(fila is null ? "Nueva ubicación" : "Editar ubicación");
        var codigo = d.Texto("Código", fila?.Field<string>("Codigo"), 30);
        var nombre = d.Texto("Nombre", fila?.Field<string>("Nombre"), 80);
        var descripcion = d.Texto("Descripción", fila?.Field<string>("Descripcion"), 250);
        var zona = d.Lista("Zona", Datos(CatalogoAdministrable.Zonas), "IdZona", "Nombre", fila?.Field<int>("IdZona"));
        var conservacion = d.Lista("Conservación", Datos(CatalogoAdministrable.Conservacion),
            "IdTipoConservacion", "Nombre", fila?.Field<int>("IdTipoConservacion"));
        var activo = d.Casilla("Ubicación activa", fila?.Field<bool>("Estado") ?? true);
        d.Abrir(this, () => Servicio.GuardarUbicacion(SesionActual, new DatosUbicacion(fila?.Field<int>("IdUbicacion") ?? 0,
            codigo.Text, nombre.Text, descripcion.Text, Id(zona), Id(conservacion), activo.Checked)), Cargar);
    }

    private void EditarUnidad(DataRow? fila)
    {
        using var d = new DialogoRegistro(fila is null ? "Nueva unidad" : "Editar unidad");
        var nombre = d.Texto("Nombre", fila?.Field<string>("Nombre"), 60);
        var simbolo = d.Texto("Símbolo", fila?.Field<string>("Simbolo"), 15);
        var descripcion = d.Texto("Descripción", fila?.Field<string>("Descripcion"), 250);
        var dimension = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        dimension.Items.AddRange(new object[] { "MASA", "VOLUMEN", "UNIDAD", "PRESENTACION" });
        dimension.SelectedItem = fila?.Field<string>("Dimension") ?? "UNIDAD";
        d.Campo("Tipo de unidad", dimension);
        var factor = d.Texto("Factor respecto de g o mL", fila?.Field<decimal?>("FactorBase")?.ToString(), 20);
        bool Convertible() => dimension.Text is "MASA" or "VOLUMEN";
        factor.Enabled = Convertible();
        dimension.SelectedIndexChanged += (_, _) => factor.Enabled = Convertible();
        var stock = d.Casilla("Permitir control de stock", fila?.Field<bool>("HabilitadaControlStock") ?? true);
        var activo = d.Casilla("Unidad activa", fila?.Field<bool>("Estado") ?? true);
        d.Abrir(this, () =>
        {
            decimal? multiplicador = null;
            if (Convertible())
            {
                if (!decimal.TryParse(factor.Text, out decimal valor) || valor <= 0 ||
                    valor >= 1_000_000_000m || decimal.Round(valor, 9) != valor)
                    throw new InvalidOperationException("Ingrese un factor positivo con hasta nueve decimales.");
                multiplicador = valor;
            }

            Servicio.GuardarUnidad(SesionActual, new DatosUnidad(fila?.Field<int>("IdUnidadMedida") ?? 0,
                nombre.Text, simbolo.Text, descripcion.Text, dimension.Text, multiplicador, stock.Checked, activo.Checked));
        }, Cargar);
    }

    private void EditarExistencia(DataRow? fila)
    {
        using var d = new DialogoRegistro(fila is null ? "Nueva asociación" : "Estado de la asociación");
        var producto = d.Lista("Producto", Datos(CatalogoAdministrable.Productos), "IdProducto", "Nombre", fila?.Field<int>("IdProducto"));
        var unidad = d.Lista("Unidad", Datos(CatalogoAdministrable.Unidades), "IdUnidadMedida", "Nombre", fila?.Field<int>("IdUnidadMedida"));
        var ubicacion = d.Lista("Ubicación", Datos(CatalogoAdministrable.Ubicaciones), "IdUbicacion", "Codigo", fila?.Field<int>("IdUbicacion"));
        producto.Enabled = unidad.Enabled = ubicacion.Enabled = fila is null;
        var activo = d.Casilla("Asociación activa", fila?.Field<bool>("Estado") ?? true);
        d.Abrir(this, () => Servicio.GuardarExistencia(SesionActual, Id(producto), Id(unidad), Id(ubicacion), activo.Checked), Cargar);
    }

    private static int Id(ComboBox lista) =>
        lista.SelectedValue is int id ? id : throw new InvalidOperationException("Seleccione un registro en cada lista.");
}
