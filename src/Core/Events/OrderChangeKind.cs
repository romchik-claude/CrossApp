namespace Core.Events;

// Вид зміни замовлення: що саме сталося.
public enum OrderChangeKind { OrderCreated, LineAdded, OrderConfirmed }
