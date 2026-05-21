using System;
using System.Drawing;
using System.Windows.Forms;

namespace RPGClicker
{
    public partial class Form1 : Form
    {
        private int strength = 0;
        private int agility = 0;
        private int gold = 50;
        private int energy = 100;

        private Label lblStrength, lblAgility, lblGold, lblEnergy;
        private Button btnTrain, btnWork, btnBuy, btnFight;
        private ComboBox cmbShop;
        private Label lblPrice;
        private Timer energyTimer;

        private class ShopItem
        {
            public string Name { get; set; }
            public int Price { get; set; }
            public string Stat { get; set; }
            public int Value { get; set; }
        }

        private ShopItem[] shopItems = new ShopItem[]
        {
            new ShopItem { Name = "Гантели", Price = 50, Stat = "strength", Value = 2 },
            new ShopItem { Name = "Витамины", Price = 60, Stat = "agility", Value = 3 },
            new ShopItem { Name = "Тренажер", Price = 120, Stat = "strength", Value = 5 },
            new ShopItem { Name = "Книга ловкости", Price = 80, Stat = "agility", Value = 4 }
        };

        public Form1()
        {
            InitializeComponent();
            SetupUI();
            UpdateStatsDisplay();
            cmbShop.SelectedIndex = 0;
            energyTimer.Start();
        }

        private void SetupUI()
        {
            this.Text = "RPG Clicker - Тренировка";
            this.Size = new Size(400, 400);

            lblStrength = new Label() { Text = "Сила: 0", Location = new Point(30, 30), AutoSize = true };
            lblAgility = new Label() { Text = "Ловкость: 0", Location = new Point(30, 60), AutoSize = true };
            lblGold = new Label() { Text = "Золото: 50", Location = new Point(30, 90), AutoSize = true };
            lblEnergy = new Label() { Text = "Энергия: 100", Location = new Point(30, 120), AutoSize = true };

            btnTrain = new Button() { Text = "Тренироваться (+1 сила)", Location = new Point(30, 160), Size = new Size(150, 30) };
            btnTrain.Click += BtnTrain_Click;

            btnWork = new Button() { Text = "Работать (+10 золота)", Location = new Point(30, 200), Size = new Size(150, 30) };
            btnWork.Click += BtnWork_Click;

            cmbShop = new ComboBox() { Location = new Point(30, 250), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var item in shopItems)
                cmbShop.Items.Add($"{item.Name} - {item.Price} золота");
            cmbShop.SelectedIndexChanged += CmbShop_SelectedIndexChanged;

            lblPrice = new Label() { Text = "", Location = new Point(200, 253), AutoSize = true };

            btnBuy = new Button() { Text = "Купить", Location = new Point(200, 280), Size = new Size(80, 30) };
            btnBuy.Click += BtnBuy_Click;

            btnFight = new Button() { Text = "В бой!", Location = new Point(30, 280), Size = new Size(150, 30) };
            btnFight.Click += BtnFight_Click;

            Controls.Add(lblStrength);
            Controls.Add(lblAgility);
            Controls.Add(lblGold);
            Controls.Add(lblEnergy);
            Controls.Add(btnTrain);
            Controls.Add(btnWork);
            Controls.Add(cmbShop);
            Controls.Add(lblPrice);
            Controls.Add(btnBuy);
            Controls.Add(btnFight);

            energyTimer = new Timer();
            energyTimer.Interval = 1000;
            energyTimer.Tick += EnergyTimer_Tick;
        }

        private void UpdateStatsDisplay()
        {
            lblStrength.Text = $"Сила: {strength}";
            lblAgility.Text = $"Ловкость: {agility}";
            lblGold.Text = $"Золото: {gold}";
            lblEnergy.Text = $"Энергия: {energy}";
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void BtnTrain_Click(object sender, EventArgs e)
        {
            if (energy <= 0)
            {
                MessageBox.Show("Нет энергии!", "Предупреждение");
                return;
            }
            strength++;
            energy--;
            UpdateStatsDisplay();
        }

        private void BtnWork_Click(object sender, EventArgs e)
        {
            gold += 10;
            UpdateStatsDisplay();
        }

        private void BtnBuy_Click(object sender, EventArgs e)
        {
            int index = cmbShop.SelectedIndex;
            if (index < 0) return;
            ShopItem item = shopItems[index];

            if (gold >= item.Price)
            {
                gold -= item.Price;
                if (item.Stat == "strength")
                    strength += item.Value;
                else if (item.Stat == "agility")
                    agility += item.Value;
                UpdateStatsDisplay();
                MessageBox.Show($"Вы купили {item.Name}!", "Покупка");
            }
            else
            {
                MessageBox.Show($"Не хватает золота! Нужно {item.Price}", "Ошибка");
            }
        }

        private void CmbShop_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = cmbShop.SelectedIndex;
            if (index >= 0)
                lblPrice.Text = $"Цена: {shopItems[index].Price}";
        }

        private void EnergyTimer_Tick(object sender, EventArgs e)
        {
            if (energy > 0)
            {
                energy--;
                UpdateStatsDisplay();
                if (energy == 0)
                {
                    btnTrain.Enabled = false;
                    MessageBox.Show("Энергия закончилась!", "Усталость");
                }
            }
        }

        private void BtnFight_Click(object sender, EventArgs e)
        {
            BattleForm battle = new BattleForm(strength, agility);
            battle.ShowDialog();
        }
    }
}