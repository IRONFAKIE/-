using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Кот
{
    public partial class Form1 : Form
    {
        public class Cat
        {
            public int Health { get; private set; }

            public string ColorStatus
            {
                get
                {
                    if (Health > 70) return "ХЛОРОФIЛУС";
                    if (Health > 30) return "ТРIУГОЛЬНIК";
                    if (Health > 0) return "ЕРШIК";
                    return "ПАДАКОНIК";
                }
            }

            public Cat(int initialHealth)
            {
                Health = initialHealth;
            }

            public void Feed(int amount)
            {
                if (amount < 0) return; // Защита от отрицательных значений
                Health += amount;
                if (Health > 100) Health = 100;
            }

            public void Punish(int amount)
            {
                if (amount < 0) return; // Защита от отрицательных значений
                Health -= amount;
                if (Health < 0) Health = 0; // Здоровье не может быть отрицательным
            }
        }

        private Cat myCat;
        private System.Windows.Forms.Timer timer;
        private Image greenCat;
        private Image yellowCat;
        private Image redCat;
        private Image whiteCat;

        public Form1()
        {
            InitializeComponent();
            InitializeCat();
            InitializeTimer();
            LoadCatImages();
            UpdateCatStatus();
        }

        private void InitializeCat()
        {
            myCat = new Cat(initialHealth: 100);
            this.Text = "Кiт";
        }

        private void InitializeTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            myCat.Punish(1);
            UpdateCatStatus();

            if (myCat.Health <= 0)
            {
                timer.Stop();
                MessageBox.Show("Кiт вмер...", "Печалька");
                button1.Enabled = false;
                button2.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
            }
        }

        private void UpdateCatStatus()
        {
            progressBar1.Value = Math.Max(0, Math.Min(100, myCat.Health));
            label1.Text = $"СОСТОЯНИЕ: {myCat.ColorStatus} (ЗДОРОВЬЕ: {myCat.Health})";
            pictureBox1.Image = myCat.ColorStatus switch
            {
                "ХЛОРОФIЛУС" => greenCat,
                "ТРIУГОЛЬНIК" => yellowCat,
                "ЕРШIК" => redCat,
                _ => whiteCat
            };
        }

        private void LoadCatImages()
        {
            try
            {
                greenCat = Image.FromFile("C:\\Users\\fakie\\source\\repos\\Кот\\Кот\\Resources\\green_cat.png");
                yellowCat = Image.FromFile("C:\\Users\\fakie\\source\\repos\\Кот\\Кот\\Resources\\yellow_cat.jpg");
                redCat = Image.FromFile("C:\\Users\\fakie\\source\\repos\\Кот\\Кот\\Resources\\red_cat.png");
                whiteCat = Image.FromFile("C:\\Users\\fakie\\source\\repos\\Кот\\Кот\\Resources\\white_cat.jpg");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображений: {ex.Message}");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            myCat.Feed(1);
            UpdateCatStatus();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            myCat.Punish(10);
            UpdateCatStatus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            myCat.Feed(42);
            UpdateCatStatus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            myCat.Punish(52);
            UpdateCatStatus();
        }
    }
}