// assets/js/config.js
// Bütün tətbiq üçün qlobal konfiqurasiya faylı

const isLocalHost =
    window.location.hostname === 'localhost' ||
    window.location.hostname === '127.0.0.1' ||
    window.location.protocol === 'file:';

const API_ORIGIN = isLocalHost
    ? 'https://localhost:7196'
    : 'https://invictus.flyasp.net';

const CONFIG = {
    API_ORIGIN: API_ORIGIN,
    API_BASE_URL: `${API_ORIGIN}/api`
};

// Əgər qlobal window obyektinə ehtiyac varsa:
window.CONFIG = CONFIG;

// XSS qorunması üçün HTML escape köməkçi funksiyası
window.escapeHtml = function (value) {
    if (value === null || value === undefined) return '';
    return String(value)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;');
};
