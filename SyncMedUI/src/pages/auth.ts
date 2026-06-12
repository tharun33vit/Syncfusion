import { login } from "../api/auth";
import { signup } from "../api/user";

export function renderAuth(container: HTMLElement, reload: () => void) {
  container.innerHTML = `
    <div class="auth-box">
      <h2>Login</h2>
      <input id="email" placeholder="Email">
      <input id="password" type="password" placeholder="Password">
      <button id="login" class="btn">Login</button>

      <h2>Signup</h2>
      <input id="u" placeholder="Username">
      <input id="e" placeholder="Email">
      <input id="p" placeholder="Password">
      <button id="signup" class="btn btn-success">Signup</button>
    </div>
  `;

  document.getElementById("login")!.onclick = async () => {
    const email = (document.getElementById("email") as HTMLInputElement).value;
    const pass = (document.getElementById("password") as HTMLInputElement).value;

    if (await login(email, pass)) reload();
    else alert("Invalid login");
  };

  document.getElementById("signup")!.onclick = async () => {
    await signup({
      username: (document.getElementById("u") as HTMLInputElement).value,
      email: (document.getElementById("e") as HTMLInputElement).value,
      password: (document.getElementById("p") as HTMLInputElement).value,
      dob: "2000-01-01"
    });

    alert("Signup successful");
  };
}