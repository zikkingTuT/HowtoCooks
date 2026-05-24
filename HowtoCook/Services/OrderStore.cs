using HowtoCook.Models;

namespace HowtoCook.Services
{
    public class OrderStore : IOrderStore
    {
        private readonly object _syncRoot = new();
        private readonly List<Order> _orders = [];
        private int _nextId = 1;

        public IReadOnlyList<Order> GetAll()
        {
            lock (_syncRoot)
            {
                return _orders
                    .Select(x => x.Clone())
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList();
            }
        }

        public Order? GetById(int id)
        {
            lock (_syncRoot)
            {
                return _orders.FirstOrDefault(x => x.Id == id)?.Clone();
            }
        }

        public Order Add(Order order)
        {
            lock (_syncRoot)
            {
                var copy = order.Clone();
                copy.Id = _nextId++;
                copy.CreatedAt = copy.CreatedAt == default ? DateTime.Now : copy.CreatedAt;
                _orders.Add(copy);
                return copy.Clone();
            }
        }

        public bool UpdateStatus(int id, OrderStatus status)
        {
            lock (_syncRoot)
            {
                var existing = _orders.FirstOrDefault(x => x.Id == id);
                if (existing is null)
                {
                    return false;
                }

                existing.Status = status;
                return true;
            }
        }
    }
}
