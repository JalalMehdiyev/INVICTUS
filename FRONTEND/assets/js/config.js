// assets/js/config.js
// Bütün tətbiq üçün qlobal konfiqurasiya faylı

const isLocalHost =
    window.location.hostname === 'localhost' ||
    window.location.hostname === '127.0.0.1' ||
    window.location.protocol === 'file:';

const API_ORIGIN = isLocalHost
    ? 'https://localhost:7196'
    : 'https://api.invictus.com'; // Deploy etdikdən sonra canlı backend URL-i bura yazılacaq (sonunda / olmadan)

const CONFIG = {
    API_ORIGIN: API_ORIGIN,
    API_BASE_URL: `${API_ORIGIN}/api`
};

// Əgər qlobal window obyektinə ehtiyac varsa:
window.CONFIG = CONFIG;
