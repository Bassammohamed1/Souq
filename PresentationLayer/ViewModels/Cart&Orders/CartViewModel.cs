using X.PagedList;

namespace DomainLayer.Models.Cart_Orders
{
    public class CartViewModel
    {
        public IPagedList<RepositoryCartVM> Carts { get; set; }
        public double TotalPrice { get; set; }
        public double OldPrice { get; set; }
    }
}