
namespace WinFormsApp4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            lblHuesped = new System.Windows.Forms.Label();
            lblTelefono = new System.Windows.Forms.Label();
            lblHabitacion = new System.Windows.Forms.Label();
            lblTipo = new System.Windows.Forms.Label();
            lblNoches = new System.Windows.Forms.Label();

            txtHuesped = new System.Windows.Forms.TextBox();
            txtTelefono = new System.Windows.Forms.TextBox();
            txtHabitacion = new System.Windows.Forms.TextBox();
            txtNoches = new System.Windows.Forms.TextBox();

            cboTipo = new System.Windows.Forms.ComboBox();

            lblImporte = new System.Windows.Forms.Label();
            lblITBIS = new System.Windows.Forms.Label();
            lblTotal = new System.Windows.Forms.Label();
            lblIngresos = new System.Windows.Forms.Label();
            lblContador = new System.Windows.Forms.Label();

            btnRegistrar = new System.Windows.Forms.Button();
            btnNuevaReserva = new System.Windows.Forms.Button();
            btnSalir = new System.Windows.Forms.Button();

            errorProvider1 = new System.Windows.Forms.ErrorProvider(components);

            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            this.SuspendLayout();

            // HUESPED
            lblHuesped.AutoSize = true;
            lblHuesped.Location = new System.Drawing.Point(40, 55);
            lblHuesped.Name = "lblHuesped";
            lblHuesped.Text = "Huésped:";

            txtHuesped.Location = new System.Drawing.Point(135, 52);
            txtHuesped.Name = "txtHuesped";
            txtHuesped.Size = new System.Drawing.Size(270, 27);

            // TELEFONO
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new System.Drawing.Point(40, 125);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Text = "Teléfono:";

            txtTelefono.Location = new System.Drawing.Point(135, 122);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new System.Drawing.Size(160, 27);

            // HABITACION
            lblHabitacion.AutoSize = true;
            lblHabitacion.Location = new System.Drawing.Point(40, 195);
            lblHabitacion.Name = "lblHabitacion";
            lblHabitacion.Text = "Habitación:";

            txtHabitacion.Location = new System.Drawing.Point(135, 192);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new System.Drawing.Size(160, 27);

            // TIPO
            lblTipo.AutoSize = true;
            lblTipo.Location = new System.Drawing.Point(370, 125);
            lblTipo.Name = "lblTipo";
            lblTipo.Text = "Tipo:";

            cboTipo.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboTipo.FormattingEnabled = true;
            cboTipo.Location = new System.Drawing.Point(425, 122);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new System.Drawing.Size(180, 28);

            // NOCHES
            lblNoches.AutoSize = true;
            lblNoches.Location = new System.Drawing.Point(600, 55);
            lblNoches.Name = "lblNoches";
            lblNoches.Text = "Noches:";

            txtNoches.Location = new System.Drawing.Point(675, 52);
            txtNoches.Name = "txtNoches";
            txtNoches.Size = new System.Drawing.Size(140, 27);

            // RESULTADOS
            lblImporte.AutoSize = true;
            lblImporte.Location = new System.Drawing.Point(40, 280);
            lblImporte.Name = "lblImporte";
            lblImporte.Text = "Importe: RD$ 0.00";

            lblITBIS.AutoSize = true;
            lblITBIS.Location = new System.Drawing.Point(40, 320);
            lblITBIS.Name = "lblITBIS";
            lblITBIS.Text = "ITBIS: RD$ 0.00";

            lblTotal.AutoSize = true;
            lblTotal.Location = new System.Drawing.Point(40, 360);
            lblTotal.Name = "lblTotal";
            lblTotal.Text = "Total: RD$ 0.00";

            lblIngresos.AutoSize = true;
            lblIngresos.Location = new System.Drawing.Point(40, 420);
            lblIngresos.Name = "lblIngresos";
            lblIngresos.Text = "Ingresos: RD$ 0.00";

            lblContador.AutoSize = true;
            lblContador.Location = new System.Drawing.Point(40, 460);
            lblContador.Name = "lblContador";
            lblContador.Text = "Reservas: 0";

            // BOTON REGISTRAR
            btnRegistrar.Location = new System.Drawing.Point(100, 540);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new System.Drawing.Size(120, 40);
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;

            // BOTON NUEVA RESERVA
            btnNuevaReserva.Location = new System.Drawing.Point(350, 540);
            btnNuevaReserva.Name = "btnNuevaReserva";
            btnNuevaReserva.Size = new System.Drawing.Size(140, 40);
            btnNuevaReserva.Text = "Nueva reserva";
            btnNuevaReserva.UseVisualStyleBackColor = true;

            // BOTON SALIR
            btnSalir.Location = new System.Drawing.Point(650, 540);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new System.Drawing.Size(120, 40);
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;

            // ERROR PROVIDER
            errorProvider1.ContainerControl = this;

            // FORMULARIO
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize = new System.Drawing.Size(880, 650);

            this.Controls.Add(lblHuesped);
            this.Controls.Add(txtHuesped);
            this.Controls.Add(lblTelefono);
            this.Controls.Add(txtTelefono);
            this.Controls.Add(lblHabitacion);
            this.Controls.Add(txtHabitacion);
            this.Controls.Add(lblTipo);
            this.Controls.Add(cboTipo);
            this.Controls.Add(lblNoches);
            this.Controls.Add(txtNoches);

            this.Controls.Add(lblImporte);
            this.Controls.Add(lblITBIS);
            this.Controls.Add(lblTotal);
            this.Controls.Add(lblIngresos);
            this.Controls.Add(lblContador);

            this.Controls.Add(btnRegistrar);
            this.Controls.Add(btnNuevaReserva);
            this.Controls.Add(btnSalir);

            this.Name = "Form1";
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HOTEL BRISAS DEL ESTE";
            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblHuesped;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblHabitacion;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblNoches;

        private System.Windows.Forms.TextBox txtHuesped;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtHabitacion;
        private System.Windows.Forms.TextBox txtNoches;

        private System.Windows.Forms.ComboBox cboTipo;

        private System.Windows.Forms.Label lblImporte;
        private System.Windows.Forms.Label lblITBIS;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblIngresos;
        private System.Windows.Forms.Label lblContador;

        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnNuevaReserva;
        private System.Windows.Forms.Button btnSalir;

        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
