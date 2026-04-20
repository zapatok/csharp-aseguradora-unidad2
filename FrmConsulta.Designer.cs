namespace WinFormAseguradora
{
    partial class FrmConsulta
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
            this.btnConsultar = new System.Windows.Forms.Button();
            this.txtRut = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lstResultado = new System.Windows.Forms.TextBox();
            this.lblRes = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            //
            // groupBox1
            //
            this.groupBox1.Controls.Add(this.btnConsultar);
            this.groupBox1.Controls.Add(this.txtRut);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(25, 20);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(550, 80);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Consulta de Cliente y Pólizas Asociadas";
            //
            // btnConsultar
            //
            this.btnConsultar.Location = new System.Drawing.Point(380, 30);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(130, 30);
            this.btnConsultar.TabIndex = 2;
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.UseVisualStyleBackColor = true;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            //
            // txtRut
            //
            this.txtRut.Location = new System.Drawing.Point(140, 35);
            this.txtRut.Name = "txtRut";
            this.txtRut.Size = new System.Drawing.Size(200, 20);
            this.txtRut.TabIndex = 1;
            this.txtRut.TextChanged += new System.EventHandler(this.txtRut_TextChanged);
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "RUT CLIENTE:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            //
            // lstResultado
            //
            this.lstResultado.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstResultado.Location = new System.Drawing.Point(25, 145);
            this.lstResultado.Multiline = true;
            this.lstResultado.Name = "lstResultado";
            this.lstResultado.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.lstResultado.Size = new System.Drawing.Size(550, 310);
            this.lstResultado.TabIndex = 1;
            this.lstResultado.TextChanged += new System.EventHandler(this.lstResultado_TextChanged);
            //
            // lblRes
            //
            this.lblRes.AutoSize = true;
            this.lblRes.Location = new System.Drawing.Point(25, 120);
            this.lblRes.Name = "lblRes";
            this.lblRes.Size = new System.Drawing.Size(120, 13);
            this.lblRes.TabIndex = 2;
            this.lblRes.Text = "Resultado de la Consulta:";
            //
            // FrmConsulta
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 475);
            this.Controls.Add(this.lblRes);
            this.Controls.Add(this.lstResultado);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmConsulta";
            this.Text = "Consulta Clientes y Pólizas";
            this.Load += new System.EventHandler(this.FrmConsulta_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.TextBox txtRut;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox lstResultado;
        private System.Windows.Forms.Label lblRes;
    }
}
