using SuperMarket.Products;

namespace SuperMarket
{
    public class Tofu : Product
    {
        public Tofu()
        {
            _quantity = 25;
            Price = 75;
        }
        public override void CheckQuantity()
        {
            if (_quantity == 0) throw new Exception("No more Tofu are available!!!");
        }
    }
}