using System;
using System.Windows.Forms;
using RestaurantOrderSystem.Services;
using RestaurantOrderSystem.Data;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.Forms
{
    public class OrdersForm : Form
    {
        private OrderService service = new OrderService();

        private ListBox dishesList;
        private ListBox orderList;
        private Label totalLabel;
        private Label currentOrderLabel;
        private NumericUpDown tableInput;

        private int currentOrderId = 0;

        public OrdersForm()
        {
            InitUI();
        }

        private void InitUI()
        {
            this.Text = "Поръчки";
            this.Width = 800;
            this.Height = 500;

            Label tableLabel = new Label
            {
                Text = "Маса:",
                Top = 20,
                Left = 20,
                Width = 50
            };

            tableInput = new NumericUpDown
            {
                Top = 18,
                Left = 80,
                Width = 80,
                Minimum = 1,
                Maximum = 50,
                Value = 1
            };

            Button createBtn = new Button
            {
                Text = "Нова поръчка",
                Top = 16,
                Left = 180,
                Width = 120
            };

            createBtn.Click += (s, e) =>
            {
                var order = service.CreateOrder((int)tableInput.Value);
                currentOrderId = order.Id;
                currentOrderLabel.Text = $"Текуща поръчка: #{order.Id} | Маса: {order.TableNumber}";
                RefreshOrder();
            };

            Label menuLabel = new Label
            {
                Text = "Меню",
                Top = 60,
                Left = 20,
                Width = 100
            };

            Label orderLabel = new Label
            {
                Text = "Поръчка",
                Top = 60,
                Left = 320,
                Width = 100
            };

            dishesList = new ListBox
            {
                Top = 90,
                Left = 20,
                Width = 250,
                Height = 250
            };

            orderList = new ListBox
            {
                Top = 90,
                Left = 320,
                Width = 250,
                Height = 250
            };

            Button addBtn = new Button
            {
                Text = "Добави >",
                Top = 360,
                Left = 20,
                Width = 100
            };

            addBtn.Click += (s, e) =>
            {
                if (currentOrderId == 0)
                {
                    MessageBox.Show("Първо създай поръчка.");
                    return;
                }

                if (dishesList.SelectedItem == null)
                {
                    MessageBox.Show("Избери ястие от менюто.");
                    return;
                }

                Dish dish = (Dish)dishesList.SelectedItem;
                service.AddDish(currentOrderId, dish);
                RefreshOrder();
            };

            Button removeBtn = new Button
            {
                Text = "< Премахни",
                Top = 360,
                Left = 320,
                Width = 100
            };

            removeBtn.Click += (s, e) =>
            {
                if (currentOrderId == 0)
                {
                    MessageBox.Show("Няма активна поръчка.");
                    return;
                }

                if (orderList.SelectedIndex == -1)
                {
                    MessageBox.Show("Избери ред от поръчката.");
                    return;
                }

                var order = AppData.Orders.Find(o => o.Id == currentOrderId);
                if (order == null) return;

                order.Items.RemoveAt(orderList.SelectedIndex);
                RefreshOrder();
            };

            currentOrderLabel = new Label
            {
                Text = "Текуща поръчка: няма",
                Top = 400,
                Left = 20,
                Width = 300
            };

            totalLabel = new Label
            {
                Text = "Общо: 0.00 лв.",
                Top = 400,
                Left = 320,
                Width = 200
            };

            this.Controls.Add(tableLabel);
            this.Controls.Add(tableInput);
            this.Controls.Add(createBtn);
            this.Controls.Add(menuLabel);
            this.Controls.Add(orderLabel);
            this.Controls.Add(dishesList);
            this.Controls.Add(orderList);
            this.Controls.Add(addBtn);
            this.Controls.Add(removeBtn);
            this.Controls.Add(currentOrderLabel);
            this.Controls.Add(totalLabel);

            RefreshMenu();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            RefreshMenu();
        }

        private void RefreshMenu()
        {
            dishesList.Items.Clear();

            foreach (var d in AppData.Dishes)
                dishesList.Items.Add(d);
        }

        private void RefreshOrder()
        {
            var order = AppData.Orders.Find(o => o.Id == currentOrderId);
            if (order == null)
            {
                orderList.Items.Clear();
                totalLabel.Text = "Общо: 0.00 лв.";
                return;
            }

            orderList.Items.Clear();

            foreach (var i in order.Items)
                orderList.Items.Add($"{i.Dish.Name} x{i.Quantity} = {i.Total:F2} лв.");

            totalLabel.Text = $"Общо: {order.TotalAmount:F2} лв.";
        }
    }
}