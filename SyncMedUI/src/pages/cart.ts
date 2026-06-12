import * as API from "../api/cart";import { placeOrder } from "../api/order";

export async function renderCart(container: HTMLElement) {
  const cart = await API.getCart();

  container.innerHTML = "<h2>Your Cart</h2>";

  cart.forEach((c: any) => {
    const div = document.createElement("div");
    div.className = "card";

    div.innerHTML = `
      CartId: ${c.cartId} <br>
      Qty: ${c.quantity} <br>
      <button class="btn" onclick="update(${c.cartId})">Update</button>
      <button class="btn btn-danger" onclick="remove(${c.cartId})">Remove</button>
    `;

    container.appendChild(div);
  });

  container.innerHTML += `
    <button id="clear" class="btn btn-danger">Clear Cart</button>
    <button id="order" class="btn btn-success">Place Order</button>
  `;

  document.getElementById("clear")!.onclick = async () => {
    await API.clearCart();
    location.reload();
  };

  document.getElementById("order")!.onclick = async () => {
    await placeOrder();
    alert("Order placed ✅");
  };

  (window as any).update = async (id: number) => {
    const q = Number(prompt("New quantity"));
    await API.updateCart(id, q);
    location.reload();
  };

  (window as any).remove = async (id: number) => {
    await API.removeCart(id);
    location.reload();
  };
}

