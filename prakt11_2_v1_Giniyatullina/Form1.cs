using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prakt11_2_v1_Giniyatullina
{
    public partial class Form1 : Form
    {
        private Student[] students = new Student[10];
        private int studentCount = 0; // Счетчик добавленных студентов
        public Form1()
        {
            InitializeComponent();
        }

        private void numericUpDown4_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (studentCount >= 10)
            {
                MessageBox.Show("Больше нельзя добавить студентов, массив полный.");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Введите все данные.");
                return;
            }

            // Создаем временный массив оценок
            int[] Grades1 = new int[5];
            Grades1[0] = (int)numericUpDown1.Value;
            Grades1[1] = (int)numericUpDown2.Value;
            Grades1[2] = (int)numericUpDown3.Value;
            Grades1[3] = (int)numericUpDown4.Value;
            Grades1[4] = (int)numericUpDown5.Value;

            if (students[studentCount] == null)
                students[studentCount] = new Student();
            // Считаем средний балл
            int sum = 0;
            foreach (int grade in Grades1)
            {
                sum += grade;
            }
            double SR = (double)sum / 5;

            // Заполняем структуру и добавляем в массив
            students[studentCount].name = textBox1.Text;
            students[studentCount].group = textBox3.Text;
            students[studentCount].grades = Grades1;
            students[studentCount].SRGrade = SR;
            studentCount++;

            // Очистка полей и вывод
            textBox1.Clear();
            textBox3.Clear();
            numericUpDown1.Value = numericUpDown2.Value = numericUpDown3.Value = numericUpDown4.Value = numericUpDown5.Value = 3;
            textBox1.Focus();
            DisplayAllStudents("Студент добавлен:");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Сортировка пузырьком
            for (int i = 0; i < studentCount - 1; i++)
            {
                for (int j = 0; j < studentCount - i - 1; j++)
                {
                    if (students[j].SRGrade > students[j + 1].SRGrade)
                    {
                        Student temp = students[j];
                        students[j] = students[j + 1];
                        students[j + 1] = temp;
                    }
                }
            }
            DisplayAllStudents("Студенты отсортированы по среднему баллу:");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox1.Items.Add("Студенты, имеющие оценки только 4 или 5:");

            for (int i = 0; i < studentCount; i++)
            {
                bool allHighGrades = true;
                foreach (int grade in students[i].grades)
                {
                    if (grade < 4) 
                    {
                        allHighGrades = false;
                    }
                }

                if (allHighGrades)
                {
                    listBox1.Items.Add($"- {students[i].name}, Группа: {students[i].group}");
                }
            }

            if (listBox1.Items.Count == 1) 
            {
                listBox1.Items.Add("Таких студентов нет.");
            }
        }
        private void DisplayAllStudents(string title)
        {
            listBox1.Items.Clear();
            listBox1.Items.Add(title);
            for (int i = 0; i < studentCount; i++)
            {
                listBox1.Items.Add($"- {students[i].name}, Группа: {students[i].group}, Средний балл: {students[i].SRGrade:F2}");
            }
        }
    }
}
