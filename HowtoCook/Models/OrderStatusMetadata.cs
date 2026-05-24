namespace HowtoCook.Models
{
    public static class OrderStatusMetadata
    {
        private static readonly OrderStatusOptionViewModel[] Options =
        [
            new() { Value = OrderStatus.Pending, Label = "待处理", BadgeClass = "order-status-pending" },
            new() { Value = OrderStatus.Preparing, Label = "制作中", BadgeClass = "order-status-preparing" },
            new() { Value = OrderStatus.Completed, Label = "已完成", BadgeClass = "order-status-completed" },
            new() { Value = OrderStatus.Cancelled, Label = "已取消", BadgeClass = "order-status-cancelled" }
        ];

        public static IReadOnlyList<OrderStatusOptionViewModel> GetAll()
        {
            return Options;
        }

        public static OrderStatusOptionViewModel Get(OrderStatus status)
        {
            return Options.First(x => x.Value == status);
        }
    }
}
