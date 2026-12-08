using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using Microsoft.Data.Sqlite;

namespace FHARMACY
{
    public partial class FormComprador : XtraForm
    {
        private static readonly string rutaDb = Path.Combine(AppContext.BaseDirectory, "farmacia.db");
        private string cadenaConexion = $"Data Source={rutaDb}";
        private List<MedicamentoItem> catalogoStock = new List<MedicamentoItem>();
        private DataTable tablaComprados = new DataTable();
        private decimal totalAcumulado = 0m;
        private bool actualizandoControles = false;
        private DataRow? filaBorradorActual = null;
        private int? idEnBorradorActual = null;

        // Reglas de facturación: 15% ISV y 25% Tercera Edad
        private const decimal PORCENTAJE_IMPUESTO = 0.15m;
        private const decimal PORCENTAJE_TERCERA_EDAD = 0.25m;

        private class MedicamentoItem
        {
            public int Id { get; set; }
            public string Categoria { get; set; } = string.Empty;
            public string Nombre { get; set; } = string.Empty;
            public decimal Precio { get; set; }
            public int Stock { get; set; }
        }

        public FormComprador()
        {
            InitializeComponent();

            InicializarTablaFacturas();
            InicializarTablaComprados();
            ConfigurarCombos();
            CargarCatalogoDesdeBD();

            comboBoxEdit1.SelectedIndexChanged += ComboBoxEdit1_SelectedIndexChanged;
            comboBoxEdit1.TextChanged += ComboBoxEdit1_TextChanged;

            comboBoxEdit2.SelectedIndexChanged += ComboBoxEdit2_SelectedIndexChanged;
            comboBoxEdit2.CloseUp += ComboBoxEdit2_CloseUp;
            comboBoxEdit2.TextChanged += ComboBoxEdit2_TextChanged;

            spinEdit1.ValueChanged += SpinEdit1_ValueChanged;
            checkEdit1.CheckedChanged += CheckEdit1_CheckedChanged;

            simpleButton1.Click += SimpleButton1_Click; // Comprar / Agregar ítem
            simpleButton2.Click += SimpleButton2_Click; // Limpiar todo
            simpleButton3.Click += SimpleButton3_Click; // Regresar al Login
            simpleButton4.Click += SimpleButton4_Click; // Facturar
        }

        private void InicializarTablaFacturas()
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                string sql = @"
                    CREATE TABLE IF NOT EXISTS Facturas (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Fecha TEXT NOT NULL,
                        Cliente TEXT NOT NULL,
                        Telefono TEXT NOT NULL,
                        EsTerceraEdad INTEGER NOT NULL,
                        Subtotal REAL NOT NULL,
                        Descuento REAL NOT NULL,
                        Impuesto REAL NOT NULL,
                        Total REAL NOT NULL,
                        Detalle TEXT NOT NULL
                    );";

                using (var comando = new SqliteCommand(sql, conexion))
                {
                    comando.ExecuteNonQuery();
                }
            }
        }

        private void InicializarTablaComprados()
        {
            tablaComprados = new DataTable();
            tablaComprados.Columns.Add("Nombre", typeof(string));
            tablaComprados.Columns.Add("Cantidad", typeof(int));
            tablaComprados.Columns.Add("Precio", typeof(decimal));

            gridControl1.DataSource = tablaComprados;
            gridView1.OptionsView.ShowGroupPanel = false;
            gridView1.OptionsView.ShowFooter = true;
            gridView1.PopulateColumns();

            if (gridView1.Columns["Precio"] != null)
            {
                var colPrecio = gridView1.Columns["Precio"];
                colPrecio.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                colPrecio.DisplayFormat.FormatString = "0.00";

                colPrecio.Summary.Clear();
                colPrecio.Summary.Add(new GridColumnSummaryItem(
                    SummaryItemType.Sum,
                    "Precio",
                    "Subtotal: {0:0.00}"
                ));
            }

            gridView1.BestFitColumns();
            ActualizarEtiquetaTotal();
        }

        private void ConfigurarCombos()
        {
            comboBoxEdit1.Properties.TextEditStyle = TextEditStyles.Standard;
            comboBoxEdit1.Properties.AutoComplete = true;
            comboBoxEdit1.Properties.CaseSensitiveSearch = false;

            comboBoxEdit2.Properties.TextEditStyle = TextEditStyles.Standard;
            comboBoxEdit2.Properties.AutoComplete = false;
            comboBoxEdit2.Properties.CaseSensitiveSearch = false;
        }

        private void CargarCatalogoDesdeBD()
        {
            catalogoStock.Clear();

            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                string sql = @"
                    SELECT Id, Categoria, Nombre, Precio, Stock
                    FROM Medicamentos
                    WHERE Stock > 0
                    ORDER BY Categoria, Nombre;";

                using (var comando = new SqliteCommand(sql, conexion))
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        catalogoStock.Add(new MedicamentoItem
                        {
                            Id = lector.GetInt32(0),
                            Categoria = lector.IsDBNull(1) ? "" : lector.GetString(1).Trim(),
                            Nombre = lector.IsDBNull(2) ? "" : lector.GetString(2).Trim(),
                            Precio = lector.IsDBNull(3) ? 0m : Convert.ToDecimal(lector.GetDouble(3)),
                            Stock = lector.IsDBNull(4) ? 0 : lector.GetInt32(4)
                        });
                    }
                }
            }

            CargarCategoriasEnCombo();
            CargarNombresEnCombo(null);
        }

        private void CargarCategoriasEnCombo()
        {
            actualizandoControles = true;
            string categoriaActual = comboBoxEdit1.Text;

            var categorias = catalogoStock
                .Select(m => m.Categoria)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToArray();

            comboBoxEdit1.Properties.Items.Clear();
            comboBoxEdit1.Properties.Items.AddRange(categorias);
            comboBoxEdit1.Text = categoriaActual;

            actualizandoControles = false;
        }

        private void CargarNombresEnCombo(string? filtroCategoria)
        {
            actualizandoControles = true;
            string nombreActual = comboBoxEdit2.Text.Trim();

            var consulta = catalogoStock.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(filtroCategoria))
            {
                string catLimpia = filtroCategoria.Trim();
                consulta = consulta.Where(m =>
                    m.Categoria.IndexOf(catLimpia, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            var nombres = consulta
                .Select(m => m.Nombre)
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n)
                .ToArray();

            comboBoxEdit2.Properties.Items.Clear();
            comboBoxEdit2.Properties.Items.AddRange(nombres);

            if (!string.IsNullOrEmpty(nombreActual) &&
                nombres.Contains(nombreActual, StringComparer.OrdinalIgnoreCase))
            {
                comboBoxEdit2.Text = nombreActual;
            }
            else
            {
                comboBoxEdit2.Text = string.Empty;
            }

            actualizandoControles = false;
        }

        private void ComboBoxEdit1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (actualizandoControles)
                return;

            string cat = comboBoxEdit1.Text.Trim();
            CargarNombresEnCombo(string.IsNullOrEmpty(cat) ? null : cat);
            AjustarLimiteCantidad();
            SincronizarBorradorEnTabla();
            ActualizarEtiquetaTotal();
        }

        private void ComboBoxEdit1_TextChanged(object? sender, EventArgs e)
        {
            if (actualizandoControles)
                return;

            string cat = comboBoxEdit1.Text.Trim();
            if (string.IsNullOrEmpty(cat))
            {
                CargarNombresEnCombo(null);
            }
        }

        private void ComboBoxEdit2_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (actualizandoControles)
                return;

            AjustarLimiteCantidad();
            SincronizarBorradorEnTabla();
            ActualizarEtiquetaTotal();
        }

        private void ComboBoxEdit2_CloseUp(object? sender, CloseUpEventArgs e)
        {
            if (actualizandoControles)
                return;

            if (e.AcceptValue && e.Value != null)
            {
                actualizandoControles = true;
                comboBoxEdit2.Text = e.Value.ToString() ?? string.Empty;
                actualizandoControles = false;
            }

            AjustarLimiteCantidad();
            SincronizarBorradorEnTabla();
            ActualizarEtiquetaTotal();
        }

        private void ComboBoxEdit2_TextChanged(object? sender, EventArgs e)
        {
            if (actualizandoControles)
                return;

            AjustarLimiteCantidad();
            SincronizarBorradorEnTabla();
            ActualizarEtiquetaTotal();
        }

        private MedicamentoItem? ObtenerMedicamentoSeleccionado()
        {
            string nombre = comboBoxEdit2.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
                return null;

            string cat = comboBoxEdit1.Text.Trim();
            if (!string.IsNullOrEmpty(cat))
            {
                var enCategoria = catalogoStock.FirstOrDefault(m =>
                    string.Equals(m.Categoria.Trim(), cat, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(m.Nombre.Trim(), nombre, StringComparison.OrdinalIgnoreCase));
                if (enCategoria != null)
                    return enCategoria;
            }

            return catalogoStock.FirstOrDefault(m =>
                string.Equals(m.Nombre.Trim(), nombre, StringComparison.OrdinalIgnoreCase));
        }

        private void AjustarLimiteCantidad()
        {
            var med = ObtenerMedicamentoSeleccionado();
            if (med == null)
                return;

            actualizandoControles = true;
            if (string.IsNullOrWhiteSpace(comboBoxEdit1.Text))
            {
                comboBoxEdit1.Text = med.Categoria;
            }

            spinEdit1.Properties.MinValue = 1;
            spinEdit1.Properties.MaxValue = Math.Max(1, med.Stock);
            if (spinEdit1.Value <= 0)
            {
                spinEdit1.Value = 1;
            }
            actualizandoControles = false;
        }

        private bool EsFilaActiva(DataRow? fila)
        {
            return fila != null &&
                   fila.RowState != DataRowState.Detached &&
                   fila.RowState != DataRowState.Deleted;
        }

        private void SincronizarBorradorEnTabla()
        {
            var med = ObtenerMedicamentoSeleccionado();
            if (med == null)
            {
                EliminarBorradorActual();
                return;
            }

            int cantidad = Convert.ToInt32(spinEdit1.Value);
            if (cantidad <= 0)
                cantidad = 1;
            if (cantidad > med.Stock)
                cantidad = med.Stock;

            decimal subtotalActual = med.Precio * cantidad;

            if (EsFilaActiva(filaBorradorActual))
            {
                filaBorradorActual!["Nombre"] = med.Nombre;
                filaBorradorActual!["Cantidad"] = cantidad;
                filaBorradorActual!["Precio"] = subtotalActual;
            }
            else
            {
                filaBorradorActual = tablaComprados.Rows.Add(med.Nombre, cantidad, subtotalActual);
            }

            idEnBorradorActual = med.Id;
            gridView1.BestFitColumns();
        }

        private void EliminarBorradorActual()
        {
            if (EsFilaActiva(filaBorradorActual))
            {
                tablaComprados.Rows.Remove(filaBorradorActual!);
            }

            filaBorradorActual = null;
            idEnBorradorActual = null;
            gridView1.BestFitColumns();
        }

        private void SpinEdit1_ValueChanged(object? sender, EventArgs e)
        {
            if (actualizandoControles)
                return;

            SincronizarBorradorEnTabla();
            ActualizarEtiquetaTotal();
        }

        private void CheckEdit1_CheckedChanged(object? sender, EventArgs e)
        {
            ActualizarEtiquetaTotal();
        }

        private (decimal subtotal, decimal descuento, decimal impuesto, decimal total) CalcularTotalesFactura(decimal subtotalBruto)
        {
            decimal descuento = checkEdit1.Checked
                ? Math.Round(subtotalBruto * PORCENTAJE_TERCERA_EDAD, 2)
                : 0m;

            decimal baseImponible = subtotalBruto - descuento;
            decimal impuesto = Math.Round(baseImponible * PORCENTAJE_IMPUESTO, 2);
            decimal total = baseImponible + impuesto;

            return (subtotalBruto, descuento, impuesto, total);
        }

        private void ActualizarEtiquetaTotal()
        {
            var med = ObtenerMedicamentoSeleccionado();
            int cant = Convert.ToInt32(spinEdit1.Value);
            decimal subtotalActual = (med != null && cant > 0) ? med.Precio * cant : 0m;
            decimal subtotalBruto = totalAcumulado + subtotalActual;

            var calc = CalcularTotalesFactura(subtotalBruto);

          
        }

        // simpleButton1 = Comprar / Agregar producto confirmado
        private void SimpleButton1_Click(object? sender, EventArgs e)
        {
            var med = ObtenerMedicamentoSeleccionado();
            if (med == null)
            {
                XtraMessageBox.Show("Seleccione un medicamento válido de la lista.");
                return;
            }

            int cantidad = Convert.ToInt32(spinEdit1.Value);
            if (cantidad <= 0)
            {
                XtraMessageBox.Show("Ingrese una cantidad mayor a 0.");
                return;
            }

            if (cantidad > med.Stock)
            {
                XtraMessageBox.Show($"Solo hay {med.Stock} unidades disponibles de {med.Nombre}.");
                return;
            }

            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                using var transaccion = conexion.BeginTransaction();

                string sql = @"
                    UPDATE Medicamentos
                    SET Stock = Stock - @cantidad
                    WHERE Id = @id AND Stock >= @cantidad;";

                using (var comando = new SqliteCommand(sql, conexion, transaccion))
                {
                    comando.Parameters.AddWithValue("@cantidad", cantidad);
                    comando.Parameters.AddWithValue("@id", med.Id);

                    if (comando.ExecuteNonQuery() == 0)
                    {
                        transaccion.Rollback();
                        XtraMessageBox.Show("No hay suficiente stock para completar la compra.");
                        CargarCatalogoDesdeBD();
                        return;
                    }
                }

                transaccion.Commit();
            }

            decimal montoCompra = med.Precio * cantidad;

            XtraMessageBox.Show(
                $"Tu pedido de {med.Nombre} (x{cantidad}) se realizó con éxito.",
                "Producto agregado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            if (EsFilaActiva(filaBorradorActual))
            {
                filaBorradorActual!["Nombre"] = med.Nombre;
                filaBorradorActual!["Cantidad"] = cantidad;
                filaBorradorActual!["Precio"] = montoCompra;
            }
            else
            {
                tablaComprados.Rows.Add(med.Nombre, cantidad, montoCompra);
            }

            filaBorradorActual = null;
            idEnBorradorActual = null;
            totalAcumulado += montoCompra;

            gridView1.BestFitColumns();
            LimpiarSeleccionActual();
            CargarCatalogoDesdeBD();
            ActualizarEtiquetaTotal();
        }

        // simpleButton4 = Emitir y Guardar Factura (permite seguir comprando)
        private void SimpleButton4_Click(object? sender, EventArgs e)
        {
            EliminarBorradorActual();

            if (tablaComprados.Rows.Count == 0 || totalAcumulado <= 0)
            {
                XtraMessageBox.Show(
                    "Agregue y confirme al menos un medicamento antes de generar la factura.",
                    "Sin productos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string cliente = textEdit1.Text.Trim();
            string telefono = textEdit2.Text.Trim();

            if (string.IsNullOrWhiteSpace(cliente))
            {
                XtraMessageBox.Show(
                    "Ingrese el nombre del cliente para la factura.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                textEdit1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(telefono))
            {
                XtraMessageBox.Show(
                    "Ingrese el número de teléfono del cliente.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                textEdit2.Focus();
                return;
            }

            var calc = CalcularTotalesFactura(totalAcumulado);
            string fechaActual = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            var detalleBD = new StringBuilder();
            foreach (DataRow fila in tablaComprados.Rows)
            {
                string prod = fila["Nombre"]?.ToString() ?? "";
                int cant = Convert.ToInt32(fila["Cantidad"]);
                decimal sub = Convert.ToDecimal(fila["Precio"]);
                detalleBD.AppendLine($"{cant}x {prod} = L {sub:0.00}");
            }

            long numeroFactura = 0;

            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                string sql = @"
                    INSERT INTO Facturas (Fecha, Cliente, Telefono, EsTerceraEdad, Subtotal, Descuento, Impuesto, Total, Detalle)
                    VALUES (@fecha, @cliente, @telefono, @terceraEdad, @subtotal, @descuento, @impuesto, @total, @detalle);
                    SELECT last_insert_rowid();";

                using (var comando = new SqliteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@fecha", fechaActual);
                    comando.Parameters.AddWithValue("@cliente", cliente);
                    comando.Parameters.AddWithValue("@telefono", telefono);
                    comando.Parameters.AddWithValue("@terceraEdad", checkEdit1.Checked ? 1 : 0);
                    comando.Parameters.AddWithValue("@subtotal", calc.subtotal);
                    comando.Parameters.AddWithValue("@descuento", calc.descuento);
                    comando.Parameters.AddWithValue("@impuesto", calc.impuesto);
                    comando.Parameters.AddWithValue("@total", calc.total);
                    comando.Parameters.AddWithValue("@detalle", detalleBD.ToString().Trim());

                    numeroFactura = Convert.ToInt64(comando.ExecuteScalar() ?? 0L);
                }
            }

            using (var frmFactura = new FormFactura(
                numeroFactura,
                fechaActual,
                cliente,
                telefono,
                checkEdit1.Checked,
                tablaComprados,
                calc.subtotal,
                calc.descuento,
                calc.impuesto,
                calc.total))
            {
                frmFactura.ShowDialog(this);
            }

            SincronizarBorradorEnTabla();
            ActualizarEtiquetaTotal();
        }

        // simpleButton2 = Limpiar todo para una nueva orden
        private void SimpleButton2_Click(object? sender, EventArgs e)
        {
            tablaComprados.Clear();
            filaBorradorActual = null;
            idEnBorradorActual = null;
            totalAcumulado = 0m;

            actualizandoControles = true;
            textEdit1.Text = string.Empty;
            textEdit2.Text = string.Empty;
            checkEdit1.Checked = false;
            actualizandoControles = false;

            LimpiarSeleccionActual();
            CargarNombresEnCombo(null);
            ActualizarEtiquetaTotal();
        }

        // simpleButton3 = Regresar al Login
        private void SimpleButton3_Click(object? sender, EventArgs e)
        {
            FormLogin login = new FormLogin();
            login.Show();
            this.Close();
        }

        private void LimpiarSeleccionActual()
        {
            actualizandoControles = true;
            comboBoxEdit1.Text = string.Empty;
            comboBoxEdit2.Text = string.Empty;
            spinEdit1.Properties.MinValue = 0;
            spinEdit1.Value = 0;
            actualizandoControles = false;
        }
    }
}