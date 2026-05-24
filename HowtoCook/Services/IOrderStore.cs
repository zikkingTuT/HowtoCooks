using HowtoCook.Models;

namespace HowtoCook.Services
{
    public interface IOrderStore
    {
        IReadOnlyList<Order> GetAll();

        Order? GetById(int id);

        Order Add(Order order);

        bool UpdateStatus(int id, OrderStatus status);
    }
}
