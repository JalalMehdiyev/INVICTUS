// assets/js/config.js
// Bütün tətbiq üçün qlobal konfiqurasiya faylı

const CONFIG = {
    // Əgər lokal mühitdəyiksə localhost istifadə edək, əks halda canlı server (production URL)
    API_BASE_URL: window.location.hostname === 'localhost' || window.location.hostname === '127.0.0.1' || window.location.protocol === 'file:'
        ? 'https://localhost:7196/api'
        : 'https://api.invictus.com' // Gələcəkdə canlı server URL-i bura yazılacaq
};

// Əgər qlobal window obyektinə ehtiyac varsa:
window.CONFIG = CONFIG;
