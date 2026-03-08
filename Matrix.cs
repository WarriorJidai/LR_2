using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LR_2
{
    internal class Matrix
    {
        private int n;
        private int m;
        private int[,] a;

        public Matrix() { }

        public enum MatrixGenerationMode
        {
            Manual,
            Auto
        }

        public Matrix(int n, int m)
        {
            this.n = n;
            this.m = m;
            a = new int[n, m];
        }

        public void Generate()
        {
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    a[i, j] = rnd.Next(0, 10);
        }

        public int CountZeros()
        {
            int count = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (a[i, j] == 0)
                        count++;
            return count;
        }

        public void Output()
        {
            string s = "";
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    s += a[i, j] + " ";
                s += "\n";
            }

            MessageBox.Show(s);
        }

        public void WriteToFile(string path)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine(n);
                sw.WriteLine(m);

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                        sw.Write(a[i, j] + " ");
                    sw.WriteLine();
                }
            }
        }

        public void ReadFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);

            n = int.Parse(lines[0]);
            m = int.Parse(lines[1]);

            a = new int[n, m];

            for (int i = 0; i < n; i++)
            {
                string[] parts = lines[i + 2].Split(' ');
                for (int j = 0; j < m; j++)
                    a[i, j] = int.Parse(parts[j]);
            }
        }
    }
}
