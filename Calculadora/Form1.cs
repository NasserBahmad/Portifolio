using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Calculadora c = new Calculadora();
        private decimal valor1, valor2;
        private string operacao;

        private void btn0_Click(object sender, EventArgs e)
        {
            // Número 0 
            textBox1.Text += "0";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            //Número 1
            textBox1.Text += "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            // Número 2
            textBox1.Text += "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            // Número 3
            textBox1.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            // Número 4
            textBox1.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            // Número 5
            textBox1.Text += "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            // Número 6
            textBox1.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            // Número 7
            textBox1.Text += "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            // Número 8
            textBox1.Text += "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            // Número 9
            textBox1.Text += "9";
        }

        private void btnM_Click(object sender, EventArgs e)
        {
            // Multiplicação
            valor1 = decimal.Parse(textBox1.Text);
            operacao = "*";
            textBox1.Clear();
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            // Divisão
            valor1 = decimal.Parse(textBox1.Text);
            operacao = "/";
            textBox1.Clear();
        }

        private void btnS_Click(object sender, EventArgs e)
        {
            // Subtração
            valor1 = decimal.Parse(textBox1.Text);
            operacao = "-";
            textBox1.Clear();
        }

        private void btnA_Click(object sender, EventArgs e)
        {
            // Adição
            valor1 = decimal.Parse(textBox1.Text);
            operacao = "+";
            textBox1.Clear();
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            // Limpar TextBox
            textBox1.Clear();
        }

        private void btnV_Click(object sender, EventArgs e)
        {
            // Vírgula
            if (!textBox1.Text.Contains(","))
            {  
                textBox1.Text += ",";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Backspace
            if (textBox1.Text.Length > 0)
            {
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            }
        }

        private void btnR_Click(object sender, EventArgs e)
        {
            // Resultado
            valor2 = decimal.Parse(textBox1.Text);
            decimal resultado = 0;

            switch (operacao)
            {
                case "+":
                    resultado = c.Somar(valor1, valor2);
                    break;

                case "-":
                    resultado = c.Subtrair(valor1, valor2);
                    break;

                case "*":
                    resultado = c.Multiplicar(valor1, valor2);
                    break;

                case "/":
                    resultado = c.Dividir(valor1, valor2);
                    break;
            }
            if (operacao == "/" && valor2 == 0)
            {
                textBox1.Text = "Não é possível dividir por zero";
            }
            else
            {
                textBox1.Text = resultado.ToString();
            }


        }
    }
}
