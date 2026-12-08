using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace FHARMACY
{
    public partial class FormFactura : XtraForm
    {
        public FormFactura(
            long numeroFactura,
            string fecha,
            string cliente,
            string telefono,
            bool esTerceraEdad,
            DataTable detalleProductos,
            decimal subtotal,
            decimal descuento,
            decimal impuesto,
            decimal total)
        {
            InitializeComponent();
            ConstruirVistaFactura(
                numeroFactura,
                fecha,
                cliente,
                telefono,
                esTerceraEdad,
                detalleProductos,
                subtotal,
                descuento,
                impuesto,
                total);
        }

        private void ConstruirVistaFactura(
            long numeroFactura,
            string fecha,
            string cliente,
            string telefono,
            bool esTerceraEdad,
            DataTable detalleProductos,
            decimal subtotal,
            decimal descuento,
            decimal impuesto,
            decimal total)
        {
            this.Text = $"Factura #{numeroFactura:00000} - VitaCare Pharmacy";
            this.Size = new Size(440, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Appearance.BackColor = Color.White;
            this.Appearance.Options.UseBackColor = true;

            // 1. Encabezado superior
            var panelEncabezado = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 85,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            panelEncabezado.Appearance.BackColor = Color.FromArgb(27, 79, 114);
            panelEncabezado.Appearance.Options.UseBackColor = true;

            var lblTitulo = new LabelControl
            {
                Text = "VITACARE PHARMACY",
                Location = new Point(18, 14),
                AutoSizeMode = LabelAutoSizeMode.Horizontal
            };
            lblTitulo.Appearance.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblTitulo.Appearance.ForeColor = Color.White;

            var lblSubtitulo = new LabelControl
            {
                Text = $"FACTURA N.º {numeroFactura:00000}  |  {fecha}",
                Location = new Point(18, 48),
                AutoSizeMode = LabelAutoSizeMode.Horizontal
            };
            lblSubtitulo.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitulo.Appearance.ForeColor = Color.FromArgb(214, 234, 248);

            panelEncabezado.Controls.Add(lblTitulo);
            panelEncabezado.Controls.Add(lblSubtitulo);

            // 2. Datos del Cliente
            var panelCliente = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 88,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
            };
            panelCliente.Appearance.BackColor = Color.FromArgb(248, 249, 249);
            panelCliente.Appearance.Options.UseBackColor = true;

            var lblCliente = new LabelControl
            {
                Text = $"Cliente:  {cliente}",
                Location = new Point(18, 12),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(395, 22)
            };
            lblCliente.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCliente.Appearance.ForeColor = Color.FromArgb(33, 47, 61);

            var lblTelefono = new LabelControl
            {
                Text = $"Teléfono: {telefono}",
                Location = new Point(18, 36),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(395, 22)
            };
            lblTelefono.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            var lblBeneficio = new LabelControl
            {
                Text = esTerceraEdad
                    ? "Beneficio aplicado: Tercera Edad (25% de descuento)"
                    : "Beneficio aplicado: Tarifa General",
                Location = new Point(18, 60),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(395, 20)
            };
            lblBeneficio.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblBeneficio.Appearance.ForeColor = esTerceraEdad
                ? Color.FromArgb(30, 132, 73)
                : Color.FromArgb(93, 109, 126);

            panelCliente.Controls.Add(lblCliente);
            panelCliente.Controls.Add(lblTelefono);
            panelCliente.Controls.Add(lblBeneficio);

            // 3. Pie con Totales y Botón Cerrar
            var panelTotales = new PanelControl
            {
                Dock = DockStyle.Bottom,
                Height = 185,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
            };
            panelTotales.Appearance.BackColor = Color.FromArgb(244, 246, 247);
            panelTotales.Appearance.Options.UseBackColor = true;

            var lblSubtotal = CrearLineaTotal("Subtotal:", $"L {subtotal:0.00}", 14, false, Color.FromArgb(44, 62, 80));
            var lblDescuento = CrearLineaTotal("Descuento (25%):", $"-L {descuento:0.00}", 40, false, Color.FromArgb(30, 132, 73));
            var lblImpuesto = CrearLineaTotal("ISV (15%):", $"L {impuesto:0.00}", 66, false, Color.FromArgb(44, 62, 80));
            var lblTotal = CrearLineaTotal("TOTAL A PAGAR:", $"L {total:0.00}", 96, true, Color.FromArgb(11, 83, 69));

            var btnCerrar = new SimpleButton
            {
                Text = "Listo / Seguir Comprando",
                Size = new Size(200, 34),
                Location = new Point(115, 136)
            };
            btnCerrar.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCerrar.Appearance.BackColor = Color.FromArgb(27, 79, 114);
            btnCerrar.Appearance.ForeColor = Color.White;
            btnCerrar.Appearance.Options.UseBackColor = true;
            btnCerrar.Appearance.Options.UseForeColor = true;
            btnCerrar.Click += (s, e) => this.Close();

            panelTotales.Controls.AddRange(new Control[]
            {
                lblSubtotal.etiqueta, lblSubtotal.valor,
                lblDescuento.etiqueta, lblDescuento.valor,
                lblImpuesto.etiqueta, lblImpuesto.valor,
                lblTotal.etiqueta, lblTotal.valor,
                btnCerrar
            });

            // 4. Grid central con los productos facturados
            var gridDetalle = new GridControl
            {
                Dock = DockStyle.Fill,
                DataSource = detalleProductos.Copy()
            };
            var viewDetalle = new GridView(gridDetalle);
            gridDetalle.MainView = viewDetalle;
            viewDetalle.OptionsView.ShowGroupPanel = false;
            viewDetalle.OptionsBehavior.Editable = false;
            viewDetalle.Appearance.Row.Font = new Font("Segoe UI", 9.5F);
            viewDetalle.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            viewDetalle.PopulateColumns();

            if (viewDetalle.Columns["Precio"] != null)
            {
                viewDetalle.Columns["Precio"].Caption = "Importe (L)";
                viewDetalle.Columns["Precio"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                viewDetalle.Columns["Precio"].DisplayFormat.FormatString = "0.00";
            }
            viewDetalle.BestFitColumns();

            this.Controls.Add(gridDetalle);
            this.Controls.Add(panelTotales);
            this.Controls.Add(panelCliente);
            this.Controls.Add(panelEncabezado);
        }

        private (LabelControl etiqueta, LabelControl valor) CrearLineaTotal(
            string textoEtiqueta, string textoValor, int top, bool destacado, Color color)
        {
            var font = destacado
                ? new Font("Segoe UI", 11.5F, FontStyle.Bold)
                : new Font("Segoe UI", 9.5F, FontStyle.Regular);

            var lblIzq = new LabelControl
            {
                Text = textoEtiqueta,
                Location = new Point(18, top),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(250, 22)
            };
            lblIzq.Appearance.Font = font;
            lblIzq.Appearance.ForeColor = color;

            var lblDer = new LabelControl
            {
                Text = textoValor,
                Location = new Point(275, top),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(135, 22)
            };
            lblDer.Appearance.Font = font;
            lblDer.Appearance.ForeColor = color;
            lblDer.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

            return (lblIzq, lblDer);
        }
    }
}