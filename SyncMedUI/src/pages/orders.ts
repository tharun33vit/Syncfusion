import { getOrders, getAllOrders, cancelOrder } from "../api/order";
import { getOrderItems } from "../api/orderItem";
import { getMe } from "../api/auth";

export async function renderOrders(container: HTMLElement) {
  const user = await getMe();

  let orders;

  if (user.role === "Admin") {
    orders = await getAllOrders();
  } else {
    orders = await getOrders();
  }

  container.innerHTML = "<h2>Orders</h2>";

  if (!orders || orders.length === 0) {
    container.innerHTML += "<p>No orders found</p>";
    return;
  }

  for (const o of orders) {
    const div = document.createElement("div");
    div.className = "card";

    div.innerHTML = `
      <h3>Order ${o.orderId}</h3>
      <p>Status: ${o.orderStatus}</p>
      <p>User ID: ${o.userId}</p>

      <button class="btn" onclick="loadItems(${o.orderId})">
        View Items
      </button>

      <button class="btn btn-danger" onclick="cancel(${o.orderId})">
        Cancel
      </button>

      <div id="items-${o.orderId}"></div>
    `;

    container.appendChild(div);
  }

  (window as any).loadItems = async (orderId: number) => {
    const items = await getOrderItems(orderId);

    const containerDiv = document.getElementById(`items-${orderId}`);

    if (!items || items.length === 0) {
      containerDiv!.innerHTML = "<p>No items found</p>";
      return;
    }

    containerDiv!.innerHTML = items.map((i: any) => `
      <div class="card" style="margin-left:20px;">
        <p>Medicine ID: ${i.medicineId}</p>
        <p>Quantity: ${i.purchaseQuantity}</p>
        <p>Price: ₹${i.price}</p>
      </div>
    `).join("");
  };

  (window as any).cancel = async (id: number) => {
    await cancelOrder(id);
    location.reload();
  };
}
