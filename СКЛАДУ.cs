using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace СкладскойУчет
{
    public partial class Form1 : Form
    {
        List<Tovar> tovari = new List<Tovar>();

        TextBox txtNazvanie;
        NumericUpDown numKolichestvo;
        ComboBox cmbKategoria;
        Button btnDobavit;
        Button btnUdalit;
        Button btnPlus;
        Button btnMinus;
        Button btnDeficit;
        TextBox txtPoisk;
        ListBox listBoxTovari;
        Label lblStatistika;
        Label lblPredprezhdenie;

        public class Tovar
        {
            public string Nazvanie { get; set; }
            public int Kolichestvo { get; set; }
            public string Kategoria { get; set; }
        }

        public Form1()
        {
            SozdatElementy();
            ObnovitSpisok();
        }

        private void SozdatElementy()
        {
            this.Text = "Складской учет 2.0";
            this.Size = new Size(750, 550);

            Label lblNazvanie = new Label();
            lblNazvanie.Text = "Название:";
            lblNazvanie.Location = new Point(20, 20);
            lblNazvanie.Size = new Size(80, 25);

            txtNazvanie = new TextBox();
            txtNazvanie.Location = new Point(100, 20);
            txtNazvanie.Size = new Size(150, 25);

            Label lblKolichestvo = new Label();
            lblKolichestvo.Text = "Количество:";
            lblKolichestvo.Location = new Point(20, 60);
            lblKolichestvo.Size = new Size(80, 25);

            numKolichestvo = new NumericUpDown();
            numKolichestvo.Location = new Point(100, 60);
            numKolichestvo.Size = new Size(150, 25);
            numKolichestvo.Minimum = 0;
            numKolichestvo.Maximum = 1000;
            numKolichestvo.Value = 1;

            Label lblKategoria = new Label();
            lblKategoria.Text = "Категория:";
            lblKategoria.Location = new Point(20, 100);
            lblKategoria.Size = new Size(80, 25);

            cmbKategoria = new ComboBox();
            cmbKategoria.Location = new Point(100, 100);
            cmbKategoria.Size = new Size(150, 25);
            cmbKategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategoria.Items.Add("Еда");
            cmbKategoria.Items.Add("Техника");
            cmbKategoria.Items.Add("Одежда");
            cmbKategoria.Items.Add("Хрупкое");
            cmbKategoria.SelectedIndex = 0;

            btnDobavit = new Button();
            btnDobavit.Text = "Добавить товар";
            btnDobavit.Location = new Point(20, 140);
            btnDobavit.Size = new Size(230, 35);
            btnDobavit.BackColor = Color.LightGreen;
            btnDobavit.Click += BtnDobavit_Click;

            btnUdalit = new Button();
            btnUdalit.Text = "Удалить товар";
            btnUdalit.Location = new Point(20, 185);
            btnUdalit.Size = new Size(230, 35);
            btnUdalit.BackColor = Color.LightCoral;
            btnUdalit.Click += BtnUdalit_Click;

            Label lblPoisk = new Label();
            lblPoisk.Text = "Поиск:";
            lblPoisk.Location = new Point(280, 20);
            lblPoisk.Size = new Size(50, 25);

            txtPoisk = new TextBox();
            txtPoisk.Location = new Point(330, 20);
            txtPoisk.Size = new Size(200, 25);
            txtPoisk.TextChanged += TxtPoisk_TextChanged;

            listBoxTovari = new ListBox();
            listBoxTovari.Location = new Point(280, 60);
            listBoxTovari.Size = new Size(430, 300);
            listBoxTovari.Font = new Font("Arial", 10);

            btnPlus = new Button();
            btnPlus.Text = "+";
            btnPlus.Location = new Point(280, 380);
            btnPlus.Size = new Size(60, 40);
            btnPlus.BackColor = Color.LightBlue;
            btnPlus.Font = new Font("Arial", 16, FontStyle.Bold);
            btnPlus.Click += BtnPlus_Click;

            btnMinus = new Button();
            btnMinus.Text = "-";
            btnMinus.Location = new Point(350, 380);
            btnMinus.Size = new Size(60, 40);
            btnMinus.BackColor = Color.LightBlue;
            btnMinus.Font = new Font("Arial", 16, FontStyle.Bold);
            btnMinus.Click += BtnMinus_Click;

            btnDeficit = new Button();
            btnDeficit.Text = "Показать дефицит (меньше 3 шт)";
            btnDeficit.Location = new Point(430, 380);
            btnDeficit.Size = new Size(280, 40);
            btnDeficit.BackColor = Color.Orange;
            btnDeficit.Click += BtnDeficit_Click;

            lblStatistika = new Label();
            lblStatistika.Text = "Общее количество товаров: 0";
            lblStatistika.Location = new Point(280, 440);
            lblStatistika.Size = new Size(430, 25);
            lblStatistika.Font = new Font("Arial", 10, FontStyle.Bold);

            lblPredprezhdenie = new Label();
            lblPredprezhdenie.Text = "";
            lblPredprezhdenie.Location = new Point(280, 470);
            lblPredprezhdenie.Size = new Size(430, 30);
            lblPredprezhdenie.Font = new Font("Arial", 9, FontStyle.Bold);
            lblPredprezhdenie.ForeColor = Color.Red;

            Controls.Add(lblNazvanie);
            Controls.Add(txtNazvanie);
            Controls.Add(lblKolichestvo);
            Controls.Add(numKolichestvo);
            Controls.Add(lblKategoria);
            Controls.Add(cmbKategoria);
            Controls.Add(btnDobavit);
            Controls.Add(btnUdalit);
            Controls.Add(lblPoisk);
            Controls.Add(txtPoisk);
            Controls.Add(listBoxTovari);
            Controls.Add(btnPlus);
            Controls.Add(btnMinus);
            Controls.Add(btnDeficit);
            Controls.Add(lblStatistika);
            Controls.Add(lblPredprezhdenie);
        }

        private void ObnovitSpisok()
        {
            listBoxTovari.Items.Clear();

            List<Tovar> otfiltrovannye = PoluchitOtfiltrovannyeTovary();

            foreach (Tovar t in otfiltrovannye)
            {
                string stroka = t.Nazvanie + " | " + t.Kolichestvo + " шт | " + t.Kategoria;

                if (t.Kolichestvo < 5)
                {
                    stroka = stroka + "СРОЧНО ТРЕБУЕТСЯ ЗАКУПКА!";
                }

                listBoxTovari.Items.Add(stroka);
            }

            ObnovitStatistiku();
        }

        private List<Tovar> PoluchitOtfiltrovannyeTovary()
        {
            string poiskovayaStroka = txtPoisk.Text.ToLower();

            if (poiskovayaStroka == "")
            {
                return tovari;
            }

            List<Tovar> rezultat = new List<Tovar>();
            foreach (Tovar t in tovari)
            {
                if (t.Nazvanie.ToLower().Contains(poiskovayaStroka))
                {
                    rezultat.Add(t);
                }
            }
            return rezultat;
        }

        private void ObnovitStatistiku()
        {
            int vsego = 0;
            foreach (Tovar t in tovari)
            {
                vsego = vsego + t.Kolichestvo;
            }
            lblStatistika.Text = " Общее количество товаров на складе: " + vsego + " шт";

            bool estDeficit = false;
            string deficitnyeTovary = "";

            foreach (Tovar t in tovari)
            {
                if (t.Kolichestvo < 5)
                {
                    estDeficit = true;
                    deficitnyeTovary = deficitnyeTovary + t.Nazvanie + ", ";
                }
            }

            if (estDeficit)
            {
                deficitnyeTovary = deficitnyeTovary.TrimEnd(',', ' ');
                lblPredprezhdenie.Text = " ВНИМАНИЕ! Малый запас: " + deficitnyeTovary + " (меньше 5 шт)";
                lblPredprezhdenie.ForeColor = Color.Red;
            }
            else
            {
                lblPredprezhdenie.Text = "Все товары в достаточном количестве";
                lblPredprezhdenie.ForeColor = Color.Green;
            }
        }

        private void BtnDobavit_Click(object sender, EventArgs e)
        {
            if (txtNazvanie.Text == "")
            {
                MessageBox.Show("Введите название товара!", "Ошибка");
                return;
            }

            Tovar novyTovar = new Tovar();
            novyTovar.Nazvanie = txtNazvanie.Text;
            novyTovar.Kolichestvo = (int)numKolichestvo.Value;
            novyTovar.Kategoria = cmbKategoria.SelectedItem.ToString();

            tovari.Add(novyTovar);

            ObnovitSpisok();

            txtNazvanie.Text = "";
            numKolichestvo.Value = 1;
            cmbKategoria.SelectedIndex = 0;

            MessageBox.Show("Товар добавлен!", "Успех");
        }

        private void BtnUdalit_Click(object sender, EventArgs e)
        {
            if (listBoxTovari.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите товар для удаления!", "Ошибка");
                return;
            }

            List<Tovar> otfiltrovannye = PoluchitOtfiltrovannyeTovary();
            Tovar vybranyTovar = otfiltrovannye[listBoxTovari.SelectedIndex];

            DialogResult rezultat = MessageBox.Show("Удалить товар \"" + vybranyTovar.Nazvanie + "\"?",
                "Подтверждение", MessageBoxButtons.YesNo);

            if (rezultat == DialogResult.Yes)
            {
                tovari.Remove(vybranyTovar);
                ObnovitSpisok();
            }
        }

        private void BtnPlus_Click(object sender, EventArgs e)
        {
            if (listBoxTovari.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите товар!", "Ошибка");
                return;
            }

            List<Tovar> otfiltrovannye = PoluchitOtfiltrovannyeTovary();
            Tovar vybranyTovar = otfiltrovannye[listBoxTovari.SelectedIndex];

            vybranyTovar.Kolichestvo++;

            ObnovitSpisok();
        }

        private void BtnMinus_Click(object sender, EventArgs e)
        {
            if (listBoxTovari.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите товар!", "Ошибка");
                return;
            }

            List<Tovar> otfiltrovannye = PoluchitOtfiltrovannyeTovary();
            Tovar vybranyTovar = otfiltrovannye[listBoxTovari.SelectedIndex];

            if (vybranyTovar.Kolichestvo > 0)
            {
                vybranyTovar.Kolichestvo--;
                ObnovitSpisok();
            }
            else
            {
                MessageBox.Show("Количество не может быть отрицательным!", "Ошибка");
            }
        }

        private void BtnDeficit_Click(object sender, EventArgs e)
        {
            List<Tovar> deficitTovary = new List<Tovar>();

            foreach (Tovar t in tovari)
            {
                if (t.Kolichestvo < 3)
                {
                    deficitTovary.Add(t);
                }
            }

            if (deficitTovary.Count == 0)
            {
                MessageBox.Show("Нет товаров с количеством меньше 3 штук!", "Информация");
                return;
            }

            listBoxTovari.Items.Clear();

            foreach (Tovar t in deficitTovary)
            {
                string stroka = t.Nazvanie + " | " + t.Kolichestvo + " шт | " + t.Kategoria;
                listBoxTovari.Items.Add(stroka);
            }

            MessageBox.Show("Найдено " + deficitTovary.Count + " товаров с дефицитом (меньше 3 шт)",
                "Результат фильтрации");

            Timer timer = new Timer();
            timer.Interval = 3000;
            timer.Tick += (s, args) =>
            {
                ObnovitSpisok();
                timer.Stop();
            };
            timer.Start();
        }

        private void TxtPoisk_TextChanged(object sender, EventArgs e)
        {
            ObnovitSpisok();
        }
    }
}