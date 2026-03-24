/* ==================== api.js ==================== */
/* Xây dựng URL API dựa trên scheme hiện tại (http/https) và cổng tương ứng */
const API_URL = `${location.protocol}//${location.hostname}:${
  location.protocol === "https:" ? "5071" : "5070"
}/api`; // <-- tự động đúng cổng (5070 cho HTTP, 5071 cho HTTPS)

/* ----------------------------------------------------------------- */
function getToken() {
  return localStorage.getItem("token");
}

/* helper để tạo header Authorization */
function authHeader() {
  const token = getToken();
  return token ? { Authorization: "Bearer " + token } : {};
}

/* ----------------- Auth ----------------- */
async function register(username, password) {
  const res = await fetch(`${API_URL}/auth/register`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ username, password }),
  });
  return handleResponse(res);
}

async function login(username, password) {
  const res = await fetch(`${API_URL}/auth/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ username, password }),
  });
  const data = await handleResponse(res);
  // Lưu token vào localStorage
  localStorage.setItem("token", data.token);
  localStorage.setItem("username", data.username);
  localStorage.setItem("role", data.role);
  return data;
}

/* ----------------- Products ----------------- */
async function getProducts() {
  const res = await fetch(`${API_URL}/products`);
  return await handleResponse(res);
}

/* ----------------- Cart ----------------- */
async function getCart() {
  const res = await fetch(`${API_URL}/cart`, {
    headers: authHeader(),
  });
  return await handleResponse(res);
}

async function addToCart(productId, quantity = 1) {
  const res = await fetch(`${API_URL}/cart/add`, {
    method: "POST",
    headers: { ...authHeader(), "Content-Type": "application/json" },
    body: JSON.stringify({ productId, quantity }),
  });
  return await handleResponse(res);
}

/* ----------------- Orders ----------------- */
async function checkout() {
  const res = await fetch(`${API_URL}/orders/checkout`, {
    method: "POST",
    headers: { ...authHeader(), "Content-Type": "application/json" },
    body: JSON.stringify({ paymentMethod: "MockPayment" }),
  });
  return await handleResponse(res);
}

/* ----------------- Helper ----------------- */
async function handleResponse(res) {
  const txt = await res.text();
  let data;
  try {
    data = JSON.parse(txt);
  } catch (_) {
    data = txt;
  }
  if (!res.ok) {
    const errMsg = data?.message || res.statusText || "Error";
    throw new Error(errMsg);
  }
  return data;
}

/* --------------- Logout ----------------- */
function logout() {
  localStorage.removeItem("token");
  localStorage.removeItem("username");
  localStorage.removeItem("role");
  window.location.href = "login.html";
}
