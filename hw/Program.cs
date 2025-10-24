namespace hw
{
    class Product
    {
        public string Name;
        public double Price;
        public int Count;

        public Product(string name, double price, int count)
        {
            if (name == "" || price <= 0)
            {
                Console.WriteLine("ad boş ola bilmez və qiymet 0-dan böyük olmalıdır");
                Environment.Exit(0);
            }

            Name = name;
            Price = price;
            Count = count;
        }

        public string Detail()
        {
            return "Ad: " + Name + ", Qiymet: " + Price + " AZN, Say: " + Count;
        }

        public double Discount(int percent)
        {
            return Price - (Price * percent / 100);
        }
    }
}