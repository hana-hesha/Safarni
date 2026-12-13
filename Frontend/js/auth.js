// Authentication state (JWT in localStorage) + login / register / profile page controllers.
window.Auth = {
  get token() { return localStorage.getItem("safarni.token"); },
  get user() { try { return JSON.parse(localStorage.getItem("safarni.user")); } catch (e) { return null; } },
  isLoggedIn() {
    const exp = localStorage.getItem("safarni.exp");
    return !!this.token && (!exp || new Date(exp) > new Date());
  },
  save(resp) {
    localStorage.setItem("safarni.token", resp.token);
    localStorage.setItem("safarni.exp", resp.expiresAt);
    localStorage.setItem("safarni.user", JSON.stringify(resp.user));
  },
  clear() { ["safarni.token", "safarni.exp", "safarni.user"].forEach(k => localStorage.removeItem(k)); },
  logout() { this.clear(); },
  // For protected pages (all live inside /pages/). Returns true when the page may continue.
  require() {
    if (this.isLoggedIn()) return true;
    const here = location.pathname.split("/").pop() + location.search;
    location.href = "login.html?next=" + encodeURIComponent(here);
    return false;
  },
  safeNext() {
    const n = Utils.qs("next");
    return n && /^[a-z0-9-]+\.html(\?[a-zA-Z0-9=&_.-]*)?$/.test(n) ? n : "saved-trips.html";
  }
};

document.addEventListener("DOMContentLoaded", () => {
  const page = document.body.dataset.page;
  const form = document.getElementById("auth-form");
  const msg = document.getElementById("form-msg");

  if (page === "login" || page === "register") {
    form.addEventListener("submit", async e => {
      e.preventDefault();
      msg.hidden = true;
      const data = Object.fromEntries(new FormData(form));
      const btn = form.querySelector("button[type=submit]");
      btn.disabled = true;
      try {
        const resp = page === "login" ? await Api.login(data) : await Api.register(data);
        Auth.save(resp);
        location.href = Auth.safeNext();
      } catch (err) {
        Utils.showError(msg, err);
        btn.disabled = false;
      }
    });
  }

  if (page === "profile" && Auth.require()) {
    (async () => {
      const box = document.getElementById("profile-box");
      try {
        const u = await Api.profile();
        box.innerHTML = `<dl class="row mb-0">
          <dt class="col-sm-4" data-i18n="auth.fullName"></dt><dd class="col-sm-8">${Utils.esc(u.fullName)}</dd>
          <dt class="col-sm-4" data-i18n="auth.email"></dt><dd class="col-sm-8" dir="ltr">${Utils.esc(u.email)}</dd>
          <dt class="col-sm-4" data-i18n="profile.memberSince"></dt><dd class="col-sm-8">${Utils.date(u.createdAt)}</dd></dl>`;
        I18n.apply();
      } catch (err) { Utils.showError(msg, err); }
    })();
    document.getElementById("profile-logout").addEventListener("click", () => { Auth.logout(); location.href = "../index.html"; });
  }
});
