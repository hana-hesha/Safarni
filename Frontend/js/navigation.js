// Reusable navbar, footer and logo. To use the official logo later, edit ONLY Layout.logoHtml().
window.Layout = {
  logoHtml() {
    // Official logo (assets/logo/safarni-logo.png). It is cropped by CSS (.safarni-logo in css/main.css), so the file is untouched.
    return '<span class="safarni-logo" role="img" aria-label="سفرني | Safarni"></span>';
  },
  render(basePath) {
    const p = basePath || "";
    const page = p + "pages/";
    const logged = window.Auth && Auth.isLoggedIn();
    const user = logged ? Auth.user : null;
    document.getElementById("site-nav").innerHTML = `
      <nav class="navbar navbar-expand-lg safarni-nav" aria-label="Main">
        <div class="container">
          <a class="navbar-brand" href="${p}index.html">${this.logoHtml()}</a>
          <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navMenu"
                  aria-controls="navMenu" aria-expanded="false" data-i18n-aria-label="nav.menu"><span class="navbar-toggler-icon"></span></button>
          <div class="collapse navbar-collapse" id="navMenu">
            <ul class="navbar-nav me-auto mb-2 mb-lg-0">
              <li class="nav-item"><a class="nav-link" href="${p}index.html" data-i18n="nav.home"></a></li>
              <li class="nav-item"><a class="nav-link" href="${page}cities.html" data-i18n="nav.cities"></a></li>
              <li class="nav-item"><a class="nav-link" href="${page}create-trip.html" data-i18n="nav.createTrip"></a></li>
              ${logged ? `<li class="nav-item"><a class="nav-link" href="${page}saved-trips.html" data-i18n="nav.trips"></a></li>` : ""}
              <li class="nav-item"><a class="nav-link" href="${page}algorithm-analysis.html" data-i18n="nav.analysis"></a></li>
            </ul>
            <div class="d-flex gap-2 align-items-center flex-wrap">
              <button id="lang-toggle" class="btn btn-outline-brand btn-sm" type="button" data-i18n="nav.language"></button>
              ${logged
                ? `<a class="btn btn-outline-brand btn-sm" href="${page}profile.html"><i class="bi bi-person-circle"></i> <span id="nav-user"></span></a>
                   <button id="logout-btn" class="btn btn-outline-brand btn-sm" type="button" data-i18n="nav.logout"></button>`
                : `<a class="btn btn-outline-brand btn-sm" href="${page}login.html" data-i18n="nav.login"></a>
                   <a class="btn btn-safarni btn-sm" href="${page}register.html" data-i18n="nav.register"></a>`}
            </div>
          </div>
        </div>
      </nav>`;
    if (logged) {
      document.getElementById("nav-user").textContent = user && user.fullName ? user.fullName.split(" ")[0] : "";
      document.getElementById("logout-btn").addEventListener("click", () => { Auth.logout(); location.href = p + "index.html"; });
    }
    document.getElementById("site-footer").innerHTML = `
      <footer class="safarni-footer"><div class="container py-4 d-flex flex-wrap justify-content-between gap-2">
        <div class="logo-plate">${this.logoHtml()}</div>
        <small><span data-i18n="footer.note"></span> · © <span data-i18n="footer.rights"></span></small>
      </div></footer>`;
    document.getElementById("lang-toggle").addEventListener("click", () => I18n.toggle());
  }
};
