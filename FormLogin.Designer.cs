namespace FHARMACY
{
    partial class FormLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            panelControl1 = new DevExpress.XtraEditors.PanelControl();
            simpleButton3 = new DevExpress.XtraEditors.SimpleButton();
            simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            textEdit2 = new DevExpress.XtraEditors.TextEdit();
            textEdit1 = new DevExpress.XtraEditors.TextEdit();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            imageSlider1 = new DevExpress.XtraEditors.Controls.ImageSlider();
            ((System.ComponentModel.ISupportInitialize)panelControl1).BeginInit();
            panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)textEdit2.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEdit1.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)imageSlider1).BeginInit();
            SuspendLayout();
            // 
            // panelControl1
            // 
            panelControl1.ContentImage = (Image)resources.GetObject("panelControl1.ContentImage");
            panelControl1.ContentImageAlignment = ContentAlignment.BottomCenter;
            panelControl1.Controls.Add(imageSlider1);
            panelControl1.Controls.Add(simpleButton3);
            panelControl1.Controls.Add(simpleButton2);
            panelControl1.Controls.Add(simpleButton1);
            panelControl1.Controls.Add(textEdit2);
            panelControl1.Controls.Add(textEdit1);
            panelControl1.Controls.Add(labelControl3);
            panelControl1.Controls.Add(labelControl2);
            panelControl1.Controls.Add(labelControl1);
            panelControl1.Location = new Point(14, 0);
            panelControl1.Margin = new Padding(4, 4, 4, 4);
            panelControl1.Name = "panelControl1";
            panelControl1.Size = new Size(654, 369);
            panelControl1.TabIndex = 0;
            // 
            // simpleButton3
            // 
            simpleButton3.Appearance.Font = new Font("Times New Roman", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            simpleButton3.Appearance.Options.UseFont = true;
            simpleButton3.Location = new Point(426, 276);
            simpleButton3.Margin = new Padding(4, 4, 4, 4);
            simpleButton3.Name = "simpleButton3";
            simpleButton3.Size = new Size(163, 29);
            simpleButton3.TabIndex = 10;
            simpleButton3.Text = "Salir";
            // 
            // simpleButton2
            // 
            simpleButton2.Appearance.Font = new Font("Times New Roman", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            simpleButton2.Appearance.Options.UseFont = true;
            simpleButton2.Location = new Point(237, 276);
            simpleButton2.Margin = new Padding(4, 4, 4, 4);
            simpleButton2.Name = "simpleButton2";
            simpleButton2.Size = new Size(163, 29);
            simpleButton2.TabIndex = 9;
            simpleButton2.Text = "Comprador en Linea";
            // 
            // simpleButton1
            // 
            simpleButton1.Appearance.Font = new Font("Times New Roman", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            simpleButton1.Appearance.ForeColor = Color.Black;
            simpleButton1.Appearance.Options.UseFont = true;
            simpleButton1.Appearance.Options.UseForeColor = true;
            simpleButton1.Location = new Point(99, 276);
            simpleButton1.Margin = new Padding(4, 4, 4, 4);
            simpleButton1.Name = "simpleButton1";
            simpleButton1.Size = new Size(117, 29);
            simpleButton1.TabIndex = 8;
            simpleButton1.Text = "Iniciar Sesión";
            // 
            // textEdit2
            // 
            textEdit2.Location = new Point(201, 165);
            textEdit2.Margin = new Padding(4, 4, 4, 4);
            textEdit2.Name = "textEdit2";
            textEdit2.Properties.Name = "textEdit2";
            textEdit2.Properties.PasswordChar = '*';
            textEdit2.Size = new Size(284, 28);
            textEdit2.TabIndex = 4;
            // 
            // textEdit1
            // 
            textEdit1.Location = new Point(201, 92);
            textEdit1.Margin = new Padding(4, 4, 4, 4);
            textEdit1.Name = "textEdit1";
            textEdit1.Size = new Size(284, 28);
            textEdit1.TabIndex = 3;
            // 
            // labelControl3
            // 
            labelControl3.Appearance.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelControl3.Appearance.Options.UseFont = true;
            labelControl3.Location = new Point(77, 166);
            labelControl3.Margin = new Padding(4, 4, 4, 4);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new Size(100, 22);
            labelControl3.TabIndex = 2;
            labelControl3.Text = "Contraseña:";
            // 
            // labelControl2
            // 
            labelControl2.Appearance.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelControl2.Appearance.Options.UseFont = true;
            labelControl2.Location = new Point(77, 94);
            labelControl2.Margin = new Padding(4, 4, 4, 4);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new Size(69, 22);
            labelControl2.TabIndex = 1;
            labelControl2.Text = "Usuario:";
            // 
            // labelControl1
            // 
            labelControl1.Appearance.Font = new Font("Monotype Corsiva", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Location = new Point(184, 14);
            labelControl1.Margin = new Padding(4, 4, 4, 4);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(257, 22);
            labelControl1.TabIndex = 0;
            labelControl1.Text = "Lumina Pharmacy-Iniciar Sesion";
            // 
            // imageSlider1
            // 
            imageSlider1.CurrentImageIndex = 0;
            imageSlider1.Images.Add((Image)resources.GetObject("imageSlider1.Images"));
            imageSlider1.LayoutMode = DevExpress.Utils.Drawing.ImageLayoutMode.ZoomInside;
            imageSlider1.Location = new Point(510, 94);
            imageSlider1.Name = "imageSlider1";
            imageSlider1.Size = new Size(108, 99);
            imageSlider1.TabIndex = 11;
            imageSlider1.Text = "imageSlider1";
            // 
            // FormLogin
            // 
            Appearance.Options.UseFont = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 383);
            Controls.Add(panelControl1);
            Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FormLogin";
            Text = "Registro";
            ((System.ComponentModel.ISupportInitialize)panelControl1).EndInit();
            panelControl1.ResumeLayout(false);
            panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)textEdit2.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEdit1.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)imageSlider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textEdit2;
        private DevExpress.XtraEditors.TextEdit textEdit1;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.SimpleButton simpleButton3;
        private DevExpress.XtraEditors.Controls.ImageSlider imageSlider1;
    }
}
