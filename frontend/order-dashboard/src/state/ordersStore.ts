import { fetchOrders } from "../api/ordersApi";

export async function loadOrders() {
  return fetchOrders();
}
