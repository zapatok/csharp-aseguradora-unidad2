namespace WinFormAseguradora
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.clientesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarClientesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.polizasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarPolizasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultarClientesPolizasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adquisicionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.simularAdquisicionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listadoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listadoClientesPolizasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirDeAplicacionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clientesToolStripMenuItem,
            this.polizasToolStripMenuItem,
            this.consultaToolStripMenuItem,
            this.adquisicionToolStripMenuItem,
            this.listadoToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            //
            // clientesToolStripMenuItem
            //
            this.clientesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarClientesToolStripMenuItem});
            this.clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            this.clientesToolStripMenuItem.Size = new System.Drawing.Size(64, 20);
            this.clientesToolStripMenuItem.Text = "Clientes";
            this.clientesToolStripMenuItem.Click += new System.EventHandler(this.clientesToolStripMenuItem_Click);
            //
            // agregarClientesToolStripMenuItem
            //
            this.agregarClientesToolStripMenuItem.Name = "agregarClientesToolStripMenuItem";
            this.agregarClientesToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.agregarClientesToolStripMenuItem.Text = "Agregar Clientes";
            this.agregarClientesToolStripMenuItem.Click += new System.EventHandler(this.agregarClientesToolStripMenuItem_Click);
            //
            // polizasToolStripMenuItem
            //
            this.polizasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarPolizasToolStripMenuItem});
            this.polizasToolStripMenuItem.Name = "polizasToolStripMenuItem";
            this.polizasToolStripMenuItem.Size = new System.Drawing.Size(57, 20);
            this.polizasToolStripMenuItem.Text = "Pólizas";
            this.polizasToolStripMenuItem.Click += new System.EventHandler(this.polizasToolStripMenuItem_Click);
            //
            // agregarPolizasToolStripMenuItem
            //
            this.agregarPolizasToolStripMenuItem.Name = "agregarPolizasToolStripMenuItem";
            this.agregarPolizasToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.agregarPolizasToolStripMenuItem.Text = "Agregar Pólizas";
            this.agregarPolizasToolStripMenuItem.Click += new System.EventHandler(this.agregarPolizasToolStripMenuItem_Click);
            //
            // consultaToolStripMenuItem
            //
            this.consultaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.consultarClientesPolizasToolStripMenuItem});
            this.consultaToolStripMenuItem.Name = "consultaToolStripMenuItem";
            this.consultaToolStripMenuItem.Size = new System.Drawing.Size(67, 20);
            this.consultaToolStripMenuItem.Text = "Consulta";
            this.consultaToolStripMenuItem.Click += new System.EventHandler(this.consultaToolStripMenuItem_Click);
            //
            // consultarClientesPolizasToolStripMenuItem
            //
            this.consultarClientesPolizasToolStripMenuItem.Name = "consultarClientesPolizasToolStripMenuItem";
            this.consultarClientesPolizasToolStripMenuItem.Size = new System.Drawing.Size(272, 22);
            this.consultarClientesPolizasToolStripMenuItem.Text = "Consultar Clientes y Pólizas Asociadas";
            this.consultarClientesPolizasToolStripMenuItem.Click += new System.EventHandler(this.consultarClientesPolizasToolStripMenuItem_Click);
            //
            // adquisicionToolStripMenuItem
            //
            this.adquisicionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.simularAdquisicionToolStripMenuItem});
            this.adquisicionToolStripMenuItem.Name = "adquisicionToolStripMenuItem";
            this.adquisicionToolStripMenuItem.Size = new System.Drawing.Size(84, 20);
            this.adquisicionToolStripMenuItem.Text = "Adquisición";
            this.adquisicionToolStripMenuItem.Click += new System.EventHandler(this.adquisicionToolStripMenuItem_Click);
            //
            // simularAdquisicionToolStripMenuItem
            //
            this.simularAdquisicionToolStripMenuItem.Name = "simularAdquisicionToolStripMenuItem";
            this.simularAdquisicionToolStripMenuItem.Size = new System.Drawing.Size(245, 22);
            this.simularAdquisicionToolStripMenuItem.Text = "Adquirir Póliza";
            this.simularAdquisicionToolStripMenuItem.Click += new System.EventHandler(this.simularAdquisicionToolStripMenuItem_Click);
            //
            // listadoToolStripMenuItem
            //
            this.listadoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.listadoClientesPolizasToolStripMenuItem});
            this.listadoToolStripMenuItem.Name = "listadoToolStripMenuItem";
            this.listadoToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.listadoToolStripMenuItem.Text = "Listado";
            this.listadoToolStripMenuItem.Click += new System.EventHandler(this.listadoToolStripMenuItem_Click);
            //
            // listadoClientesPolizasToolStripMenuItem
            //
            this.listadoClientesPolizasToolStripMenuItem.Name = "listadoClientesPolizasToolStripMenuItem";
            this.listadoClientesPolizasToolStripMenuItem.Size = new System.Drawing.Size(260, 22);
            this.listadoClientesPolizasToolStripMenuItem.Text = "Listado Clientes y Pólizas Asociadas";
            this.listadoClientesPolizasToolStripMenuItem.Click += new System.EventHandler(this.listadoClientesPolizasToolStripMenuItem_Click);
            //
            // salirToolStripMenuItem
            //
            this.salirToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salirDeAplicacionToolStripMenuItem});
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(41, 20);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            //
            // salirDeAplicacionToolStripMenuItem
            //
            this.salirDeAplicacionToolStripMenuItem.Name = "salirDeAplicacionToolStripMenuItem";
            this.salirDeAplicacionToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.salirDeAplicacionToolStripMenuItem.Text = "Salir de Aplicación";
            this.salirDeAplicacionToolStripMenuItem.Click += new System.EventHandler(this.salirDeAplicacionToolStripMenuItem_Click);
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(290, 150);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(462, 29);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Gestión de Pólizas";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblSub.Location = new System.Drawing.Point(250, 200);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(310, 17);
            this.lblSub.TabIndex = 2;
            this.lblSub.Text = "Seleccione una opción del menú para comenzar";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Aseguradora - Unidad 2";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem clientesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarClientesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem polizasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarPolizasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarClientesPolizasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adquisicionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem simularAdquisicionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listadoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listadoClientesPolizasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirDeAplicacionToolStripMenuItem;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSub;
    }
}
