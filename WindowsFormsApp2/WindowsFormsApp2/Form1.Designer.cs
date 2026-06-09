namespace WindowsFormsApp2
{
    partial class lblmodelo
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
            this.txtplaca = new System.Windows.Forms.TextBox();
            this.txtmodelo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbtipo = new System.Windows.Forms.ComboBox();
            this.cmbmarca = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtavalúo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtnombre = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtcedula = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.dtpfecha = new System.Windows.Forms.DateTimePicker();
            this.dtpfechapago = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnsalir = new System.Windows.Forms.Button();
            this.btnguardarcalcular = new System.Windows.Forms.Button();
            this.cmbperiodopagar = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.lblseño = new System.Windows.Forms.TextBox();
            this.lblseñor = new System.Windows.Forms.Label();
            this.lblcedula = new System.Windows.Forms.TextBox();
            this.lblcedu = new System.Windows.Forms.Label();
            this.lbltipode = new System.Windows.Forms.TextBox();
            this.lbltip = new System.Windows.Forms.Label();
            this.lblplaca = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.lblmarca = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.lblmode = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.lblvaluo = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.lblimpuesto = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.lblfecha = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.btnregresar = new System.Windows.Forms.Button();
            this.label20 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(56, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Placa vehiculo";
            // 
            // txtplaca
            // 
            this.txtplaca.Location = new System.Drawing.Point(154, 61);
            this.txtplaca.Name = "txtplaca";
            this.txtplaca.Size = new System.Drawing.Size(100, 20);
            this.txtplaca.TabIndex = 1;
            this.txtplaca.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtmodelo
            // 
            this.txtmodelo.Location = new System.Drawing.Point(154, 101);
            this.txtmodelo.Name = "txtmodelo";
            this.txtmodelo.Size = new System.Drawing.Size(100, 20);
            this.txtmodelo.TabIndex = 3;
            this.txtmodelo.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(56, 108);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Modelo";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(56, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Tipo de vehiculo";
            // 
            // cmbtipo
            // 
            this.cmbtipo.AutoCompleteCustomSource.AddRange(new string[] {
            "camioneta. ",
            "campero.",
            "camión",
            "automóvil",
            "microbús"});
            this.cmbtipo.FormattingEnabled = true;
            this.cmbtipo.Items.AddRange(new object[] {
            "microbús",
            "campero",
            "camión",
            "automóvil",
            "camioneta"});
            this.cmbtipo.Location = new System.Drawing.Point(154, 132);
            this.cmbtipo.Name = "cmbtipo";
            this.cmbtipo.Size = new System.Drawing.Size(121, 21);
            this.cmbtipo.TabIndex = 5;
            // 
            // cmbmarca
            // 
            this.cmbmarca.FormattingEnabled = true;
            this.cmbmarca.Items.AddRange(new object[] {
            "Toyota",
            "Mazda",
            "Honda",
            "Nissan",
            "Renault"});
            this.cmbmarca.Location = new System.Drawing.Point(154, 169);
            this.cmbmarca.Name = "cmbmarca";
            this.cmbmarca.Size = new System.Drawing.Size(121, 21);
            this.cmbmarca.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(56, 177);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Marca";
            // 
            // txtavalúo
            // 
            this.txtavalúo.Location = new System.Drawing.Point(154, 205);
            this.txtavalúo.Name = "txtavalúo";
            this.txtavalúo.Size = new System.Drawing.Size(100, 20);
            this.txtavalúo.TabIndex = 9;
            this.txtavalúo.TextChanged += new System.EventHandler(this.txtavalúo_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(56, 212);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(88, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Avalúo comercial";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(463, 177);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Fecha";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(55, 39);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(78, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Datos vehiculo";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(515, 39);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(88, 13);
            this.label8.TabIndex = 13;
            this.label8.Text = "Datos Propietario";
            // 
            // txtnombre
            // 
            this.txtnombre.Location = new System.Drawing.Point(613, 61);
            this.txtnombre.Name = "txtnombre";
            this.txtnombre.Size = new System.Drawing.Size(155, 20);
            this.txtnombre.TabIndex = 15;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(513, 68);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(90, 13);
            this.label9.TabIndex = 14;
            this.label9.Text = "Nombre completo";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // txtcedula
            // 
            this.txtcedula.Location = new System.Drawing.Point(613, 101);
            this.txtcedula.Name = "txtcedula";
            this.txtcedula.Size = new System.Drawing.Size(155, 20);
            this.txtcedula.TabIndex = 17;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(513, 108);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(92, 13);
            this.label10.TabIndex = 16;
            this.label10.Text = "Cedula propietario";
            // 
            // dtpfecha
            // 
            this.dtpfecha.Location = new System.Drawing.Point(568, 171);
            this.dtpfecha.Name = "dtpfecha";
            this.dtpfecha.Size = new System.Drawing.Size(200, 20);
            this.dtpfecha.TabIndex = 18;
            // 
            // dtpfechapago
            // 
            this.dtpfechapago.Location = new System.Drawing.Point(568, 196);
            this.dtpfechapago.Name = "dtpfechapago";
            this.dtpfechapago.Size = new System.Drawing.Size(200, 20);
            this.dtpfechapago.TabIndex = 20;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(463, 202);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(99, 13);
            this.label11.TabIndex = 19;
            this.label11.Text = "Fecha para el pago";
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(154, 280);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(75, 23);
            this.btnNuevo.TabIndex = 21;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            // 
            // btnsalir
            // 
            this.btnsalir.Location = new System.Drawing.Point(554, 280);
            this.btnsalir.Name = "btnsalir";
            this.btnsalir.Size = new System.Drawing.Size(75, 23);
            this.btnsalir.TabIndex = 22;
            this.btnsalir.Text = "Salir";
            this.btnsalir.UseVisualStyleBackColor = true;
            // 
            // btnguardarcalcular
            // 
            this.btnguardarcalcular.Location = new System.Drawing.Point(363, 280);
            this.btnguardarcalcular.Name = "btnguardarcalcular";
            this.btnguardarcalcular.Size = new System.Drawing.Size(75, 37);
            this.btnguardarcalcular.TabIndex = 23;
            this.btnguardarcalcular.Text = "Guardar y calcular";
            this.btnguardarcalcular.UseVisualStyleBackColor = true;
            this.btnguardarcalcular.Click += new System.EventHandler(this.btnguardarcalcular_Click);
            // 
            // cmbperiodopagar
            // 
            this.cmbperiodopagar.AutoCompleteCustomSource.AddRange(new string[] {
            "3",
            "6",
            "12"});
            this.cmbperiodopagar.FormattingEnabled = true;
            this.cmbperiodopagar.Items.AddRange(new object[] {
            "3",
            "6",
            "12"});
            this.cmbperiodopagar.Location = new System.Drawing.Point(613, 144);
            this.cmbperiodopagar.Name = "cmbperiodopagar";
            this.cmbperiodopagar.Size = new System.Drawing.Size(121, 21);
            this.cmbperiodopagar.TabIndex = 26;
            this.cmbperiodopagar.SelectedIndexChanged += new System.EventHandler(this.cmbperiodopagar_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(463, 152);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(124, 13);
            this.label12.TabIndex = 25;
            this.label12.Text = "Perido a pagar en meses";
            this.label12.Click += new System.EventHandler(this.label12_Click);
            // 
            // lblseño
            // 
            this.lblseño.Location = new System.Drawing.Point(153, 383);
            this.lblseño.Name = "lblseño";
            this.lblseño.Size = new System.Drawing.Size(100, 20);
            this.lblseño.TabIndex = 28;
            this.lblseño.TextChanged += new System.EventHandler(this.textBox1_TextChanged_1);
            // 
            // lblseñor
            // 
            this.lblseñor.AutoSize = true;
            this.lblseñor.Location = new System.Drawing.Point(55, 386);
            this.lblseñor.Name = "lblseñor";
            this.lblseñor.Size = new System.Drawing.Size(47, 13);
            this.lblseñor.TabIndex = 27;
            this.lblseñor.Text = "Señor(a)";
            this.lblseñor.Click += new System.EventHandler(this.label13_Click);
            // 
            // lblcedula
            // 
            this.lblcedula.Location = new System.Drawing.Point(529, 383);
            this.lblcedula.Name = "lblcedula";
            this.lblcedula.Size = new System.Drawing.Size(100, 20);
            this.lblcedula.TabIndex = 30;
            // 
            // lblcedu
            // 
            this.lblcedu.AutoSize = true;
            this.lblcedu.Location = new System.Drawing.Point(369, 386);
            this.lblcedu.Name = "lblcedu";
            this.lblcedu.Size = new System.Drawing.Size(118, 13);
            this.lblcedu.TabIndex = 29;
            this.lblcedu.Text = "Identificado con cedula";
            // 
            // lbltipode
            // 
            this.lbltipode.Location = new System.Drawing.Point(165, 467);
            this.lbltipode.Name = "lbltipode";
            this.lbltipode.Size = new System.Drawing.Size(100, 20);
            this.lbltipode.TabIndex = 32;
            // 
            // lbltip
            // 
            this.lbltip.AutoSize = true;
            this.lbltip.Location = new System.Drawing.Point(55, 474);
            this.lbltip.Name = "lbltip";
            this.lbltip.Size = new System.Drawing.Size(86, 13);
            this.lbltip.TabIndex = 31;
            this.lbltip.Text = "Tipo de vehiculo";
            // 
            // lblplaca
            // 
            this.lblplaca.Location = new System.Drawing.Point(438, 467);
            this.lblplaca.Name = "lblplaca";
            this.lblplaca.Size = new System.Drawing.Size(100, 20);
            this.lblplaca.TabIndex = 34;
            this.lblplaca.TextChanged += new System.EventHandler(this.textBox1_TextChanged_2);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(328, 474);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(34, 13);
            this.label13.TabIndex = 33;
            this.label13.Text = "Placa";
            this.label13.Click += new System.EventHandler(this.label13_Click_1);
            // 
            // lblmarca
            // 
            this.lblmarca.Location = new System.Drawing.Point(688, 467);
            this.lblmarca.Name = "lblmarca";
            this.lblmarca.Size = new System.Drawing.Size(100, 20);
            this.lblmarca.TabIndex = 36;
            this.lblmarca.TextChanged += new System.EventHandler(this.textBox1_TextChanged_3);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(578, 474);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(37, 13);
            this.label14.TabIndex = 35;
            this.label14.Text = "Marca";
            this.label14.Click += new System.EventHandler(this.label14_Click);
            // 
            // lblmode
            // 
            this.lblmode.Location = new System.Drawing.Point(222, 550);
            this.lblmode.Name = "lblmode";
            this.lblmode.Size = new System.Drawing.Size(100, 20);
            this.lblmode.TabIndex = 38;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(152, 553);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(42, 13);
            this.label15.TabIndex = 37;
            this.label15.Text = "Modelo";
            // 
            // lblvaluo
            // 
            this.lblvaluo.Location = new System.Drawing.Point(515, 550);
            this.lblvaluo.Name = "lblvaluo";
            this.lblvaluo.Size = new System.Drawing.Size(100, 20);
            this.lblvaluo.TabIndex = 40;
            this.lblvaluo.TextChanged += new System.EventHandler(this.textBox2_TextChanged_1);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(396, 553);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(109, 13);
            this.label16.TabIndex = 39;
            this.label16.Text = "Valuo de comercio es";
            this.label16.Click += new System.EventHandler(this.label16_Click);
            // 
            // lblimpuesto
            // 
            this.lblimpuesto.Location = new System.Drawing.Point(190, 624);
            this.lblimpuesto.Name = "lblimpuesto";
            this.lblimpuesto.Size = new System.Drawing.Size(100, 20);
            this.lblimpuesto.TabIndex = 42;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(71, 627);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(93, 13);
            this.label17.TabIndex = 41;
            this.label17.Text = "Valor del impuesto";
            this.label17.Visible = false;
            // 
            // lblfecha
            // 
            this.lblfecha.Location = new System.Drawing.Point(515, 628);
            this.lblfecha.Name = "lblfecha";
            this.lblfecha.Size = new System.Drawing.Size(100, 20);
            this.lblfecha.TabIndex = 44;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(396, 631);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(46, 13);
            this.label18.TabIndex = 43;
            this.label18.Text = "Fecha a";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(369, 350);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(45, 13);
            this.label19.TabIndex = 45;
            this.label19.Text = "Reporte";
            // 
            // btnregresar
            // 
            this.btnregresar.Location = new System.Drawing.Point(688, 631);
            this.btnregresar.Name = "btnregresar";
            this.btnregresar.Size = new System.Drawing.Size(75, 23);
            this.btnregresar.TabIndex = 46;
            this.btnregresar.Text = "Regresar";
            this.btnregresar.UseVisualStyleBackColor = true;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(15, 690);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(112, 13);
            this.label20.TabIndex = 47;
            this.label20.Text = "Nicolas Otalora Torres";
            // 
            // lblmodelo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 712);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.btnregresar);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.lblfecha);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.lblimpuesto);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.lblvaluo);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.lblmode);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.lblmarca);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.lblplaca);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.lbltipode);
            this.Controls.Add(this.lbltip);
            this.Controls.Add(this.lblcedula);
            this.Controls.Add(this.lblcedu);
            this.Controls.Add(this.lblseño);
            this.Controls.Add(this.lblseñor);
            this.Controls.Add(this.cmbperiodopagar);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.btnguardarcalcular);
            this.Controls.Add(this.btnsalir);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.dtpfechapago);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.dtpfecha);
            this.Controls.Add(this.txtcedula);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtnombre);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtavalúo);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbmarca);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmbtipo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtmodelo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtplaca);
            this.Controls.Add(this.label1);
            this.Name = "lblmodelo";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.txtPlaca_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtplaca;
        private System.Windows.Forms.TextBox txtmodelo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbtipo;
        private System.Windows.Forms.ComboBox cmbmarca;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtavalúo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtnombre;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtcedula;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker dtpfecha;
        private System.Windows.Forms.DateTimePicker dtpfechapago;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnsalir;
        private System.Windows.Forms.Button btnguardarcalcular;
        private System.Windows.Forms.ComboBox cmbperiodopagar;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox lblseño;
        private System.Windows.Forms.Label lblseñor;
        private System.Windows.Forms.TextBox lblcedula;
        private System.Windows.Forms.Label lblcedu;
        private System.Windows.Forms.TextBox lbltipode;
        private System.Windows.Forms.Label lbltip;
        private System.Windows.Forms.TextBox lblplaca;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox lblmarca;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox lblmode;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox lblvaluo;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox lblimpuesto;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox lblfecha;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Button btnregresar;
        private System.Windows.Forms.Label label20;
    }
}

