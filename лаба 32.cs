using System;
using System.Drawing;
using System.Windows.Forms;

namespace RPGClicker
{
    public partial class BattleForm : Form
    {
        private int strength;
        private int agility;
        private int bossHealth = 100;
        private Random rnd = new Random();

        private Label lblBossHealth;
        private Button btnAttack;
        private PictureBox pictureHero;
        private PictureBox pictureBoss;
        private Label lblHeroTitle, lblBossTitle;

      
        public BattleForm(int heroStrength, int heroAgility)
        {
            strength = heroStrength;
            agility = heroAgility;
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Арена - Бой с боссом";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;

            lblBossHealth = new Label()
            {
                Text = $"Здоровье босса: {bossHealth}",
                Location = new Point(30, 30),
                AutoSize = true,
                Font = new Font("Arial", 12, FontStyle.Bold)
            };

            btnAttack = new Button()
            {
                Text = "Ударить!",
                Location = new Point(180, 300),
                Size = new Size(120, 40),
                BackColor = Color.LightCoral
            };
            btnAttack.Click += BtnAttack_Click;

            pictureHero = new PictureBox()
            {
                Location = new Point(50, 100),
                Size = new Size(100, 100),
                BackColor = Color.Green
            };

            pictureBoss = new PictureBox()
            {
                Location = new Point(330, 100),
                Size = new Size(100, 100),
                BackColor = Color.DarkRed
            };

            lblHeroTitle = new Label() { Text = "Герой", Location = new Point(80, 80), AutoSize = true };
            lblBossTitle = new Label() { Text = "Босс", Location = new Point(370, 80), AutoSize = true };

            this.Controls.Add(lblBossHealth);
            this.Controls.Add(btnAttack);
            this.Controls.Add(pictureHero);
            this.Controls.Add(pictureBoss);
            this.Controls.Add(lblHeroTitle);
            this.Controls.Add(lblBossTitle);
        }

        private void UpdateUI()
        {
            lblBossHealth.Text = $"Здоровье босса: {bossHealth}";
        }

        private void BtnAttack_Click(object sender, EventArgs e)
        {
            if (bossHealth <= 0)
            {
                MessageBox.Show("Босс уже повержен!", "Победа");
                this.Close();
                return;
            }

            int damage = strength * 2;
            bool isCritical = false;

            
            int chance = agility;
            if (chance > 100) chance = 100;
            int roll = rnd.Next(1, 101);

            if (roll <= chance)
            {
                damage *= 2;
                isCritical = true;
            }

            bossHealth -= damage;
            if (bossHealth < 0) bossHealth = 0;

            string critMsg = isCritical ? " КРИТИЧЕСКИЙ УДАР!" : "";
            MessageBox.Show($"Вы нанесли {damage} урона!{critMsg}", "Атака");

            UpdateUI();

            if (bossHealth <= 0)
            {
                MessageBox.Show("Поздравляем! Вы победили босса!", "Победа");
                this.Close();
            }
        }
    }
}