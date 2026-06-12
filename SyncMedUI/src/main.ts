import "./style.css";
import { getMe } from "./api/auth";
import { renderAuth } from "./pages/auth";
import { renderNavbar, renderPage } from "./components/navbar";

const app = document.getElementById("app")!;

async function renderApp() {
  app.innerHTML = "";

  const user = await getMe();

  if (!user.success) {
    renderAuth(app, renderApp);
  } else {
    await renderNavbar(app, renderApp);
    renderPage(app, "home");
  }
}

renderApp();
