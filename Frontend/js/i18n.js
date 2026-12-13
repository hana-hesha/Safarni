// Centralized bilingual dictionary + translation mechanism.
// Usage in HTML: data-i18n="key", data-i18n-placeholder="key", data-i18n-aria-label="key".
// Usage in JS:   I18n.t("key")
(function () {
  const dict = {
    ar: {
      "brand.name": "سفرني",
      "nav.home": "الرئيسية",
      "nav.cities": "المدن",
      "nav.trips": "رحلاتي",
      "nav.login": "تسجيل الدخول",
      "nav.language": "English",
      "hero.title": "خطّط رحلتك بذكاء",
      "hero.subtitle": "اكتشف الوجهات والأماكن السياحية، واختر ما تحب زيارته، ودع سفرني يرتّب لك أفضل ترتيب للزيارة.",
      "hero.searchPlaceholder": "ابحث عن مدينة...",
      "hero.searchButton": "ابدأ الاستكشاف",
      "how.title": "كيف يعمل سفرني؟",
      "how.step1.title": "اكتشف",
      "how.step1.text": "تصفّح المدن والأماكن السياحية بالتفاصيل.",
      "how.step2.title": "اختر",
      "how.step2.text": "أضف الأماكن التي تريد زيارتها إلى رحلتك.",
      "how.step3.title": "حسّن المسار",
      "how.step3.text": "نرتّب الزيارات لتقليل المسافة الإجمالية، ونوضح لك كيف حسبنا ذلك.",
      "benefits.title": "لماذا سفرني؟",
      "benefits.b1": "ثنائي اللغة بالكامل: العربية والإنجليزية",
      "benefits.b2": "خوارزميات شفافة نشرحها لك",
      "benefits.b3": "تقديرات واضحة تُوصَف دائماً كتقديرات",
      "cta.title": "جاهز لرحلتك القادمة؟",
      "cta.button": "استعرض المدن",
      "cities.title": "استكشف المدن",
      "cities.subtitle": "الوجهات المتاحة حالياً.",
      "cities.attractions": "مكان سياحي",
      "cities.explore": "استكشف",
      "cities.searchPlaceholder": "ابحث عن مدينة بالعربية أو الإنجليزية",
      "state.loading": "جارٍ التحميل...",
      "state.empty": "لا توجد نتائج.",
      "error.network": "تعذّر الاتصال بالخادم. تأكد من تشغيل الـ API وضبط الإعدادات.",
      "footer.rights": "جميع الحقوق محفوظة",
      "footer.note": "مشروع جامعي في هياكل البيانات والخوارزميات."
    },
    en: {
      "brand.name": "Safarni",
      "nav.home": "Home",
      "nav.cities": "Cities",
      "nav.trips": "My Trips",
      "nav.login": "Log in",
      "nav.language": "العربية",
      "hero.title": "Plan your trip, smartly",
      "hero.subtitle": "Discover destinations and attractions, pick what you want to visit, and let Safarni arrange a better visiting order.",
      "hero.searchPlaceholder": "Search for a city...",
      "hero.searchButton": "Start exploring",
      "how.title": "How Safarni works",
      "how.step1.title": "Discover",
      "how.step1.text": "Browse cities and attractions in detail.",
      "how.step2.title": "Select",
      "how.step2.text": "Add the places you want to visit to your trip.",
      "how.step3.title": "Optimize",
      "how.step3.text": "We order your stops to reduce total distance, and explain how we did it.",
      "benefits.title": "Why Safarni?",
      "benefits.b1": "Fully bilingual: Arabic and English",
      "benefits.b2": "Transparent algorithms we explain to you",
      "benefits.b3": "Clear estimates, always labelled as estimates",
      "cta.title": "Ready for your next trip?",
      "cta.button": "Browse cities",
      "cities.title": "Explore cities",
      "cities.subtitle": "Currently available destinations.",
      "cities.attractions": "attractions",
      "cities.explore": "Explore",
      "cities.searchPlaceholder": "Search a city in Arabic or English",
      "state.loading": "Loading...",
      "state.empty": "No results.",
      "error.network": "Could not reach the server. Make sure the API is running and configured.",
      "footer.rights": "All rights reserved",
      "footer.note": "A university Data Structures & Algorithms project."
    }
  };

  const BOOTSTRAP_LTR = "https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css";
  const BOOTSTRAP_RTL = "https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.rtl.min.css";
  const KEY = "safarni.lang";

  let lang = localStorage.getItem(KEY) || (window.SAFARNI_CONFIG && SAFARNI_CONFIG.DEFAULT_LANG) || "ar";
  if (!dict[lang]) lang = "ar";

  function t(key) { return (dict[lang] && dict[lang][key]) || (dict.en[key]) || key; }

  function apply() {
    const html = document.documentElement;
    html.lang = lang;
    html.dir = lang === "ar" ? "rtl" : "ltr";
    const link = document.getElementById("bootstrap-css");
    if (link) link.href = lang === "ar" ? BOOTSTRAP_RTL : BOOTSTRAP_LTR;
    document.querySelectorAll("[data-i18n]").forEach(el => { el.textContent = t(el.dataset.i18n); });
    document.querySelectorAll("[data-i18n-placeholder]").forEach(el => { el.placeholder = t(el.dataset.i18nPlaceholder); });
    document.querySelectorAll("[data-i18n-aria-label]").forEach(el => { el.setAttribute("aria-label", t(el.dataset.i18nAriaLabel)); });
  }

  function setLang(next) {
    if (!dict[next]) return;
    lang = next;
    localStorage.setItem(KEY, lang);
    apply();
    document.dispatchEvent(new CustomEvent("languagechange", { detail: { lang } }));
  }

  // Pick the Arabic or English field of an API object, e.g. I18n.pick(city, "name") -> nameAr / nameEn.
  function pick(obj, base) {
    const suffix = lang === "ar" ? "Ar" : "En";
    return obj[base + suffix] || obj[base + (lang === "ar" ? "En" : "Ar")] || "";
  }

  function extend(extra) { for (const l of Object.keys(extra)) Object.assign(dict[l] = dict[l] || {}, extra[l]); }

  window.I18n = { extend, t, apply, setLang, pick, get lang() { return lang; }, toggle() { setLang(lang === "ar" ? "en" : "ar"); } };
})();
