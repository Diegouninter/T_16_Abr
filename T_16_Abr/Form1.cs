using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace T_16_Abr
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnValidacion_Click(object sender, EventArgs e)
        {
            string nombre = txbNombre.Text;
            string apellidoP = txbApellidoP.Text;
            string apellidoM = txbApellidoM.Text;

            string mensajeError = "";

            // Validar textos
            if (nombre == "")
                mensajeError += "Falta Nombre\n";

            if (apellidoP == "")
                mensajeError += "Falta Apellido Paterno\n";

            if (apellidoM == "")
                mensajeError += "Falta Apellido Materno\n";

            // Intereses
            string intereses = "";
            if (cbOpc1.Checked) intereses += cbOpc1.Text + ", ";
            if (cbOpc2.Checked) intereses += cbOpc2.Text + ", ";
            if (cbOpc3.Checked) intereses += cbOpc3.Text + ", ";
            if (cbOpc4.Checked) intereses += cbOpc4.Text + ", ";
            if (cbOpc5.Checked) intereses += cbOpc5.Text + ", ";
            if (cbOpc6.Checked) intereses += cbOpc6.Text + ", ";

            if (intereses == "")
                mensajeError += "Falta seleccionar un interés\n";

            // Deporte
            string deporte = "";
            if (rbOpc1Grup1.Checked) deporte = rbOpc1Grup1.Text;
            if (rbOpc2Grup1.Checked) deporte = rbOpc2Grup1.Text;
            if (rbOpc3Grup1.Checked) deporte = rbOpc3Grup1.Text;
            if (rbOpc4Grup1.Checked) deporte = rbOpc4Grup1.Text;

            if (deporte == "")
                mensajeError += "Falta seleccionar un deporte\n";

            // Nivel
            string nivel = "";
            if (rbOpc1Grup2.Checked) nivel = rbOpc1Grup2.Text;
            if (rbOpc2Grup2.Checked) nivel = rbOpc2Grup2.Text;
            if (rbOpc3Grup2.Checked) nivel = rbOpc3Grup2.Text;

            if (nivel == "")
                mensajeError += "Falta seleccionar un nivel\n";

            // Si hay errores
            if (mensajeError != "")
            {
                MessageBox.Show(mensajeError, "Error");
            }
            else
            {
                // Mostrar resumen
                MessageBox.Show(
                    "Nombre: " + nombre + " " + apellidoP + " " + apellidoM +
                    "\nIntereses: " + intereses +
                    "\nDeporte: " + deporte +
                    "\nNivel: " + nivel,
                    "Resumen"
                );
            }
        }
    }
}
