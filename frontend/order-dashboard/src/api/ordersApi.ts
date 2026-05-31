export type OrderVm = {
  id: number;
  customer: string;
  total: number;
};

export async function fetchOrders(): Promise<OrderVm[]> {
  const response = await fetch("/api/orders");

  if (!response.ok) {
    throw new Error("Unable to load orders");
  }

  return (await response.json()) as OrderVm[];
}
