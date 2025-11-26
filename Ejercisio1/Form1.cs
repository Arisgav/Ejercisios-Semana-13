using System;
using System.Linq;
using System.Windows.Forms;

namespace Ejercisio1
{
    public partial class Form1 : Form
    {
        // Arreglo donde se guardarán los números generados (30 elementos)
        int[] numeros = new int[30];

        public Form1()
        {
            InitializeComponent();
        }

        // Botón: Generar y ordenar la lista
        private void BtnGenerar_Click(object sender, EventArgs e)
        {
            LboxNumeros.Items.Clear();
            TboxNumeroBase.Clear();

            Random r = new Random();

            
            for (int i = 0; i < numeros.Length; i++)
            {
                numeros[i] = r.Next(1, 101);
            }

            // Ordenar la lista
            Array.Sort(numeros);

            
            for (int i = 0; i < numeros.Length; i++)
            {
                LboxNumeros.Items.Add($"[{i}] = {numeros[i]}");
            }

            MessageBox.Show("Lista generada y ordenada.");
        }

        // (Opcional) Evento cuando seleccionan un elemento (no obligatorio)
        private void LboxNumeros_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Puedes usar esto para mostrar detalles si quieres
        }

        // Búsqueda lineal (mantengo por compatibilidad)
        private void BtnBusquedaLineal_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(TboxNumeroBase.Text, out int numeroBuscado))
            {
                MessageBox.Show("Ingrese un número válido.");
                return;
            }

            int posicion = -1;

            for (int i = 0; i < numeros.Length; i++)
            {
                if (numeros[i] == numeroBuscado)
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion != -1)
            {
                MessageBox.Show($"(Lineal) Número encontrado en la posición {posicion}");
            }
            else
            {
                MessageBox.Show("(Lineal) El número NO existe en el arreglo.");
            }
        }

        
        private void BtnBusquedaBinaria_Click(object sender, EventArgs e)
        {
            TboxNumeroBase.Clear();

            if (!int.TryParse(TboxNumeroBase.Text, out int objetivo))
            {
                MessageBox.Show("Ingrese un número válido.");
                return;
            }

            int bajo = 0;
            int alto = numeros.Length - 1;
            int paso = 1;
            bool encontrado = false;

            // Si la lista no ha sido generada aún (valores por defecto 0),
            // advertimos al usuario (opcional)
            if (numeros.All(n => n == 0))
            {
                MessageBox.Show("Primero genere la lista (BtnGenerar).");
                return;
            }

            // Ciclo de búsqueda binaria manual
            while (bajo <= alto)
            {
                int medio = (bajo + alto) / 2;

                // Resaltar el elemento medio en la lista (si existe)
                if (medio >= 0 && medio < LboxNumeros.Items.Count)
                {
                    LboxNumeros.SelectedIndex = medio;
                }

                // Mostrar paso a paso en TboxProceso
                string subLista = string.Join(", ", numeros.Skip(bajo).Take(alto - bajo + 1));
                TboxNumeroBase.AppendText($"Paso {paso}:\r\n");
                TboxNumeroBase.AppendText($"  Indices -> bajo={bajo} ({numeros[bajo]}), alto={alto} ({numeros[alto]}), medio={medio} ({numeros[medio]})\r\n");
                TboxNumeroBase.AppendText($"  Sublista actual [{bajo}..{alto}]: {subLista}\r\n");
                TboxNumeroBase.AppendText("\r\n");

                // Comparación
                if (numeros[medio] == objetivo)
                {
                    encontrado = true;
                    MessageBox.Show($"(Binaria) Número {objetivo} encontrado en la posición {medio} (paso {paso}).");
                    TboxNumeroBase.AppendText($"=> Encontrado en paso {paso}, índice {medio}.\r\n");
                    LboxNumeros.SelectedIndex = medio;
                    break;
                }
                else if (numeros[medio] < objetivo)
                {
                    // objetivo está a la derecha
                    bajo = medio + 1;
                }
                else
                {
                    // objetivo está a la izquierda
                    alto = medio - 1;
                }

                paso++;
            }

            if (!encontrado)
            {
                MessageBox.Show($"(Binaria) El número {objetivo} NO existe en el arreglo.");
                TboxNumeroBase.AppendText($"=> No encontrado después de {paso - 1} pasos.\r\n");
            }
        }

        // Los demás eventos vacíos que tenías (mantener si están enlazados en el diseñador)
        private void TboxNumeroBase_TextChanged(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void Form1_Load(object sender, EventArgs e) { }
    }
}
