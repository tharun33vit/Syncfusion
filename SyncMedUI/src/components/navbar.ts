import { getMe, logout } from "../api/auth";
import { renderHome } from "../pages/home";
import { renderMedicines } from "../pages/medicines";
import { renderCart } from "../pages/cart";
import { renderOrders } from "../pages/orders";
import { renderWallet } from "../pages/wallet";
import { renderAdmin } from "../pages/admin";

export async function renderNavbar(container: HTMLElement, rerender: () => void) {
  const user = await getMe();

  const nav = document.createElement("div");
  nav.className = "navbar";

  const adminBtn = user.role === "Admin"
    ? `<button data-page="admin">Admin</button>`
    : "";

  nav.innerHTML = `
    <div class="nav-left">
      <span class="logo">SyncMed</span>
    </div>

    <div class="nav-center">
      <button data-page="home">Home</button>
      <button data-page="med">Medicines</button>
      <button data-page="cart">Cart</button>
      <button data-page="orders">Orders</button>
      <button data-page="wallet">Wallet</button>
      ${adminBtn}
    </div>

    <div class="nav-right">
      <span class="user">${user.name}</span>
      <button id="logout" class="btn btn-danger">Logout</button>
    </div>
  `;

  nav.querySelectorAll("button[data-page]").forEach(btn => {
    btn.addEventListener("click", () => {
      nav.querySelectorAll("button").forEach(b => b.classList.remove("active"));
      btn.classList.add("active");

      const page = btn.getAttribute("data-page")!;
      renderPage(container, page);
    });
  });


  (nav.querySelector("#logout") as HTMLButtonElement).onclick = async () => {
    await logout();
    rerender();
  };

  container.appendChild(nav);
}

export function renderPage(container: HTMLElement, page: string) {
  const content = document.createElement("div");
  content.className = "page";

  switch (page) {
    case "home":
      renderHome(content);
      break;
    case "med":
      renderMedicines(content);
      break;
    case "cart":
      renderCart(content);
      break;
    case "orders":
      renderOrders(content);
      break;
    case "wallet":
      renderWallet(content);
      break;
    case "admin":
      renderAdmin(content);
      break;
    default:
      content.innerHTML = "<h2>Page not found</h2>";
  }

  container.querySelector(".page")?.remove();
  container.appendChild(content);
}
