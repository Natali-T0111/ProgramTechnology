using Domain;
using Domain.Enums;
using ValueObjects;
using ValueObjects.Exceptions;
using Domain.Exceptions;

namespace DomainApp
{
    // консольное демо доменного слоя сервиса заказа кофе
    class Program
    {
        static void Main(string[] args)
        {
            // без этого кириллица в консоли Windows выводится неправильно
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Демонстрация доменного слоя сервиса заказа кофе");
            Console.WriteLine();

            Product[] menu = ShowMenu();
            Order order = CreateOrder(menu);
            CalculateCost(order);
            MoveStatuses(order);
            CheckInvariants();
        }

        // бариста формирует меню
        private static Product[] ShowMenu()
        {
            Console.WriteLine("Меню:");

            Product latte = new Product(new ProductName("Латте"), new Price(250), ProductCategory.Coffee);
            Product cappuccino = new Product(new ProductName("Капучино"), new Price(230), ProductCategory.Coffee);
            Product espresso = new Product(new ProductName("Эспрессо"), new Price(150), ProductCategory.Coffee);
            Product cheesecake = new Product(new ProductName("Чизкейк"), new Price(320), ProductCategory.Dessert);

            PrintProduct(latte);
            PrintProduct(cappuccino);
            PrintProduct(espresso);
            PrintProduct(cheesecake);

            Console.WriteLine();

            // 0 - Латте, 1 - Капучино, 2 - Эспрессо, 3 - Чизкейк
            Product[] menu = new Product[] { latte, cappuccino, espresso, cheesecake };
            return menu;
        }

        // одна строка меню
        private static void PrintProduct(Product product)
        {
            Console.WriteLine(product.Name.Value + " (" + product.Category + ") - " + product.Price.Value + " руб.");
        }

        // клиент оформляет заказ
        private static Order CreateOrder(Product[] menu)
        {
            Order order = new Order(new OrderNumber("ORD-1001"), new CustomerName("Иванов Иван"));
            Console.WriteLine("Заказ " + order.Number.Value + ", клиент " + order.Customer.Value);

            order.AddItem(menu[0], new Quantity(2), CoffeeSize.Large);
            Console.WriteLine("Добавлено: Латте, размер " + CoffeeSize.Large + ", количество 2");

            order.AddItem(menu[1], new Quantity(1), CoffeeSize.Medium);
            Console.WriteLine("Добавлено: Капучино, размер " + CoffeeSize.Medium + ", количество 1");

            order.AddItem(menu[3], new Quantity(1), CoffeeSize.Small);
            Console.WriteLine("Добавлено: Чизкейк, размер " + CoffeeSize.Small + ", количество 1");

            Console.WriteLine();
            return order;
        }

        // расчёт стоимости заказа
        private static void CalculateCost(Order order)
        {
            Console.WriteLine("Стоимость позиций:");

            foreach (OrderItem item in order.Items)
            {
                Console.WriteLine(item.Product.Name.Value + ", размер " + item.Size + ", количество " + item.Quantity.Value + " - " + item.CalculateSubtotal().Value + " руб.");
            }

            Console.WriteLine("Итого к оплате: " + order.CalculateTotal().Value + " руб.");
            Console.WriteLine();
        }

        // движение заказа по статусам
        private static void MoveStatuses(Order order)
        {
            order.Pay();
            Console.WriteLine("Заказ оплачен, статус: " + order.Status);

            order.StartPreparing();
            Console.WriteLine("Заказ готовится, статус: " + order.Status);

            order.MarkReady();
            Console.WriteLine("Заказ готов, статус: " + order.Status);

            order.Complete();
            Console.WriteLine("Заказ выдан, статус: " + order.Status);

            Console.WriteLine();
        }

        // проверка бизнес-правил: каждое нарушение должно быть отклонено исключением
        private static void CheckInvariants()
        {
            Console.WriteLine("Проверка бизнес-правил:");

            int passed = 0;

            // 1. нулевое количество
            try
            {
                Quantity q = new Quantity(0);
            }
            catch (QuantityRangeException ex)
            {
                Console.WriteLine("Нулевое количество - " + ex.GetType().Name);
                passed++;
            }

            // 2. количество больше максимума
            try
            {
                Quantity q = new Quantity(100);
            }
            catch (QuantityRangeException ex)
            {
                Console.WriteLine("Количество больше максимума - " + ex.GetType().Name);
                passed++;
            }

            // 3. нулевая цена товара
            try
            {
                Price p = new Price(0);
            }
            catch (PriceMustBePositiveException ex)
            {
                Console.WriteLine("Нулевая цена товара - " + ex.GetType().Name);
                passed++;
            }

            // 4. отрицательная денежная сумма
            try
            {
                Money m = new Money(-1);
            }
            catch (NegativeAmountException ex)
            {
                Console.WriteLine("Отрицательная сумма - " + ex.GetType().Name);
                passed++;
            }

            // 5. пустое имя клиента
            try
            {
                CustomerName c = new CustomerName(" ");
            }
            catch (EmptyTextException ex)
            {
                Console.WriteLine("Пустое имя клиента - " + ex.GetType().Name);
                passed++;
            }

            // 6. слишком короткий номер заказа
            try
            {
                OrderNumber n = new OrderNumber("12");
            }
            catch (TextLengthException ex)
            {
                Console.WriteLine("Слишком короткий номер заказа - " + ex.GetType().Name);
                passed++;
            }

            // 7. слишком длинное название товара
            try
            {
                ProductName pn = new ProductName(new string('x', 101));
            }
            catch (TextLengthException ex)
            {
                Console.WriteLine("Слишком длинное название товара - " + ex.GetType().Name);
                passed++;
            }

            // 8. оплата пустого заказа
            try
            {
                Order empty = new Order(new OrderNumber("ORD-2002"), new CustomerName("Петров"));
                empty.Pay();
            }
            catch (EmptyOrderException ex)
            {
                Console.WriteLine("Оплата пустого заказа - " + ex.GetType().Name);
                passed++;
            }

            // 9. добавление позиции в уже оплаченный заказ
            try
            {
                Product coffee = new Product(new ProductName("Американо"), new Price(180), ProductCategory.Coffee);
                Order paid = new Order(new OrderNumber("ORD-3003"), new CustomerName("Сидоров"));
                paid.AddItem(coffee, new Quantity(1), CoffeeSize.Medium);
                paid.Pay();
                paid.AddItem(coffee, new Quantity(1), CoffeeSize.Small);
            }
            catch (OrderNotEditableException ex)
            {
                Console.WriteLine("Добавление позиции в оплаченный заказ - " + ex.GetType().Name);
                passed++;
            }

            // 10. выдача заказа без оплаты
            try
            {
                Product coffee = new Product(new ProductName("Раф"), new Price(260), ProductCategory.Coffee);
                Order fresh = new Order(new OrderNumber("ORD-4004"), new CustomerName("Кузнецов"));
                fresh.AddItem(coffee, new Quantity(1), CoffeeSize.Large);
                fresh.Complete();
            }
            catch (InvalidOrderStatusException ex)
            {
                Console.WriteLine("Выдача заказа без оплаты - " + ex.GetType().Name);
                passed++;
            }

            Console.WriteLine();
            Console.WriteLine("Проверено правил: " + passed + " из 10");
        }
    }
}
