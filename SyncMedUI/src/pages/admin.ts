import * as MED from "../api/medicine";
import { createAdmin } from "../api/admin";

export async function renderAdmin(container: HTMLElement) {
  container.innerHTML = `
    <h2>Admin Panel</h2>

    <h3>Add Medicine</h3>
    <input id="name" placeholder="Name">
    <input id="price" placeholder="Price">
    <input id="qty" placeholder="Quantity">
    <button id="addBtn">Add Medicine</button>

    <h3>Create Admin</h3>
    <input id="aUser" placeholder="Username">
    <input id="aEmail" placeholder="Email">
    <input id="aPass" placeholder="Password">
    <button id="createBtn">Create</button>

    <h3>Expired Medicines</h3>
    <button id="expBtn">Load</button>
    <div id="expList"></div>
  `;

  setTimeout(() => {

    const addBtn = document.getElementById("addBtn");
    const createBtn = document.getElementById("createBtn");
    const expBtn = document.getElementById("expBtn");

    if (!addBtn || !createBtn || !expBtn) {
      console.error("Buttons not found ❌");
      return;
    }
    addBtn.addEventListener("click", async () => {
      console.log("Add clicked ✅");

      await MED.addMedicine({
        name: (document.getElementById("name") as HTMLInputElement).value,
        unitPrice: Number((document.getElementById("price") as HTMLInputElement).value),
        quantityAvailable: Number((document.getElementById("qty") as HTMLInputElement).value),
        expiryDate: new Date(Date.now() + 1000 * 60 * 60 * 24 * 365),
        photo: "",
        isActive: true
      });

      alert("Medicine added ✅");
    });

    createBtn.addEventListener("click", async () => {
      console.log("Create admin clicked ✅");

      await createAdmin({
        username: (document.getElementById("aUser") as HTMLInputElement).value,
        email: (document.getElementById("aEmail") as HTMLInputElement).value,
        password: (document.getElementById("aPass") as HTMLInputElement).value,
        dob: new Date("2000-01-01")
      });

      alert("Admin created ✅");
    });

    expBtn.addEventListener("click", async () => {
      const data = await MED.getExpiredMedicines();

      document.getElementById("expList")!.innerText =
        JSON.stringify(data, null, 2);
    });

  }, 0);
}
