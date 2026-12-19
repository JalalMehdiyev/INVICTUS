// js/auth.js

document.addEventListener('DOMContentLoaded', () => {

    // 1. LOGOUT (ÇIXIŞ) MƏNTİQİ
    const logoutBtns = document.querySelectorAll('.logout-btn');

    if (logoutBtns.length > 0) {
        logoutBtns.forEach(btn => {
            btn.addEventListener('click', (e) => {
                e.preventDefault(); // Birbaşa səhifə dəyişmənin qarşısını alırıq

                // Dili yadda saxlayırıq ki, silinməsin
                const currentLang = localStorage.getItem('appLang');

                // BÜTÜN local dataları təmizləyirik (başqa hesabın datası qalmasın)
                localStorage.clear();

                // Dili geri qaytarırıq
                if (currentLang) {
                    localStorage.setItem('appLang', currentLang);
                }

                // Yaddaşı tam təmizlədikdən sonra login/index səhifəsinə atırıq
                window.location.href = './index.html';
            });
        });
    }

    // 2. AUTH GUARD (QORUNAN SƏHİFƏLƏRƏ NƏZARƏT)
    const token = localStorage.getItem('jwtToken');
    const currentPage = window.location.pathname.toLowerCase();

    // Açıq səhifələrin (login, qeydiyyat, index) adlarını bura yazırıq.
    const publicPages = ['login.html', 'index.html', 'register.html'];

    const isPublicPage = publicPages.some(page => currentPage.includes(page));

    // Əgər istifadəçinin tokeni yoxdursa VƏ o, qapalı səhifədədirsə:
    if (!token && !isPublicPage) {
        console.warn("Token tapılmadı! Yönləndirilir...");
        window.location.href = './index.html';
    }
});