const BASE = "http://localhost:5004/api";

export async function createAdmin(admin: {
    username: string;
    email: string;
    password: string;
    dob: Date;
}) {
    const response = await fetch(`${BASE}/admin/create`, {
        method: "POST",
        credentials: "include",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(admin)
    });
 
    return await response.json();
}
 