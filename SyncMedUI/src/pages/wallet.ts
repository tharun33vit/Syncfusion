import { recharge } from "../api/user";
import { getMe } from "../api/auth";

export async function renderWallet(container: HTMLElement) {
  const user = await getMe();

  container.innerHTML = `
    <h2>Wallet</h2>
    <p>User: ${user.name}</p>

    <input id="amt" placeholder="Enter amount">
    <button id="btn" class="btn btn-success">Recharge</button>
  `;
  setTimeout(() => {
    const btn = document.getElementById("btn");

    if (!btn) {
      console.error("Recharge button not found ❌");
      return;
    }

    btn.addEventListener("click", async () => {
      console.log("Recharge clicked ✅");

      const amt = Number(
        (document.getElementById("amt") as HTMLInputElement).value
      );

      if (!amt || amt <= 0) {
        alert("Enter valid amount");
        return;
      }

      await recharge(amt);

      alert("Recharge successful ✅");
      location.reload();
    });

  }, 0);
}