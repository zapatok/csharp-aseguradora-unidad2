namespace WinFormAseguradora
{
    partial class FrmListado
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnListar = new System.Windows.Forms.Button();
            this.lstListado = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // btnListar
            //
            this.btnListar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnListar.Location = new System.Drawing.Point(340, 50);
            this.btnListar.Name = "btnListar";
            this.btnListar.Size = new System.Drawing.Size(220, 40);
            this.btnListar.TabIndex = 0;
            this.btnListar.Text = "Listar Clientes y Pólizas";
            this.btnListar.UseVisualStyleBackColor = true;
            this.btnListar.Click += new System.EventHandler(this.btnListar_Click);
            //
            // lstListado
            //
            this.lstListado.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstListado.Location = new System.Drawing.Point(30, 110);
            this.lstListado.Multiline = true;
            this.lstListado.Name = "lstListado";
            this.lstListado.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.lstListado.Size = new System.Drawing.Size(830, 350);
            this.lstListado.TabIndex = 1;
            this.lstListado.TextChanged += new System.EventHandler(this.lstListado_TextChanged);
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(30, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(360, 20);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "Listado Integrado de Clientes y Pólizas Asociadas";
            //
            // FrmListado
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 480);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lstListado);
            this.Controls.Add(this.btnListar);
            this.Name = "FrmListado";
            this.Text = "Listado Clientes y Pólizas";
            this.Load += new System.EventHandler(this.FrmListado_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnListar;
        private System.Windows.Forms.TextBox lstListado;
        private System.Windows.Forms.Label lblTitulo;
    }
}
