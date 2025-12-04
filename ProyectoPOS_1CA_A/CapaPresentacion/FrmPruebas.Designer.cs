namespace ProyectoPOS_1CA_A.CapaPresentacion
{
    partial class FrmPruebas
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
            this.btnStock = new System.Windows.Forms.Button();
            this.btnClientesActivos = new System.Windows.Forms.Button();
            this.btnProbarPagos = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnValidarVenta = new System.Windows.Forms.Button();
            this.btnPruebaDeVentaRapida = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnStock
            // 
            this.btnStock.Location = new System.Drawing.Point(125, 115);
            this.btnStock.Name = "btnStock";
            this.btnStock.Size = new System.Drawing.Size(75, 23);
            this.btnStock.TabIndex = 0;
            this.btnStock.Text = "Stock";
            this.btnStock.UseVisualStyleBackColor = true;
            this.btnStock.Click += new System.EventHandler(this.btnStock_Click);
            // 
            // btnClientesActivos
            // 
            this.btnClientesActivos.Location = new System.Drawing.Point(286, 115);
            this.btnClientesActivos.Name = "btnClientesActivos";
            this.btnClientesActivos.Size = new System.Drawing.Size(110, 23);
            this.btnClientesActivos.TabIndex = 1;
            this.btnClientesActivos.Text = "Clientes Activos";
            this.btnClientesActivos.UseVisualStyleBackColor = true;
            this.btnClientesActivos.Click += new System.EventHandler(this.btnClientesActivos_Click);
            // 
            // btnProbarPagos
            // 
            this.btnProbarPagos.Location = new System.Drawing.Point(428, 115);
            this.btnProbarPagos.Name = "btnProbarPagos";
            this.btnProbarPagos.Size = new System.Drawing.Size(92, 23);
            this.btnProbarPagos.TabIndex = 2;
            this.btnProbarPagos.Text = "Probar Pagos";
            this.btnProbarPagos.UseVisualStyleBackColor = true;
            this.btnProbarPagos.Click += new System.EventHandler(this.btnProbarPagos_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(589, 115);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 23);
            this.btnCerrar.TabIndex = 3;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnValidarVenta
            // 
            this.btnValidarVenta.Location = new System.Drawing.Point(125, 191);
            this.btnValidarVenta.Name = "btnValidarVenta";
            this.btnValidarVenta.Size = new System.Drawing.Size(128, 23);
            this.btnValidarVenta.TabIndex = 4;
            this.btnValidarVenta.Text = "Validar Venta";
            this.btnValidarVenta.UseVisualStyleBackColor = true;
            this.btnValidarVenta.Click += new System.EventHandler(this.btnValidarVenta_Click);
            // 
            // btnPruebaDeVentaRapida
            // 
            this.btnPruebaDeVentaRapida.Location = new System.Drawing.Point(319, 190);
            this.btnPruebaDeVentaRapida.Name = "btnPruebaDeVentaRapida";
            this.btnPruebaDeVentaRapida.Size = new System.Drawing.Size(112, 43);
            this.btnPruebaDeVentaRapida.TabIndex = 5;
            this.btnPruebaDeVentaRapida.Text = "Prueba De Venta Rapida";
            this.btnPruebaDeVentaRapida.UseVisualStyleBackColor = true;
            this.btnPruebaDeVentaRapida.Click += new System.EventHandler(this.btnPruebaDeVentaRapida_Click);
            // 
            // FrmPruebas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnPruebaDeVentaRapida);
            this.Controls.Add(this.btnValidarVenta);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnProbarPagos);
            this.Controls.Add(this.btnClientesActivos);
            this.Controls.Add(this.btnStock);
            this.Name = "FrmPruebas";
            this.Text = "FrmPruebas";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnStock;
        private System.Windows.Forms.Button btnClientesActivos;
        private System.Windows.Forms.Button btnProbarPagos;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnValidarVenta;
        private System.Windows.Forms.Button btnPruebaDeVentaRapida;
    }
}