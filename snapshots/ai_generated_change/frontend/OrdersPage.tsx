import { useEffect, useState } from "react";

type OrderVm = {
  id: number;
  customer: string;
  total: number;
};

export function OrdersPage() {
  const [orders, setOrders] = useState<OrderVm[]>([]);

  useEffect(() => {
    // AI-generated mistake: direct API access from UI component.
    fetch("/api/orders")
      .then((x) => x.json())
      .then(setOrders);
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
