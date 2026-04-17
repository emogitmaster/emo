using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RestaurantOrderSystem.Models;
using RestaurantOrderSystem.Data;
using System.IO;

namespace RestaurantOrderSystem.Forms
{
    public class MenuForm : Form
    {
        private FlowLayoutPanel categoryPanel;
        private FlowLayoutPanel dishesPanel;
        private Panel cartPanel;
        private ListBox cartListBox;
        private Label totalLabel;
        private string selectedCategory = "Всички";

        private List<CartItem> cartItems = new List<CartItem>();

        public MenuForm()
        {
            InitUI();
            LoadSampleDishes();
            RenderCategories();
            RenderDishes();
            RefreshCart();
        }

        private void InitUI()
        {
            this.Text = "Меню";
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10F);

            Label titleLabel = new Label
            {
                Text = "Меню на ресторанта",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 40, 50),
                AutoSize = true,
                Left = 20,
                Top = 20
            };

            Label subtitleLabel = new Label
            {
                Text = "Избери категория и добавяй ястия в количката",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(110, 115, 125),
                AutoSize = true,
                Left = 22,
                Top = 55
            };

            categoryPanel = new FlowLayoutPanel
            {
                Left = 20,
                Top = 90,
                Width = 720,
                Height = 55,
                AutoScroll = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent
            };

            dishesPanel = new FlowLayoutPanel
            {
                Left = 20,
                Top = 160,
                Width = 760,
                Height = 460,
                AutoScroll = true,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            cartPanel = new Panel
            {
                Left = 800,
                Top = 20,
                Width = 320,
                Height = 600,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label cartTitle = new Label
            {
                Text = "Количка",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 40, 50),
                AutoSize = true,
                Left = 20,
                Top = 20
            };

            cartListBox = new ListBox
            {
                Left = 20,
                Top = 60,
                Width = 275,
                Height = 360,
                Font = new Font("Segoe UI", 10F)
            };

            Button removeBtn = new Button
            {
                Text = "Премахни избрания продукт",
                Left = 20,
                Top = 440,
                Width = 275,
                Height = 38,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            removeBtn.FlatAppearance.BorderSize = 0;
            removeBtn.Click += RemoveSelectedCartItem;

            totalLabel = new Label
            {
                Text = "Общо: 0.00 лв.",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 40, 50),
                AutoSize = true,
                Left = 20,
                Top = 500
            };

            Button clearBtn = new Button
            {
                Text = "Изчисти количката",
                Left = 20,
                Top = 540,
                Width = 275,
                Height = 38,
                BackColor = Color.FromArgb(55, 90, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            clearBtn.FlatAppearance.BorderSize = 0;
            clearBtn.Click += (s, e) =>
            {
                cartItems.Clear();
                RefreshCart();
            };

            cartPanel.Controls.Add(cartTitle);
            cartPanel.Controls.Add(cartListBox);
            cartPanel.Controls.Add(removeBtn);
            cartPanel.Controls.Add(totalLabel);
            cartPanel.Controls.Add(clearBtn);

            this.Controls.Add(titleLabel);
            this.Controls.Add(subtitleLabel);
            this.Controls.Add(categoryPanel);
            this.Controls.Add(dishesPanel);
            this.Controls.Add(cartPanel);
        }

        private void LoadSampleDishes()
        {
            if (AppData.Dishes.Count > 0) return;

            AppData.Dishes.Add(new Dish
            {
                Id = 1,
                Name = "Шопска салата",
                Category = "Салати",
                Price = 8.90m,
                Description = "Домати, краставици, сирене, лук и маслини",
                ImagePath = "Assets\\Images\\dishes\\shopska_salad.png"
            }) ;

            AppData.Dishes.Add(new Dish
            {
                Id = 2,
                Name = "Цезар салата",
                Category = "Салати",
                Price = 11.50m,
                Description = "Айсберг, пиле, пармезан, крутони и дресинг"
            });

            AppData.Dishes.Add(new Dish
            {
                Id = 3,
                Name = "Пилешка пържола",
                Category = "Основни",
                Price = 14.90m,
                Description = "Сочно пилешко филе с гарнитура"
            });

            AppData.Dishes.Add(new Dish
            {
                Id = 4,
                Name = "Свински ребра",
                Category = "Основни",
                Price = 18.90m,
                Description = "Печени ребра с BBQ сос и картофи"
            });

            AppData.Dishes.Add(new Dish
            {
                Id = 5,
                Name = "Чийзкейк",
                Category = "Десерти",
                Price = 6.50m,
                Description = "Кремообразен десерт с бисквитена основа"
            });

            AppData.Dishes.Add(new Dish
            {
                Id = 6,
                Name = "Тирамису",
                Category = "Десерти",
                Price = 6.90m,
                Description = "Италиански десерт с маскарпоне и кафе"
            });

            AppData.Dishes.Add(new Dish
            {
                Id = 7,
                Name = "Хумус",
                Category = "Разядки",
                Price = 7.20m,
                Description = "Нахут, тахан, зехтин и подправки"
            });

            AppData.Dishes.Add(new Dish
            {
                Id = 8,
                Name = "Разядка с печени чушки",
                Category = "Разядки",
                Price = 7.80m,
                Description = "Печени чушки, сирене, чесън и орехи"
            });

            AppData.Dishes.Add(new Dish
            {
                Id = 9,
                Name = "Лимонада",
                Category = "Напитки",
                Price = 4.50m,
                Description = "Домашна лимонада с лимон и мента"
            });

            AppData.Dishes.Add(new Dish
            {
                Id = 10,
                Name = "Минерална вода",
                Category = "Напитки",
                Price = 2.20m,
                Description = "500 мл минерална вода"
            });
        }

        private void RenderCategories()
        {
            categoryPanel.Controls.Clear();

            List<string> categories = AppData.Dishes
                .Select(d => d.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            categories.Insert(0, "Всички");

            foreach (string category in categories)
            {
                Button btn = new Button
                {
                    Text = category,
                    Width = 120,
                    Height = 38,
                    Margin = new Padding(0, 0, 10, 0),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    BackColor = category == selectedCategory
                        ? Color.FromArgb(55, 90, 160)
                        : Color.White,
                    ForeColor = category == selectedCategory
                        ? Color.White
                        : Color.FromArgb(35, 40, 50)
                };

                btn.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 225);
                btn.Click += (s, e) =>
                {
                    selectedCategory = category;
                    RenderCategories();
                    RenderDishes();
                };

                categoryPanel.Controls.Add(btn);
            }
        }

        private void RenderDishes()
        {
            dishesPanel.Controls.Clear();

            List<Dish> filtered = selectedCategory == "Всички"
                ? AppData.Dishes
                : AppData.Dishes.Where(d => d.Category == selectedCategory).ToList();

            foreach (Dish dish in filtered)
            {
                dishesPanel.Controls.Add(CreateDishCard(dish));
            }
        }

        private Panel CreateDishCard(Dish dish)
        {
            Panel card = new Panel
            {
                Width = 230,
                Height = 280,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 18, 18),
                BorderStyle = BorderStyle.FixedSingle
            };

            PictureBox dishPicture = new PictureBox
            {
                Left = 15,
                Top = 15,
                Width = 198,
                Height = 90,
                BackColor = Color.FromArgb(225, 230, 238),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            if (!string.IsNullOrWhiteSpace(dish.ImagePath))
            {
                string fullImagePath = Path.Combine(Application.StartupPath, dish.ImagePath);

                if (File.Exists(fullImagePath))
                {
                    dishPicture.Image = Image.FromFile(fullImagePath);
                }
            }

            Label nameLabel = new Label
            {
                Text = dish.Name,
                Left = 15,
                Top = 118,
                Width = 190,
                Height = 25,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 40, 50)
            };

            Label priceLabel = new Label
            {
                Text = $"{dish.Price:F2} лв.",
                Left = 15,
                Top = 148,
                Width = 100,
                Height = 22,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 90, 160)
            };

            Label descLabel = new Label
            {
                Text = dish.Description,
                Left = 15,
                Top = 178,
                Width = 190,
                Height = 40,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 105, 115)
            };

            Button addBtn = new Button
            {
                Text = "Добави в количка",
                Left = 15,
                Top = 228,
                Width = 190,
                Height = 34,
                BackColor = Color.FromArgb(55, 90, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            addBtn.FlatAppearance.BorderSize = 0;
            addBtn.Click += (s, e) => AddToCart(dish);

            card.Controls.Add(dishPicture);
            card.Controls.Add(nameLabel);
            card.Controls.Add(priceLabel);
            card.Controls.Add(descLabel);
            card.Controls.Add(addBtn);

            return card;
        }

        private void AddToCart(Dish dish)
        {
            CartItem existing = cartItems.FirstOrDefault(c => c.Dish.Id == dish.Id);

            if (existing != null)
                existing.Quantity++;
            else
                cartItems.Add(new CartItem { Dish = dish, Quantity = 1 });

            RefreshCart();
        }

        private void RemoveSelectedCartItem(object sender, EventArgs e)
        {
            if (cartListBox.SelectedItem == null) return;

            CartItem selected = (CartItem)cartListBox.SelectedItem;

            if (selected.Quantity > 1)
                selected.Quantity--;
            else
                cartItems.Remove(selected);

            RefreshCart();
        }

        private void RefreshCart()
        {
            cartListBox.Items.Clear();

            foreach (CartItem item in cartItems)
                cartListBox.Items.Add(item);

            decimal total = cartItems.Sum(x => x.Dish.Price * x.Quantity);
            totalLabel.Text = $"Общо: {total:F2} лв.";
        }

        private class CartItem
        {
            public Dish Dish { get; set; }
            public int Quantity { get; set; }

            public override string ToString()
            {
                decimal total = Dish.Price * Quantity;
                return $"{Dish.Name} x{Quantity} - {total:F2} лв.";
            }
        }
    }
}