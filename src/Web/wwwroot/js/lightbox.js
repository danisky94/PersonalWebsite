// Utility functions for Blazor interop
window.focusElement = function (el) {
    if (el) el.focus();
};

window.getCookie = function (name) {
    const value = `; ${document.cookie}`;
    const parts = value.split(`; ${name}=`);
    if (parts.length === 2) return parts.pop().split(';').shift();
    return null;
};

window.setCookie = function (name, value, days) {
    const d = new Date();
    d.setTime(d.getTime() + (days * 24 * 60 * 60 * 1000));
    document.cookie = `${name}=${value};expires=${d.toUTCString()};path=/;SameSite=Lax`;
};

// Prevent body scroll when lightbox is open
const observer = new MutationObserver(() => {
    const lightbox = document.querySelector('.lightbox-overlay');
    document.body.style.overflow = lightbox ? 'hidden' : '';
});
observer.observe(document.body, { childList: true, subtree: true });
