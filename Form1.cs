using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace modestov15
{
    public partial class Form1 : Form
    {
        private Vector vector1;
        private Vector vector2;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string[] lines = System.IO.File.ReadAllLines("vector.txt");

                if (lines.Length < 2)
                {
                    MessageBox.Show("В файле должно быть как минимум две строки для двух векторов.");
                    return;
                }

                string[] v1 = lines[0].Trim().Split(' ');
                string[] v2 = lines[1].Trim().Split(' ');

                if (v1.Length != 6 || v2.Length != 6)
                {
                    MessageBox.Show("Каждая строка должна содержать 6 чисел (X1 Y1 Z1 X2 Y2 Z2).");
                    return;
                }

                vector1 = new Vector(
                    double.Parse(v1[0]), double.Parse(v1[1]), double.Parse(v1[2]),
                    double.Parse(v1[3]), double.Parse(v1[4]), double.Parse(v1[5])
                );

                vector2 = new Vector(
                    double.Parse(v2[0]), double.Parse(v2[1]), double.Parse(v2[2]),
                    double.Parse(v2[3]), double.Parse(v2[4]), double.Parse(v2[5])
                );

                textBox1.Text = $"Векторы успешно загружены из файла:\r\nВектор1: {vector1}\r\nВектор2: {vector2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при чтении файла: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (vector1 == null || vector2 == null)
            {
                MessageBox.Show("Сначала загрузите векторы из файла.");
                return;
            }

            string operation = comboBox1.SelectedItem.ToString();
            string result = "";

            switch (operation)
            {
                case "Сложение":
                    result = vector1.Add(vector2).ToString();
                    break;
                case "Вычитание":
                    result = vector1.Subtract(vector2).ToString();
                    break;
                case "Скалярное произведение":
                    result = vector1.Dot(vector2).ToString("F2");
                    break;
                case "Длина вектора":
                    result = $"Длина вектора1: {vector1.Length():F2}\r\nДлина вектора2: {vector2.Length():F2}";
                    break;
                case "Косинус угла":
                    result = vector1.CosAngle(vector2).ToString("F2");
                    break;
            }

            textBox1.Text = result;
        }
    }
}
