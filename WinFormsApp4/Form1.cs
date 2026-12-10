
using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        private int contadorReservas = 0;
        private decimal ingresosAcumulados = 0m;

        public Form1()
        {
            InitializeComponent();

            // Configurar ComboBox
            cboTipo.Items.Add("Sencilla");
            cboTipo.Items.Add("Doble");
            cboTipo.Items.Add("Suite");
            cboTipo.SelectedIndex = -1;

            // Conectar eventos de los botones
            btnRegistrar.Click += btnRegistrar_Click;
            btnNuevaReserva.Click += btnNuevaReserva_Click;
            btnSalir.Click += btnSalir_Click;
        }

        // FORMATO DE DINERO
        private string Dinero(decimal cantidad)
        {
            return cantidad.ToString("N2");
        }

        // VALIDAR CAMPOS
        private bool ValidarCampos()
        {
            errorProvider1.Clear();
            bool valido = true;

            // HUESPED
            if (string.IsNullOrWhiteSpace(txtHuesped.Text) ||
                !Regex.IsMatch(txtHuesped.Text.Trim(),
                @"^[\p{L}\s'-]+$"))
            {
                errorProvider1.SetError(
                    txtHuesped, "Ingrese un nombre válido.");
                valido = false;
            }

            // TELEFONO
            string telefono = txtTelefono.Text.Trim();
            string telefonoLimpio = telefono.Replace("-", "");

            if (!Regex.IsMatch(telefono, @"^[0-9-]+$") ||
                telefonoLimpio.Length != 10)
            {
                errorProvider1.SetError(
                    txtTelefono, "El teléfono debe tener 10 dígitos.");
                valido = false;
            }

            // HABITACION
            int habitacion;

            if (!int.TryParse(txtHabitacion.Text.Trim(), out habitacion) ||
                habitacion < 101 || habitacion > 120)
            {
                errorProvider1.SetError(
                    txtHabitacion,
                    "La habitación debe estar entre 101 y 120.");
                valido = false;
            }

            // TIPO
            if (cboTipo.SelectedIndex == -1)
            {
                errorProvider1.SetError(
                    cboTipo, "Seleccione un tipo de habitación.");
                valido = false;
            }

            // NOCHES
            int noches;

            if (!int.TryParse(txtNoches.Text.Trim(), out noches) ||
                noches < 1 || noches > 30)
            {
                errorProvider1.SetError(
                    txtNoches, "Ingrese entre 1 y 30 noches.");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show(
                    "Hay campos inválidos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return valido;
        }

        // BOTON REGISTRAR
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            int habitacion = int.Parse(txtHabitacion.Text.Trim());
            int noches = int.Parse(txtNoches.Text.Trim());

            // ADVERTENCIA PARA MAS DE 15 NOCHES
            if (noches > 15)
            {
                DialogResult autorizacion = MessageBox.Show(
                    "Esta estadía requiere confirmación de gerencia. ¿Desea continuar?",
                    "Advertencia",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (autorizacion != DialogResult.Yes)
                    return;
            }

            // CONFIRMAR RESERVA
            DialogResult confirmar = MessageBox.Show(
                "¿Confirma el registro de esta reserva?",
                "Confirmar reserva",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes)
                return;

            // TARIFAS
            decimal tarifa = 0m;

            switch (cboTipo.SelectedItem.ToString())
            {
                case "Sencilla":
                    tarifa = 2000m;
                    break;

                case "Doble":
                    tarifa = 3200m;
                    break;

                case "Suite":
                    tarifa = 5500m;
                    break;
            }

            // CALCULOS
            decimal importeBruto = tarifa * noches;

            decimal descuento = noches >= 5
                ? importeBruto * 0.10m
                : 0m;

            decimal importe = importeBruto - descuento;
            decimal itbis = importe * 0.18m;
            decimal total = importe + itbis;

            // MOSTRAR RESULTADOS
            lblImporte.Text = "Importe: RD$ " + Dinero(importe);
            lblITBIS.Text = "ITBIS: RD$ " + Dinero(itbis);
            lblTotal.Text = "Total: RD$ " + Dinero(total);

            // ACUMULAR RESERVAS E INGRESOS
            contadorReservas++;
            ingresosAcumulados += total;

            lblContador.Text = "Reservas: " + contadorReservas;
            lblIngresos.Text = "Ingresos: RD$ " +
                Dinero(ingresosAcumulados);

            // DESACTIVAR REGISTRAR
            btnRegistrar.Enabled = false;

            // MENSAJE DE REGISTRO
            MessageBox.Show(
                "Reserva registrada correctamente.\n\n" +
                "Habitación: " + habitacion + "\n" +
                "Huésped: " + txtHuesped.Text.Trim() + "\n" +
                "Total: RD$ " + Dinero(total),
                "Reserva registrada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // BOTON NUEVA RESERVA
        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            txtNoches.Clear();

            cboTipo.SelectedIndex = -1;

            errorProvider1.Clear();

            lblImporte.Text = "Importe: RD$ 0.00";
            lblITBIS.Text = "ITBIS: RD$ 0.00";
            lblTotal.Text = "Total: RD$ 0.00";

            // CONSERVAR ACUMULADOS
            lblContador.Text = "Reservas: " + contadorReservas;
            lblIngresos.Text = "Ingresos: RD$ " +
                Dinero(ingresosAcumulados);

            btnRegistrar.Enabled = true;
            txtHuesped.Focus();
        }

        // BOTON SALIR
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
