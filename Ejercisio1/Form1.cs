using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercisio1
{
    public partial class Form1 : Form
    {
        // Arreglo donde se guardarán los números generados
        int[] numeros = new int[20];

        public Form1()
        {
            InitializeComponent();
        }

        private void BtnGenerar_Click(object sender, EventArgs e)
        {
            LboxNumeros.Items.Clear(); 
            Random r = new Random();

           
            for (int i = 0; i < numeros.Length; i++)
            {
                numeros[i] = r.Next(1, 101); 
                LboxNumeros.Items.Add($"[{i}] = {numeros[i]}");
            }

            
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

            // Mostrar resultado
            if (posicion != -1)
            {
                MessageBox.Show($"Número encontrado en la posición {posicion}");
            }
            else
            {
                MessageBox.Show("El número NO existe en el arreglo.");
            }
        }

        private void LboxNumeros_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void TboxNumeroBase_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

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
                MessageBox.Show($"Número encontrado en la posición {posicion}");
            }
            else
            {
                MessageBox.Show("El número NO existe en el arreglo.");
            }
        }
    }
}
