import { useEffect, useState } from "react";
import type { OrderVm } from "../state/ordersStore";
import { loadOrders } from "../state/ordersStore";

export function OrdersPage() {
  const [orders, setOrders] = useState<OrderVm[]>([]);

  useEffect(() => {
    loadOrders().then(setOrders);
  }, []);

  return (
    <main>
      <h1>Orders</h1>
      <ul>
        {orders.map((order) => (
          <li key={order.id}>
            {order.customer}: {order.total}
          </li>
        ))}
      </ul>
    </main>
  );
}
