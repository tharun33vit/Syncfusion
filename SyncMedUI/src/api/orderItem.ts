const BASE = "http://localhost:5004/api";

export async function getOrderItems(orderId: number) {
  const res = await fetch(`${BASE}/OrderItem/${orderId}`, {
    credentials: "include"
  });

  return res.json();
}