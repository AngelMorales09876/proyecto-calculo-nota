using System;
using System.Windows.Forms;

namespace NotasEstudiante
{
    public partial class Form1 : Form
    {
        private double _notaMinima = 70d;
        private double _porcentajeCompletivo = (50d / 100d);
        private double _porcentajePromedioExtraordinario = (30d / 100d);
        private double _porcentajeExtraordinario = (70d / 100d);

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Toma los valores de las notas ingresadas
            if (!double.TryParse(txtNota1.Text, out double nota1) ||
                !double.TryParse(txtNota2.Text, out double nota2) ||
                !double.TryParse(txtNota3.Text, out double nota3) ||
                !double.TryParse(txtNota4.Text, out double nota4))
            {
                MessageBox.Show("Ingrese todas las notas correctamente");
                return;
            }

            // Validamos las notas ingresadas
            if (nota1 <= 0d ||
                nota2 <= 0d ||
                nota3 <= 0d ||
                nota4 <= 0d)
            {
                MessageBox.Show("Las notas ingresadas no son validas");
                return;
            }

            CalcularNotas(nota1, nota2, nota3, nota4);
        }

        private void CalcularNotas(double nota1, double nota2, double nota3, double nota4)
        {
            // Calculamos el promedio
            var promedio = (nota1 + nota2 + nota3 + nota4) / 4d;

            // Colocamos el valor del promedio
            txtPromedio.Text = promedio.ToString("0.00");

            // Si el promedio es igual o mayor que la nota minima ponemos al estudiante como aprobado
            if (promedio >= _notaMinima)
            {
                txtEstadoFinal.Text = "APROBADO";
                txtEstadoFinal.ForeColor = Color.OrangeRed;
            }
            // Si no procedemos a calcular el completivo y el extraordinario
            else
            {
                // Habilitamos el campo del completivo
                txtCompletivo.Enabled = true;

                // Verificamos si completivo tiene algun valor
                if (string.IsNullOrWhiteSpace(txtCompletivo.Text))
                {
                    MessageBox.Show("Favor introduzca la nota del completivo del estudiante");
                    return;
                }

                // Validamos el valor ingresado del completivo
                if (!double.TryParse(txtCompletivo.Text, out double notaCompletivo) || notaCompletivo <= 0)
                {
                    MessageBox.Show("La nota del completivo no es valida");
                    return;
                }

                // Calculamos el completivo
                double resultadoCompletivo = (promedio * _porcentajeCompletivo) + (notaCompletivo * _porcentajeCompletivo);

                // Colocamos el valor calculado
                txtResultadoCompletivo.Text = resultadoCompletivo.ToString("0.00");

                // Verificamos el estado del estudiante
                if (resultadoCompletivo >= _notaMinima)
                {
                    txtEstadoFinal.Text = "APROBADO (COMPLETIVO)";
                    txtEstadoFinal.ForeColor = Color.Orange;
                }
                else
                {
                    // Habilitamos el campo del extraordinario
                    txtExtraordinario.Enabled = true;

                    // Verificamos si completivo tiene algun valor
                    if (string.IsNullOrWhiteSpace(txtExtraordinario.Text))
                    {
                        MessageBox.Show("Favor introduzca la nota del extraordinario del estudiante");
                        return;
                    }

                    // Validamos el valor ingresado del extraordinario
                    if (!double.TryParse(txtExtraordinario.Text, out double notaExtraordinario) || notaExtraordinario <= 0)
                    {
                        MessageBox.Show("La nota del extraordinario no es valida");
                        return;
                    }

                    // Calculamos el extraordinario
                    double resultadoExtraordinario = (promedio * _porcentajePromedioExtraordinario) + (notaExtraordinario * _porcentajeExtraordinario);

                    // Colocamos el valor calculado
                    txtResultadoExtraordinario.Text = resultadoExtraordinario.ToString("0.00");

                    // Verificamos el estado del estudiante
                    if (resultadoExtraordinario >= _notaMinima)
                    {
                        txtEstadoFinal.Text = "APROBADO (EXTRAORDINARIO)";
                        txtEstadoFinal.ForeColor = Color.OrangeRed;
                    }
                    else
                    {
                        txtEstadoFinal.Text = "REPROBADO";
                        txtEstadoFinal.ForeColor = Color.Red;
                    }
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarPantalla();
        }

        private void LimpiarPantalla()
        {
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();
            txtNota4.Clear();
            txtPromedio.Clear();
            txtResultadoCompletivo.Clear();
            txtResultadoExtraordinario.Clear();
            txtExtraordinario.Clear();
            txtCompletivo.Clear();
        }
    }
}
