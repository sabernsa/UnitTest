namespace SuperMarket.Products
{
    public abstract class Product
    {
        public  int _quantity;
        public double Price;
        public int Quantity
        {
            get
            {
                CheckQuantity();
                return _quantity;
            }
            set { _quantity = value; }
        }

        public abstract void CheckQuantity();
    }
}
