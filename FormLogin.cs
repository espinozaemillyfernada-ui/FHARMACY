using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace FHARMACY
{
    public partial class FormLogin : XtraForm
    {
        public FormLogin()
        {
            InitializeComponent();

            // textEdit2 es la caja de contraseña
            textEdit2.Properties.PasswordChar = '*';

            // Conectamos los botones con sus eventos
            simpleButton1.Click += SimpleButton1_Click;
            simpleButton2.Click += SimpleButton2_Click;
            simpleButton3.Click += SimpleButton3_Click;
        }

        private void SimpleButton1_Click(object? sender, EventArgs e)
        {
            string usuario = textEdit1.Text.Trim();
            string clave = textEdit2.Text.Trim();

            if (usuario == "" || clave == "")
            {
                XtraMessageBox.Show("Ingrese usuario y contraseña.");
                return;
            }

            if (usuario == "admin" && clave == "1234")
            {
                this.Hide();
                var frmMedicamentos = new Form1();
                frmMedicamentos.ShowDialog();
                this.Show();
                textEdit2.Text = "";
            }
            else
            {
                XtraMessageBox.Show("Usuario o contraseña incorrectos.");
            }
        }

        private void SimpleButton2_Click(object? sender, EventArgs e)
        {
            this.Hide();
            var frmComprador = new FormComprador();
            frmComprador.ShowDialog();
            this.Show();
        }

        private void SimpleButton3_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}