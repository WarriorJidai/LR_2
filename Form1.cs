using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Microsoft.VisualBasic;

namespace LR_2
{
    public partial class Form1 : Form
    {
        Matrix matrix;

        public Form1()
        {
            InitializeComponent();
        }

        // Кнопка "Ввести розміри"
        private void buttonInputSize_Click(object sender, EventArgs e)
        {
            try
            {
                string inputN = Interaction.InputBox("Введіть кількість рядків (N):", "Розмір матриці");
                int n = int.Parse(inputN);
                string inputM = Interaction.InputBox("Введіть кількість стовпців (M):", "Розмір матриці");
                int m = int.Parse(inputM);

                matrix = new Matrix(n, m);
                matrix.Generate();
                matrix.Output();

                int zeros = matrix.CountZeros();
                MessageBox.Show("Кількість нулів: " + zeros);

                matrix.WriteToFile("matrix.txt");
            }
            catch
            {
                MessageBox.Show("Помилка введення!");
            }
        }

        // Кнопка "Автоматична генерація"
        private void buttonAuto_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();

            int n = rnd.Next(2, 10);
            int m = rnd.Next(2, 10);

            matrix = new Matrix(n, m);
            matrix.Generate();
            matrix.Output();

            int zeros = matrix.CountZeros();
            MessageBox.Show("Кількість нулів: " + zeros);

            matrix.WriteToFile("matrix.txt");
        }

        // Кнопка "Завантажити з файлу"
        private void buttonLoad_Click(object sender, EventArgs e)
        {
            try
            {
                matrix = new Matrix();
                matrix.ReadFromFile("matrix.txt");
                matrix.Output();
            }
            catch
            {
                MessageBox.Show("Файл не знайдено!");
            }
        }
    }
}