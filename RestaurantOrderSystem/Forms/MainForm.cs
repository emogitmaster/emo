using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestaurantOrderSystem.Forms
{
    public class MainForm : Form
    {
        private Panel contentPanel;
        private Panel sidebar;
        private Panel topbar;

        private Label titleLabel;
        private Label subtitleLabel;

        private Button btnHome;
        private Button btnMenu;
        private Button btnOrders;

        private readonly Color sidebarColor = Color.FromArgb(24, 28, 38);
        private readonly Color sidebarHoverColor = Color.FromArgb(38, 45, 60);
        private readonly Color sidebarActiveColor = Color.FromArgb(57, 93, 193);
        private readonly Color appBackColor = Color.FromArgb(245, 247, 251);
        private readonly Color cardBackColor = Color.White;
        private readonly Color textMainColor = Color.FromArgb(30, 34, 45);
        private readonly Color textSoftColor = Color.FromArgb(110, 118, 135);
        private readonly Color accentColor = Color.FromArgb(230, 126, 34);

        public MainForm()
        {
            InitUI();
            LoadHomePage();
        }

        private void InitUI()
        {
            this.Text = "Restaurant Order System";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 1280;
            this.Height = 780;
            this.MinimumSize = new Size(1100, 700);
            this.BackColor = appBackColor;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            CreateSidebar();
            CreateTopbar();
            CreateContentPanel();

            this.Controls.Add(contentPanel);
            this.Controls.Add(topbar);
            this.Controls.Add(sidebar);

            SetActiveButton(btnHome);
        }

        private void CreateSidebar()
        {
            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = sidebarColor
            };

            Label appLogo = new Label
            {
                Text = "🍽",
                Font = new Font("Segoe UI Emoji", 22F, FontStyle.Regular),
                ForeColor = Color.White,
                AutoSize = true,
                Left = 20,
                Top = 22
            };

            Label appTitle = new Label
            {
                Text = "Bella Vista",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Left = 58,
                Top = 22
            };

            Label appSub = new Label
            {
                Text = "Restaurant Dashboard",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(175, 184, 204),
                AutoSize = true,
                Left = 60,
                Top = 55
            };

            Label navLabel = new Label
            {
                Text = "НАВИГАЦИЯ",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(150, 160, 180),
                AutoSize = true,
                Left = 20,
                Top = 110
            };

            btnHome = CreateSidebarButton("Начало", 145);
            btnMenu = CreateSidebarButton("Меню", 200);
            btnOrders = CreateSidebarButton("Поръчки", 255);

            btnHome.Click += (s, e) =>
            {
                SetActiveButton(btnHome);
                LoadHomePage();
            };

            btnMenu.Click += (s, e) =>
            {
                SetActiveButton(btnMenu);
                LoadForm(new MenuForm());
            };

            btnOrders.Click += (s, e) =>
            {
                SetActiveButton(btnOrders);
                LoadForm(new OrdersForm());
            };

            sidebar.Controls.Add(appLogo);
            sidebar.Controls.Add(appTitle);
            sidebar.Controls.Add(appSub);
            sidebar.Controls.Add(navLabel);
            sidebar.Controls.Add(btnHome);
            sidebar.Controls.Add(btnMenu);
            sidebar.Controls.Add(btnOrders);
        }

        private void CreateTopbar()
        {
            topbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 78,
                BackColor = Color.White
            };

            titleLabel = new Label
            {
                Text = "Начално табло",
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = textMainColor,
                AutoSize = true,
                Left = 30,
                Top = 14
            };

            subtitleLabel = new Label
            {
                Text = "Управление на ресторанта, менюто и поръчките",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = textSoftColor,
                AutoSize = true,
                Left = 32,
                Top = 46
            };

            topbar.Controls.Add(titleLabel);
            topbar.Controls.Add(subtitleLabel);
        }

        private void CreateContentPanel()
        {
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = appBackColor,
                AutoScroll = true
            };
        }

        private Button CreateSidebarButton(string text, int top)
        {
            Button btn = new Button
            {
                Text = text,
                Left = 15,
                Top = top,
                Width = 190,
                Height = 44,
                FlatStyle = FlatStyle.Flat,
                BackColor = sidebarColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;

            btn.MouseEnter += (s, e) =>
            {
                if (btn.BackColor != sidebarActiveColor)
                    btn.BackColor = sidebarHoverColor;
            };

            btn.MouseLeave += (s, e) =>
            {
                if (btn.BackColor != sidebarActiveColor)
                    btn.BackColor = sidebarColor;
            };

            return btn;
        }

        private void SetActiveButton(Button activeButton)
        {
            Button[] buttons = { btnHome, btnMenu, btnOrders };

            foreach (Button btn in buttons)
            {
                btn.BackColor = sidebarColor;
                btn.ForeColor = Color.White;
            }

            activeButton.BackColor = sidebarActiveColor;
            activeButton.ForeColor = Color.White;
        }

        private void LoadHomePage()
        {
            contentPanel.Controls.Clear();

            titleLabel.Text = "Начално табло";
            subtitleLabel.Text = "Добре дошли в нашия ресторант";

            Panel heroPanel = CreateCard(30, 30, 980, 260);
            heroPanel.BackColor = Color.FromArgb(33, 37, 48);

            Panel heroImage = new Panel
            {
                Left = 560,
                Top = 20,
                Width = 390,
                Height = 220,
                BackColor = Color.FromArgb(68, 75, 90)
            };

            Label heroImageText = new Label
            {
                Text = "МЯСТО ЗА СНИМКА\nНА РЕСТОРАНТА / ХРАНА",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.WhiteSmoke,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };
            heroImage.Controls.Add(heroImageText);

            Label heroTitle = new Label
            {
                Text = "Bella Vista Restaurant",
                Left = 30,
                Top = 35,
                Width = 450,
                Height = 40,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.White
            };

            Label heroWelcome = new Label
            {
                Text = "Добре дошли в нашия ресторант",
                Left = 32,
                Top = 85,
                Width = 400,
                Height = 30,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 214, 153)
            };

            Label heroDescription = new Label
            {
                Text = "Уютна атмосфера, вкусна храна и лесно управление на менюто, поръчките и клиентското обслужване в едно модерно приложение.",
                Left = 32,
                Top = 125,
                Width = 470,
                Height = 70,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(220, 224, 232)
            };

            Button heroMenuButton = CreatePrimaryButton("Отвори меню", 32, 205, 140, 38);
            heroMenuButton.Click += (s, e) =>
            {
                SetActiveButton(btnMenu);
                LoadForm(new MenuForm());
            };

            Button heroOrdersButton = CreateOutlineButton("Отвори поръчки", 182, 205, 150, 38);
            heroOrdersButton.Click += (s, e) =>
            {
                SetActiveButton(btnOrders);
                LoadForm(new OrdersForm());
            };

            heroPanel.Controls.Add(heroTitle);
            heroPanel.Controls.Add(heroWelcome);
            heroPanel.Controls.Add(heroDescription);
            heroPanel.Controls.Add(heroMenuButton);
            heroPanel.Controls.Add(heroOrdersButton);
            heroPanel.Controls.Add(heroImage);

            Panel contactCard = CreateCard(30, 315, 300, 150);
            Label contactTitle = CreateSectionTitle("Контакти", 20, 18);
            Label phoneLabel = new Label
            {
                Text = "📞  +359 888 123 456",
                Left = 20,
                Top = 60,
                Width = 240,
                Height = 25,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = textMainColor
            };
            Label emailLabel = new Label
            {
                Text = "✉️  hello@bellavista.bg",
                Left = 20,
                Top = 95,
                Width = 240,
                Height = 25,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = textMainColor
            };
            contactCard.Controls.Add(contactTitle);
            contactCard.Controls.Add(phoneLabel);
            contactCard.Controls.Add(emailLabel);

            Panel infoCard = CreateCard(350, 315, 300, 150);
            Label infoTitle = CreateSectionTitle("За ресторанта", 20, 18);
            Label infoText = new Label
            {
                Text = "Модерно място за вкусна храна, приятна обстановка и бързо обслужване. Подходящо за семейни вечери и специални поводи.",
                Left = 20,
                Top = 58,
                Width = 255,
                Height = 65,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = textSoftColor
            };
            infoCard.Controls.Add(infoTitle);
            infoCard.Controls.Add(infoText);

            Panel logoCard = CreateCard(670, 315, 340, 150);
            Label logoTitle = CreateSectionTitle("Лого / основна снимка", 20, 18);
            Panel logoPlaceholder = new Panel
            {
                Left = 20,
                Top = 55,
                Width = 290,
                Height = 70,
                BackColor = Color.FromArgb(236, 239, 244)
            };
            Label logoText = new Label
            {
                Text = "Тук можеш да сложиш лого или снимка",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                ForeColor = textSoftColor
            };
            logoPlaceholder.Controls.Add(logoText);
            logoCard.Controls.Add(logoTitle);
            logoCard.Controls.Add(logoPlaceholder);

            Label promoHeader = new Label
            {
                Text = "🔥 Месечни промоции",
                Left = 30,
                Top = 490,
                Width = 350,
                Height = 30,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = textMainColor
            };

            Panel promo1 = CreatePromoCard(
                30, 535,
                "BBQ Бургер",
                "Сочно телешко, чедър, сос и картофи.",
                "12.90 лв.",
                "СНИМКА"
            );

            Panel promo2 = CreatePromoCard(
                355, 535,
                "Пица Маргарита",
                "Свежи домати, моцарела и босилек.",
                "14.50 лв.",
                "СНИМКА"
            );

            Panel promo3 = CreatePromoCard(
                680, 535,
                "Чийзкейк",
                "Кремообразен десерт с ягодов топинг.",
                "6.90 лв.",
                "СНИМКА"
            );

            contentPanel.Controls.Add(heroPanel);
            contentPanel.Controls.Add(contactCard);
            contentPanel.Controls.Add(infoCard);
            contentPanel.Controls.Add(logoCard);
            contentPanel.Controls.Add(promoHeader);
            contentPanel.Controls.Add(promo1);
            contentPanel.Controls.Add(promo2);
            contentPanel.Controls.Add(promo3);
        }

        private Panel CreatePromoCard(int left, int top, string name, string description, string price, string imageText)
        {
            Panel card = CreateCard(left, top, 300, 240);

            Panel imagePanel = new Panel
            {
                Left = 15,
                Top = 15,
                Width = 270,
                Height = 100,
                BackColor = Color.FromArgb(236, 239, 244)
            };

            Label imageLabel = new Label
            {
                Text = imageText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                ForeColor = textSoftColor
            };

            imagePanel.Controls.Add(imageLabel);

            Label nameLabel = new Label
            {
                Text = name,
                Left = 15,
                Top = 128,
                Width = 230,
                Height = 25,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = textMainColor
            };

            Label descLabel = new Label
            {
                Text = description,
                Left = 15,
                Top = 158,
                Width = 255,
                Height = 38,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = textSoftColor
            };

            Label priceLabel = new Label
            {
                Text = price,
                Left = 15,
                Top = 205,
                Width = 100,
                Height = 22,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = accentColor
            };

            Button actionBtn = new Button
            {
                Text = "Виж повече",
                Left = 180,
                Top = 198,
                Width = 105,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 249, 252),
                ForeColor = textMainColor,
                Cursor = Cursors.Hand
            };
            actionBtn.FlatAppearance.BorderColor = Color.FromArgb(220, 225, 235);

            actionBtn.MouseEnter += (s, e) => actionBtn.BackColor = Color.FromArgb(235, 239, 246);
            actionBtn.MouseLeave += (s, e) => actionBtn.BackColor = Color.FromArgb(248, 249, 252);

            card.Controls.Add(imagePanel);
            card.Controls.Add(nameLabel);
            card.Controls.Add(descLabel);
            card.Controls.Add(priceLabel);
            card.Controls.Add(actionBtn);

            return card;
        }

        private Panel CreateCard(int left, int top, int width, int height)
        {
            Panel card = new Panel
            {
                Left = left,
                Top = top,
                Width = width,
                Height = height,
                BackColor = cardBackColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            return card;
        }

        private Label CreateSectionTitle(string text, int left, int top)
        {
            return new Label
            {
                Text = text,
                Left = left,
                Top = top,
                Width = 220,
                Height = 25,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = textMainColor
            };
        }

        private Button CreatePrimaryButton(string text, int left, int top, int width, int height)
        {
            Button btn = new Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = width,
                Height = height,
                FlatStyle = FlatStyle.Flat,
                BackColor = accentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(214, 110, 18);
            btn.MouseLeave += (s, e) => btn.BackColor = accentColor;

            return btn;
        }

        private Button CreateOutlineButton(string text, int left, int top, int width, int height)
        {
            Button btn = new Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = width,
                Height = height,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(33, 37, 48),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderColor = Color.FromArgb(120, 130, 150);
            btn.FlatAppearance.BorderSize = 1;

            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(45, 50, 63);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(33, 37, 48);

            return btn;
        }

        private void LoadForm(Form form)
        {
            contentPanel.Controls.Clear();

            titleLabel.Text = form.Text;
            subtitleLabel.Text = "Работна секция";

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            contentPanel.Controls.Add(form);
            form.Show();
        }
    }
}