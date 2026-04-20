namespace WinFormAseguradora
{
    partial class FrmAdquirir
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRut = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCotizar = new System.Windows.Forms.Button();
            this.btnAdquirir = new System.Windows.Forms.Button();
            this.lblUF = new System.Windows.Forms.Label();
            this.lstResumen = new System.Windows.Forms.TextBox();
            this.lblResumen = new System.Windows.Forms.Label();
            this.lstCli = new System.Windows.Forms.TextBox();
            this.lblCli = new System.Windows.Forms.Label();
            this.lstPol = new System.Windows.Forms.TextBox();
            this.lblPol = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            //
            // groupBox1
            //
            this.groupBox1.Controls.Add(this.txtCodigo);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtRut);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(20, 60);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(440, 140);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Datos de la Adquisición";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "RUT CLIENTE";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            //
            // txtRut
            //
            this.txtRut.Location = new System.Drawing.Point(180, 37);
            this.txtRut.Name = "txtRut";
            this.txtRut.Size = new System.Drawing.Size(220, 20);
            this.txtRut.TabIndex = 1;
            this.txtRut.TextChanged += new System.EventHandler(this.txtRut_TextChanged);
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(130, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "CÓDIGO PÓLIZA";
            //
            // txtCodigo
            //
            this.txtCodigo.Location = new System.Drawing.Point(180, 77);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(220, 20);
            this.txtCodigo.TabIndex = 3;
            //
            // btnCotizar
            //
            this.btnCotizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCotizar.Location = new System.Drawing.Point(60, 220);
            this.btnCotizar.Name = "btnCotizar";
            this.btnCotizar.Size = new System.Drawing.Size(160, 40);
            this.btnCotizar.TabIndex = 4;
            this.btnCotizar.Text = "Cotizar";
            this.btnCotizar.UseVisualStyleBackColor = true;
            this.btnCotizar.Click += new System.EventHandler(this.btnCotizar_Click);
            //
            // btnAdquirir
            //
            this.btnAdquirir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnAdquirir.Location = new System.Drawing.Point(260, 220);
            this.btnAdquirir.Name = "btnAdquirir";
            this.btnAdquirir.Size = new System.Drawing.Size(160, 40);
            this.btnAdquirir.TabIndex = 5;
            this.btnAdquirir.Text = "Adquirir";
            this.btnAdquirir.UseVisualStyleBackColor = true;
            this.btnAdquirir.Click += new System.EventHandler(this.btnAdquirir_Click);
            //
            // lblUF
            //
            this.lblUF.AutoSize = true;
            this.lblUF.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblUF.Location = new System.Drawing.Point(30, 25);
            this.lblUF.Name = "lblUF";
            this.lblUF.Size = new System.Drawing.Size(165, 17);
            this.lblUF.TabIndex = 6;
            this.lblUF.Text = "Valor UF actual:";
            //
            // lblResumen
            //
            this.lblResumen.AutoSize = true;
            this.lblResumen.Location = new System.Drawing.Point(20, 285);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(70, 13);
            this.lblResumen.TabIndex = 7;
            this.lblResumen.Text = "Resumen:";
            //
            // lstResumen
            //
            this.lstResumen.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstResumen.Location = new System.Drawing.Point(20, 305);
            this.lstResumen.Multiline = true;
            this.lstResumen.Name = "lstResumen";
            this.lstResumen.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.lstResumen.Size = new System.Drawing.Size(440, 230);
            this.lstResumen.TabIndex = 8;
            this.lstResumen.TextChanged += new System.EventHandler(this.lstResumen_TextChanged);
            //
            // lblCli
            //
            this.lblCli.AutoSize = true;
            this.lblCli.Location = new System.Drawing.Point(485, 60);
            this.lblCli.Name = "lblCli";
            this.lblCli.Size = new System.Drawing.Size(150, 13);
            this.lblCli.TabIndex = 9;
            this.lblCli.Text = "Clientes registrados:";
            //
            // lstCli
            //
            this.lstCli.Location = new System.Drawing.Point(485, 80);
            this.lstCli.Multiline = true;
            this.lstCli.Name = "lstCli";
            this.lstCli.ReadOnly = true;
            this.lstCli.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.lstCli.Size = new System.Drawing.Size(390, 200);
            this.lstCli.TabIndex = 10;
            //
            // lblPol
            //
            this.lblPol.AutoSize = true;
            this.lblPol.Location = new System.Drawing.Point(485, 295);
            this.lblPol.Name = "lblPol";
            this.lblPol.Size = new System.Drawing.Size(150, 13);
            this.lblPol.TabIndex = 11;
            this.lblPol.Text = "Pólizas disponibles:";
            //
            // lstPol
            //
            this.lstPol.Location = new System.Drawing.Point(485, 315);
            this.lstPol.Multiline = true;
            this.lstPol.Name = "lstPol";
            this.lstPol.ReadOnly = true;
            this.lstPol.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.lstPol.Size = new System.Drawing.Size(390, 220);
            this.lstPol.TabIndex = 12;
            //
            // FrmAdquirir
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 555);
            this.Controls.Add(this.lblPol);
            this.Controls.Add(this.lstPol);
            this.Controls.Add(this.lblCli);
            this.Controls.Add(this.lstCli);
            this.Controls.Add(this.lstResumen);
            this.Controls.Add(this.lblResumen);
            this.Controls.Add(this.lblUF);
            this.Controls.Add(this.btnAdquirir);
            this.Controls.Add(this.btnCotizar);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmAdquirir";
            this.Text = "Adquirir Póliza";
            this.Load += new System.EventHandler(this.FrmAdquirir_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtRut;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCotizar;
        private System.Windows.Forms.Button btnAdquirir;
        private System.Windows.Forms.Label lblUF;
        private System.Windows.Forms.TextBox lstResumen;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.TextBox lstCli;
        private System.Windows.Forms.Label lblCli;
        private System.Windows.Forms.TextBox lstPol;
        private System.Windows.Forms.Label lblPol;
    }
}
