import { getMe } from "../api/auth";

export async function renderHome(container: HTMLElement) {
  const user = await getMe();

  container.innerHTML = `
    <div class="home-container">

      <h1>Welcome ${user.name}</h1>
      <p class="role">Role: ${user.role}</p>

      <img 
        src="https://static.vecteezy.com/system/resources/previews/025/515/181/original/pharmacy-shop-with-customers-pharmacist-consulting-patient-people-buying-drugs-drugstore-with-medicine-on-shelves-illustration-vector.jpg" 
        alt="Pharmacy"
        class="home-img"
      />

      <p class="tagline">
        Manage medicines, orders and health efficiently with SyncMed 
      </p>

    </div>
  `;
}