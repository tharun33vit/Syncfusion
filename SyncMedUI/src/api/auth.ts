const BASE = "http://localhost:5004/api";

export async function login(email: string, password: string): Promise<boolean> {
  try {
    const res = await fetch("http://localhost:5004/api/Auth/login", {
      method: "POST",
      credentials: "include", 
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({ email, password })
    });

    if (!res.ok) {
      alert("Login failed ❌");
      return false;
    }

    console.log("Login success ✅");

    return true;
  } catch (err) {
    console.error(err);
    return false;
  }
}


export async function getMe() {
  try {
    const res = await fetch(`${BASE}/Auth/me`, {
      credentials: "include"
    });

    if (!res.ok) return { success: false };

    return await res.json(); 
  } catch {
    return { success: false };
  }
}

export async function logout() {
  await fetch(`${BASE}/Auth/logout`, {
    method: "POST",
    credentials: "include"
  });
}