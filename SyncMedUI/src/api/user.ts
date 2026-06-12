const BASE = "http://localhost:5004/api";

export async function signup(data: any) {
  return fetch(`${BASE}/User/signup`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data)
  });
}

export async function recharge(amount: number) {
  return fetch(`${BASE}/User/recharge?amount=${amount}`, {
    method: "POST",
    credentials: "include"
  });
}