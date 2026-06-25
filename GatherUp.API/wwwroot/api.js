const API = '';

function getToken() { return localStorage.getItem('token'); }
function setToken(t) { localStorage.setItem('token', t); }
function clearToken() { localStorage.removeItem('token'); }

function getUserId() {
    const token = getToken();
    if (!token) return null;
    try {
        const payload = JSON.parse(atob(token.split('.')[1]));
        return payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'];
    } catch { return null; }
}

function getRole() {
    const token = getToken();
    if (!token) return null;
    try {
        const payload = JSON.parse(atob(token.split('.')[1]));
        return payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
    } catch { return null; }
}

function getEmail() {
    const token = getToken();
    if (!token) return null;
    try {
        const payload = JSON.parse(atob(token.split('.')[1]));
        return payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'];
    } catch { return null; }
}

async function apiFetch(path, method = 'GET', body = null) {
    const headers = { 'Content-Type': 'application/json' };
    const token = getToken();
    if (token) headers['Authorization'] = 'Bearer ' + token;

    const res = await fetch(API + path, {
        method,
        headers,
        body: body !== null ? JSON.stringify(body) : undefined
    });

    if (res.status === 401) { clearToken(); location.href = '/index.html'; }
    return res;
}

function showMsg(el, text, isError = false) {
    el.textContent = text;
    el.className = 'msg ' + (isError ? 'err' : 'ok');
}

function requireAuth() {
    if (!getToken()) location.href = '/index.html';
}

function logout() {
    clearToken();
    location.href = '/index.html';
}
