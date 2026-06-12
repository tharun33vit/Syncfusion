const BASE = "http://localhost:5004/api";

export async function placeOrder() {
  return fetch(`${BASE}/Order/place`, {
    method: "POST",
    credentials: "include"
  });
}

export async function getOrders() {
  const res = await fetch(`${BASE}/Order`, {
    credentials: "include"
  });

  return res.json();
}

export async function cancelOrder(orderId: number) {
  return fetch(`${BASE}/Order/${orderId}`, {
    method: "DELETE",
    credentials: "include"
  });
}

export async function getAllOrders() {
  const res = await fetch("http://localhost:5004/api/Order/all", {
    credentials: "include"
  });

  return res.json();
}