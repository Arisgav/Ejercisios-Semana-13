namespace Ejercisio1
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
            this.label1 = new System.Windows.Forms.Label();
            this.BtnGenerar = new System.Windows.Forms.Button();
            this.TboxNumeroBase = new System.Windows.Forms.TextBox();
            this.LboxNumeros = new System.Windows.Forms.ListBox();
            this.BtnBusquedaBinaria = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(122, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Introduzca un numero";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // BtnGenerar
            // 
            this.BtnGenerar.Location = new System.Drawing.Point(374, 63);
            this.BtnGenerar.Name = "BtnGenerar";
            this.BtnGenerar.Size = new System.Drawing.Size(110, 46);
            this.BtnGenerar.TabIndex = 1;
            this.BtnGenerar.Text = "Generar numeros";
            this.BtnGenerar.UseVisualStyleBackColor = true;
            this.BtnGenerar.Click += new System.EventHandler(this.BtnGenerar_Click);
            // 
            // TboxNumeroBase
            // 
            this.TboxNumeroBase.Location = new System.Drawing.Point(243, 77);
            this.TboxNumeroBase.Name = "TboxNumeroBase";
            this.TboxNumeroBase.Size = new System.Drawing.Size(110, 20);
            this.TboxNumeroBase.TabIndex = 2;
            this.TboxNumeroBase.TextChanged += new System.EventHandler(this.TboxNumeroBase_TextChanged);
            // 
            // LboxNumeros
            // 
            this.LboxNumeros.FormattingEnabled = true;
            this.LboxNumeros.Location = new System.Drawing.Point(125, 126);
            this.LboxNumeros.Name = "LboxNumeros";
            this.LboxNumeros.Size = new System.Drawing.Size(358, 277);
            this.LboxNumeros.TabIndex = 3;
            this.LboxNumeros.SelectedIndexChanged += new System.EventHandler(this.LboxNumeros_SelectedIndexChanged);
            // 
            // BtnBusquedaBinaria
            // 
            this.BtnBusquedaBinaria.Location = new System.Drawing.Point(504, 63);
            this.BtnBusquedaBinaria.Name = "BtnBusquedaBinaria";
            this.BtnBusquedaBinaria.Size = new System.Drawing.Size(75, 46);
            this.BtnBusquedaBinaria.TabIndex = 4;
            this.BtnBusquedaBinaria.Text = "Busqueda Binaria";
            this.BtnBusquedaBinaria.UseVisualStyleBackColor = true;
            this.BtnBusquedaBinaria.Click += new System.EventHandler(this.BtnBusquedaLineal_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtnBusquedaBinaria);
            this.Controls.Add(this.LboxNumeros);
            this.Controls.Add(this.TboxNumeroBase);
            this.Controls.Add(this.BtnGenerar);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnGenerar;
        private System.Windows.Forms.TextBox TboxNumeroBase;
        private System.Windows.Forms.ListBox LboxNumeros;
        private System.Windows.Forms.Button BtnBusquedaBinaria;
    }
}

