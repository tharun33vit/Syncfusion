const BASE = "http://localhost:5004/api";

export async function addToCart(medicineId: number, quantity: number) {
  return fetch(`${BASE}/Cart/add?medicineId=${medicineId}&quantity=${quantity}`, {
    method: "POST",
    credentials: "include"
  });
}

export async function getCart() {
  const res = await fetch(`${BASE}/Cart`, {
    credentials: "include"
  });

  return res.json();
}

export async function updateCart(cartId: number, quantity: number) {
  return fetch(`${BASE}/Cart?cartId=${cartId}&quantity=${quantity}`, {
    method: "PUT",
    credentials: "include"
  });
}

export async function removeCart(cartId: number) {
  return fetch(`${BASE}/Cart/${cartId}`, {
    method: "DELETE",
    credentials: "include"
  });
}

export async function clearCart() {
  return fetch(`${BASE}/Cart/clear`, {
    method: "DELETE",
    credentials: "include"
  });
}