const BASE = "http://localhost:5004/api";

export async function getMedicines() {
  const res = await fetch(`${BASE}/Medicine`, {
    credentials: "include"
  });

  const json = await res.json();
  return json.data;
}

export async function getMedicineById(id: number) {
  const res = await fetch(`${BASE}/Medicine/${id}`, {
    credentials: "include"
  });

  return res.json();
}

export async function addMedicine(data: any) {
  return fetch(`${BASE}/Medicine`, {
    method: "POST",
    credentials: "include",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data)
  });
}

export async function updateMedicine(id: number, data: any) {
  return fetch(`${BASE}/Medicine/${id}`, {
    method: "PUT",
    credentials: "include",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data)
  });
}

export async function deleteMedicine(id: number) {
  return fetch(`${BASE}/Medicine/${id}`, {
    method: "DELETE",
    credentials: "include"
  });
}

export async function getExpiredMedicines() {
  const res = await fetch(`${BASE}/Medicine/expired`, {
    credentials: "include"
  });

  const json = await res.json();
  return json.data;
}