using SuperMarket.Products;

namespace SuperMarket
{
    public class Pasta : Product
    {
        public Pasta()
        {
            _quantity = 30;
            Price = 10;
        }
        public override void CheckQuantity()
        {
            if (_quantity == 0) throw new Exception("No more Pasta are available!!!");
        }
    }
}