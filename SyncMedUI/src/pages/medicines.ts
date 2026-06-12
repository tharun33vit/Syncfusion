import * as API from "../api/medicine";
import * as Cart from "../api/cart";

export async function renderMedicines(container: HTMLElement) {
  container.innerHTML = "<h2>Medicines</h2>";

  const meds = await API.getMedicines();

  meds.forEach((m: any) => {
    const div = document.createElement("div");
    div.className = "card";

    div.innerHTML = `
      <h3>${m.name}</h3>
      <p>₹${m.unitPrice}</p>
      <p>Stock: ${m.quantityAvailable}</p>
      <button class="btn" onclick="add(${m.medicineId})">Add to Cart</button>
    `;

    container.appendChild(div);
  });

  (window as any).add = async (id: number) => {
    const q = Number(prompt("Enter quantity"));
    await Cart.addToCart(id, q);
    alert("Added ✅");
  };
}