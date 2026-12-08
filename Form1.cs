using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Microsoft.Data.Sqlite;

namespace FHARMACY
{
    public partial class Form1 : XtraForm
    {
        private static readonly string rutaDb = Path.Combine(AppContext.BaseDirectory, "farmacia.db");
        private string cadenaConexion = $"Data Source={rutaDb}";
        private int idSeleccionado = 0;

        public Form1()
        {
            InitializeComponent();

            InicializarBaseDatos();
            CargarCategorias();
            CargarMedicamentos();

            comboBoxEdit1.SelectedIndexChanged += ComboBoxEdit1_SelectedIndexChanged;
            simpleButton1.Click += SimpleButton1_Click;
            simpleButton2.Click += SimpleButton2_Click;
            simpleButton3.Click += SimpleButton3_Click;
            simpleButton4.Click += SimpleButton4_Click;
            gridView1.FocusedRowChanged += GridView1_FocusedRowChanged;
            gridView1.RowClick += GridView1_RowClick;
        }

        private void InicializarBaseDatos()
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                string sql = @"
                    CREATE TABLE IF NOT EXISTS Medicamentos (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Categoria TEXT NOT NULL,
                        Nombre TEXT NOT NULL,
                        Precio REAL NOT NULL,
                        Stock INTEGER NOT NULL
                    );";

                using (var comando = new SqliteCommand(sql, conexion))
                {
                    comando.ExecuteNonQuery();
                }
            }
        }

        private void CargarCategorias()
        {
            comboBoxEdit1.Properties.Items.Clear();
            comboBoxEdit1.Properties.Items.AddRange(new string[]
            {
                "Analgésico",
                "Antibiótico",
                "Antiinflamatorio",
                "Antigripal",
                "Vitaminas y Suplementos",
                "Jarabe",
                "Gastrointestinal",
                "Dermatológico",
                "Oftálmico",
                "Cardiometabólico",
                "Respiratorio",
                "Pediátrico",
                "Salud Femenina",
                "Primeros Auxilios",
                "Antialérgico"
            });
        }

        private void ComboBoxEdit1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CargarMedicamentosPorCategoria(comboBoxEdit1.Text.Trim(), limpiarSeleccion: true);
        }

        private void CargarMedicamentosPorCategoria(string categoria, bool limpiarSeleccion)
        {
            comboBoxEdit2.Properties.Items.Clear();
            if (limpiarSeleccion)
            {
                comboBoxEdit2.Text = string.Empty;
            }

            switch (categoria)
            {
                case "Analgésico":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Paracetamol 500mg",
                        "Acetaminofén 500mg",
                        "Ibuprofeno 400mg",
                        "Metamizol Sódico 500mg",
                        "Tramadol 50mg"
                    });
                    break;

                case "Antibiótico":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Amoxicilina 500mg",
                        "Azitromicina 500mg",
                        "Ciprofloxacino 500mg",
                        "Cefalexina 500mg",
                        "Doxiciclina 100mg"
                    });
                    break;

                case "Antiinflamatorio":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Diclofenaco 50mg",
                        "Naproxeno 500mg",
                        "Meloxicam 15mg",
                        "Ketorolaco 10mg",
                        "Celecoxib 200mg"
                    });
                    break;

                case "Antigripal":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Loratadina 10mg",
                        "Cetirizina 10mg",
                        "Tabcin Gripe y Tos",
                        "Desenfriol D",
                        "Clorfenamina 4mg"
                    });
                    break;

                case "Vitaminas y Suplementos":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Vitamina C 1000mg",
                        "Complejo B",
                        "Vitamina D3 2000 UI",
                        "Ácido Fólico 5mg",
                        "Omega 3 1000mg"
                    });
                    break;

                case "Jarabe":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Ambroxol Jarabe",
                        "Dextrometorfano Jarabe",
                        "Loratadina Jarabe",
                        "Salbutamol Jarabe",
                        "Guaifenesina Jarabe"
                    });
                    break;

                case "Gastrointestinal":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Omeprazol 20mg",
                        "Famotidina 20mg",
                        "Sales de Rehidratación Oral",
                        "Simeticona 80mg",
                        "Loperamida 2mg"
                    });
                    break;

                case "Dermatológico":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Clotrimazol Crema 1%",
                        "Hidrocortisona Crema 1%",
                        "Diclofenaco Gel 1%",
                        "Ungüento Cicatrizante",
                        "Loción de Calamina"
                    });
                    break;

                case "Oftálmico":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Lágrimas Artificiales",
                        "Antialérgico Oftálmico",
                        "Descongestionante Ocular",
                        "Tobramicina Oftálmica",
                        "Gel Humectante Ocular"
                    });
                    break;

                case "Cardiometabólico":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Losartán 50mg",
                        "Atorvastatina 20mg",
                        "Metformina 850mg",
                        "Amlodipino 5mg",
                        "Ácido Acetilsalicílico 100mg"
                    });
                    break;

                case "Respiratorio":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Salbutamol Inhalador 100mcg",
                        "Montelukast 10mg",
                        "Budesonida Nasal 64mcg",
                        "Bromuro de Ipratropio",
                        "Acetilcisteína 600mg"
                    });
                    break;

                case "Pediátrico":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Acetaminofén Suspensión Infantil",
                        "Ibuprofeno Suspensión Infantil",
                        "Simeticona Gotas Pediátricas",
                        "Pomada Antipañalitis",
                        "Electrolitos Pediátricos"
                    });
                    break;

                case "Salud Femenina":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Clotrimazol Óvulos",
                        "Suplemento Prenatal",
                        "Hierro + Ácido Fólico",
                        "Gel Hidratante Íntimo",
                        "Analgésico Cólico Menstrual"
                    });
                    break;

                case "Primeros Auxilios":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Clorhexidina Solución Antiséptica",
                        "Curitas Surtidas",
                        "Gasas Estériles",
                        "Venda Elástica",
                        "Cinta Microporosa"
                    });
                    break;

                case "Antialérgico":
                    comboBoxEdit2.Properties.Items.AddRange(new string[]
                    {
                        "Fexofenadina 120mg",
                        "Levocetirizina 5mg",
                        "Desloratadina 5mg",
                        "Ebastina 10mg",
                        "Bilastina 20mg"
                    });
                    break;
            }
        }

        private bool ExisteMedicamentoConNombre(string nombre, int idExcluir)
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                string sql = @"
                    SELECT COUNT(1)
                    FROM Medicamentos
                    WHERE LOWER(TRIM(Nombre)) = LOWER(TRIM(@nombre))
                      AND Id != @idExcluir;";

                using (var comando = new SqliteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", nombre);
                    comando.Parameters.AddWithValue("@idExcluir", idExcluir);

                    long cantidad = Convert.ToInt64(comando.ExecuteScalar());
                    return cantidad > 0;
                }
            }
        }

        private void CargarMedicamentos()
        {
            DataTable tabla = new DataTable();
            tabla.Columns.Add("Id", typeof(int));
            tabla.Columns.Add("Categoria", typeof(string));
            tabla.Columns.Add("Nombre", typeof(string));
            tabla.Columns.Add("Precio", typeof(decimal));
            tabla.Columns.Add("Stock", typeof(int));

            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                string sql = "SELECT Id, Categoria, Nombre, Precio, Stock FROM Medicamentos";

                using (var comando = new SqliteCommand(sql, conexion))
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        tabla.Rows.Add(
                            lector.GetInt32(0),
                            lector.GetString(1),
                            lector.GetString(2),
                            Convert.ToDecimal(lector.GetDouble(3)),
                            lector.GetInt32(4)
                        );
                    }
                }
            }

            gridControl1.DataSource = tabla;
        }

        // simpleButton1 = Guardar / Actualizar
        private void SimpleButton1_Click(object? sender, EventArgs e)
        {
            string categoria = comboBoxEdit1.Text.Trim();
            string nombre = comboBoxEdit2.Text.Trim();

            if (string.IsNullOrWhiteSpace(categoria) || string.IsNullOrWhiteSpace(nombre))
            {
                XtraMessageBox.Show("Seleccione o escriba una categoría y el nombre exacto del medicamento.");
                return;
            }

            if (string.Equals(nombre, categoria, StringComparison.OrdinalIgnoreCase))
            {
                XtraMessageBox.Show("El nombre del medicamento no puede ser igual a la categoría.");
                return;
            }

            if (ExisteMedicamentoConNombre(nombre, idSeleccionado))
            {
                XtraMessageBox.Show("Ya existe un medicamento registrado con ese nombre.");
                return;
            }

            string precioTexto = textEdit1.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(precioTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precio) || precio <= 0)
            {
                XtraMessageBox.Show("Ingrese un precio válido mayor a 0.");
                return;
            }

            int stock = Convert.ToInt32(spinEdit1.Value);
            if (stock < 0)
            {
                XtraMessageBox.Show("Ingrese una cantidad de stock válida.");
                return;
            }

            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                string sql = idSeleccionado == 0
                    ? "INSERT INTO Medicamentos (Categoria, Nombre, Precio, Stock) VALUES (@categoria, @nombre, @precio, @stock)"
                    : "UPDATE Medicamentos SET Categoria = @categoria, Nombre = @nombre, Precio = @precio, Stock = @stock WHERE Id = @id";

                using (var comando = new SqliteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@categoria", categoria);
                    comando.Parameters.AddWithValue("@nombre", nombre);
                    comando.Parameters.AddWithValue("@precio", precio);
                    comando.Parameters.AddWithValue("@stock", stock);

                    if (idSeleccionado != 0)
                        comando.Parameters.AddWithValue("@id", idSeleccionado);

                    comando.ExecuteNonQuery();
                }
            }

            XtraMessageBox.Show(idSeleccionado == 0 ? "Medicamento guardado." : "Medicamento actualizado.");
            LimpiarCampos();
            CargarMedicamentos();
        }

        // simpleButton2 = Limpiar Campos
        private void SimpleButton2_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // simpleButton3 = Eliminar medicamento seleccionado
        private void SimpleButton3_Click(object? sender, EventArgs e)
        {
            if (gridView1.FocusedRowHandle >= 0)
            {
                object idObj = gridView1.GetFocusedRowCellValue("Id");
                if (idObj != null && idObj != DBNull.Value)
                {
                    idSeleccionado = Convert.ToInt32(idObj);
                }
            }

            if (idSeleccionado == 0)
            {
                XtraMessageBox.Show("Seleccione un medicamento de la tabla para eliminar.");
                return;
            }

            var confirmar = XtraMessageBox.Show("¿Seguro que desea eliminar este medicamento?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirmar != DialogResult.Yes)
                return;

            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                string sql = "DELETE FROM Medicamentos WHERE Id = @id";

                using (var comando = new SqliteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", idSeleccionado);
                    comando.ExecuteNonQuery();
                }
            }

            XtraMessageBox.Show("Medicamento eliminado.");
            LimpiarCampos();
            CargarMedicamentos();
        }

        // simpleButton4 = Regresar al Login
        private void SimpleButton4_Click(object? sender, EventArgs e)
        {
            FormLogin login = new FormLogin();
            login.Show();
            this.Close();
        }

        private void CargarFilaSeleccionada()
        {
            if (gridView1.FocusedRowHandle < 0)
                return;

            object idObj = gridView1.GetFocusedRowCellValue("Id");
            if (idObj == null || idObj == DBNull.Value)
                return;

            idSeleccionado = Convert.ToInt32(idObj);
            string categoria = gridView1.GetFocusedRowCellValue("Categoria")?.ToString() ?? "";
            string nombre = gridView1.GetFocusedRowCellValue("Nombre")?.ToString() ?? "";

            comboBoxEdit1.Text = categoria;
            CargarMedicamentosPorCategoria(categoria, limpiarSeleccion: false);
            comboBoxEdit2.Text = nombre;

            textEdit1.Text = gridView1.GetFocusedRowCellValue("Precio")?.ToString() ?? "";
            spinEdit1.Value = Convert.ToDecimal(gridView1.GetFocusedRowCellValue("Stock"));
        }

        private void GridView1_FocusedRowChanged(object? sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            CargarFilaSeleccionada();
        }

        private void GridView1_RowClick(object? sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            CargarFilaSeleccionada();
        }

        private void LimpiarCampos()
        {
            idSeleccionado = 0;
            comboBoxEdit1.Text = string.Empty;
            comboBoxEdit2.Properties.Items.Clear();
            comboBoxEdit2.Text = string.Empty;
            textEdit1.Text = string.Empty;
            spinEdit1.Value = 0;
        }
    }
}