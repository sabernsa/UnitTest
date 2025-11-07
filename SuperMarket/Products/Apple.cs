using SuperMarket.Products;

namespace SuperMarket
{
    public class Apple : Product
    {
        public Apple()
        {
            this._quantity = 50;
            this.Price = 50;

        }

        public override void CheckQuantity()
        {
            if (_quantity == 0) throw new Exception("No more appels are availables!!!");
        }
    }
}