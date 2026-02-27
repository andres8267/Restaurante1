using System.Windows.Forms;

namespace Restaurante1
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
            this.dgvMenu = new System.Windows.Forms.DataGridView();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.txtSubtotal = new System.Windows.Forms.TextBox();
            this.txtImpuesto = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.txtHamburguesa = new System.Windows.Forms.TextBox();
            this.txtCerveza = new System.Windows.Forms.TextBox();
            this.txtGaseosa = new System.Windows.Forms.TextBox();
            this.txtEnsalada = new System.Windows.Forms.TextBox();
            this.txtSalchichas = new System.Windows.Forms.TextBox();
            this.txtRefresco = new System.Windows.Forms.TextBox();
            this.txtSopa = new System.Windows.Forms.TextBox();
            this.txtPostre = new System.Windows.Forms.TextBox();
            this.lblHamburguesa = new System.Windows.Forms.Label();
            this.lblCerveza = new System.Windows.Forms.Label();
            this.lblGaseosa = new System.Windows.Forms.Label();
            this.lblEnsalada = new System.Windows.Forms.Label();
            this.lblSalchichas = new System.Windows.Forms.Label();
            this.lblRefresco = new System.Windows.Forms.Label();
            this.lblSopa = new System.Windows.Forms.Label();
            this.lblPostre = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblImpuesto = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMenu
            // 
            this.dgvMenu.ColumnHeadersHeight = 29;
            this.dgvMenu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNombre,
            this.colPrecio});
            this.dgvMenu.Location = new System.Drawing.Point(325, 20);
            this.dgvMenu.Name = "dgvMenu";
            this.dgvMenu.RowHeadersWidth = 51;
            this.dgvMenu.Size = new System.Drawing.Size(285, 249);
            this.dgvMenu.TabIndex = 19;
            this.dgvMenu.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMenu_CellContentClick_1);
            // 
            // colNombre
            // 
            this.colNombre.HeaderText = "Menú";
            this.colNombre.MinimumWidth = 6;
            this.colNombre.Name = "colNombre";
            this.colNombre.Width = 150;
            // 
            // colPrecio
            // 
            this.colPrecio.HeaderText = "Precio $";
            this.colPrecio.MinimumWidth = 6;
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.Width = 80;
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(227, 363);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(75, 23);
            this.btnAceptar.TabIndex = 20;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(350, 363);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiar.TabIndex = 21;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(468, 363);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 22;
            this.btnSalir.Text = "Salir";
            // 
            // txtSubtotal
            // 
            this.txtSubtotal.Location = new System.Drawing.Point(367, 423);
            this.txtSubtotal.Name = "txtSubtotal";
            this.txtSubtotal.ReadOnly = true;
            this.txtSubtotal.Size = new System.Drawing.Size(100, 22);
            this.txtSubtotal.TabIndex = 23;
            // 
            // txtImpuesto
            // 
            this.txtImpuesto.Location = new System.Drawing.Point(367, 453);
            this.txtImpuesto.Name = "txtImpuesto";
            this.txtImpuesto.ReadOnly = true;
            this.txtImpuesto.Size = new System.Drawing.Size(100, 22);
            this.txtImpuesto.TabIndex = 24;
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(367, 483);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(100, 22);
            this.txtTotal.TabIndex = 25;
            // 
            // txtHamburguesa
            // 
            this.txtHamburguesa.Location = new System.Drawing.Point(122, 85);
            this.txtHamburguesa.Name = "txtHamburguesa";
            this.txtHamburguesa.Size = new System.Drawing.Size(100, 22);
            this.txtHamburguesa.TabIndex = 11;
            // 
            // txtCerveza
            // 
            this.txtCerveza.Location = new System.Drawing.Point(122, 115);
            this.txtCerveza.Name = "txtCerveza";
            this.txtCerveza.Size = new System.Drawing.Size(100, 22);
            this.txtCerveza.TabIndex = 12;
            // 
            // txtGaseosa
            // 
            this.txtGaseosa.Location = new System.Drawing.Point(122, 145);
            this.txtGaseosa.Name = "txtGaseosa";
            this.txtGaseosa.Size = new System.Drawing.Size(100, 22);
            this.txtGaseosa.TabIndex = 13;
            // 
            // txtEnsalada
            // 
            this.txtEnsalada.Location = new System.Drawing.Point(122, 175);
            this.txtEnsalada.Name = "txtEnsalada";
            this.txtEnsalada.Size = new System.Drawing.Size(100, 22);
            this.txtEnsalada.TabIndex = 14;
            // 
            // txtSalchichas
            // 
            this.txtSalchichas.Location = new System.Drawing.Point(122, 205);
            this.txtSalchichas.Name = "txtSalchichas";
            this.txtSalchichas.Size = new System.Drawing.Size(100, 22);
            this.txtSalchichas.TabIndex = 15;
            // 
            // txtRefresco
            // 
            this.txtRefresco.Location = new System.Drawing.Point(122, 235);
            this.txtRefresco.Name = "txtRefresco";
            this.txtRefresco.Size = new System.Drawing.Size(100, 22);
            this.txtRefresco.TabIndex = 16;
            // 
            // txtSopa
            // 
            this.txtSopa.Location = new System.Drawing.Point(122, 265);
            this.txtSopa.Name = "txtSopa";
            this.txtSopa.Size = new System.Drawing.Size(100, 22);
            this.txtSopa.TabIndex = 17;
            // 
            // txtPostre
            // 
            this.txtPostre.Location = new System.Drawing.Point(122, 295);
            this.txtPostre.Name = "txtPostre";
            this.txtPostre.Size = new System.Drawing.Size(100, 22);
            this.txtPostre.TabIndex = 18;
            // 
            // lblHamburguesa
            // 
            this.lblHamburguesa.Location = new System.Drawing.Point(12, 85);
            this.lblHamburguesa.Name = "lblHamburguesa";
            this.lblHamburguesa.Size = new System.Drawing.Size(100, 23);
            this.lblHamburguesa.TabIndex = 0;
            this.lblHamburguesa.Text = "Hamburguesa:";
            // 
            // lblCerveza
            // 
            this.lblCerveza.Location = new System.Drawing.Point(12, 115);
            this.lblCerveza.Name = "lblCerveza";
            this.lblCerveza.Size = new System.Drawing.Size(100, 23);
            this.lblCerveza.TabIndex = 1;
            this.lblCerveza.Text = "Cerveza:";
            // 
            // lblGaseosa
            // 
            this.lblGaseosa.Location = new System.Drawing.Point(12, 145);
            this.lblGaseosa.Name = "lblGaseosa";
            this.lblGaseosa.Size = new System.Drawing.Size(100, 23);
            this.lblGaseosa.TabIndex = 2;
            this.lblGaseosa.Text = "Gaseosa:";
            // 
            // lblEnsalada
            // 
            this.lblEnsalada.Location = new System.Drawing.Point(12, 175);
            this.lblEnsalada.Name = "lblEnsalada";
            this.lblEnsalada.Size = new System.Drawing.Size(100, 23);
            this.lblEnsalada.TabIndex = 3;
            this.lblEnsalada.Text = "Ensalada:";
            // 
            // lblSalchichas
            // 
            this.lblSalchichas.Location = new System.Drawing.Point(12, 205);
            this.lblSalchichas.Name = "lblSalchichas";
            this.lblSalchichas.Size = new System.Drawing.Size(100, 23);
            this.lblSalchichas.TabIndex = 4;
            this.lblSalchichas.Text = "Salchichas:";
            // 
            // lblRefresco
            // 
            this.lblRefresco.Location = new System.Drawing.Point(12, 235);
            this.lblRefresco.Name = "lblRefresco";
            this.lblRefresco.Size = new System.Drawing.Size(100, 23);
            this.lblRefresco.TabIndex = 5;
            this.lblRefresco.Text = "Refresco:";
            // 
            // lblSopa
            // 
            this.lblSopa.Location = new System.Drawing.Point(12, 265);
            this.lblSopa.Name = "lblSopa";
            this.lblSopa.Size = new System.Drawing.Size(100, 23);
            this.lblSopa.TabIndex = 6;
            this.lblSopa.Text = "Sopa:";
            // 
            // lblPostre
            // 
            this.lblPostre.Location = new System.Drawing.Point(12, 295);
            this.lblPostre.Name = "lblPostre";
            this.lblPostre.Size = new System.Drawing.Size(100, 23);
            this.lblPostre.TabIndex = 7;
            this.lblPostre.Text = "Postre:";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Location = new System.Drawing.Point(267, 423);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(100, 23);
            this.lblSubtotal.TabIndex = 8;
            this.lblSubtotal.Text = "Venta total $:";
            // 
            // lblImpuesto
            // 
            this.lblImpuesto.Location = new System.Drawing.Point(267, 453);
            this.lblImpuesto.Name = "lblImpuesto";
            this.lblImpuesto.Size = new System.Drawing.Size(100, 23);
            this.lblImpuesto.TabIndex = 9;
            this.lblImpuesto.Text = "Impuesto $:";
            // 
            // lblTotal
            // 
            this.lblTotal.Location = new System.Drawing.Point(267, 483);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(100, 23);
            this.lblTotal.TabIndex = 10;
            this.lblTotal.Text = "Total a pagar $:";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(68, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(132, 42);
            this.label3.TabIndex = 26;
            this.label3.Text = "Productos";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(703, 547);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblHamburguesa);
            this.Controls.Add(this.lblCerveza);
            this.Controls.Add(this.lblGaseosa);
            this.Controls.Add(this.lblEnsalada);
            this.Controls.Add(this.lblSalchichas);
            this.Controls.Add(this.lblRefresco);
            this.Controls.Add(this.lblSopa);
            this.Controls.Add(this.lblPostre);
            this.Controls.Add(this.lblSubtotal);
            this.Controls.Add(this.lblImpuesto);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.txtHamburguesa);
            this.Controls.Add(this.txtCerveza);
            this.Controls.Add(this.txtGaseosa);
            this.Controls.Add(this.txtEnsalada);
            this.Controls.Add(this.txtSalchichas);
            this.Controls.Add(this.txtRefresco);
            this.Controls.Add(this.txtSopa);
            this.Controls.Add(this.txtPostre);
            this.Controls.Add(this.dgvMenu);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.txtSubtotal);
            this.Controls.Add(this.txtImpuesto);
            this.Controls.Add(this.txtTotal);
            this.Name = "Form1";
            this.Text = "Restaurante";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.DataGridView dgvMenu;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.TextBox txtImpuesto;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.TextBox txtHamburguesa;
        private System.Windows.Forms.TextBox txtCerveza;
        private System.Windows.Forms.TextBox txtGaseosa;
        private System.Windows.Forms.TextBox txtEnsalada;
        private System.Windows.Forms.TextBox txtSalchichas;
        private System.Windows.Forms.TextBox txtRefresco;
        private System.Windows.Forms.TextBox txtSopa;
        private System.Windows.Forms.TextBox txtPostre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private Label lblHamburguesa;
        private Label lblCerveza;
        private Label lblGaseosa;
        private Label lblEnsalada;
        private Label lblSalchichas;
        private Label lblRefresco;
        private Label lblSopa;
        private Label lblPostre;
        private Label lblSubtotal;
        private Label lblImpuesto;
        private Label lblTotal;
        private Label label3;
    }
}

