// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// ===== DARK / LIGHT MODE THEME TOGGLE =====
(function () {
    'use strict';

    const THEME_KEY = 'zsk-theme-preference';
    const themeToggleBtn = document.getElementById('theme-toggle');
    const themeIcon = document.querySelector('.theme-icon');
    const htmlElement = document.documentElement;

    // Logo-Elemente
    const headerLogoImg = document.querySelector('.logo-img'); // Header-Logo
    const centerLogoImg = document.querySelector('.logo-center-img'); // Startseiten-Logo
    
    const HEADER_LIGHT_LOGO = '/images/zsk_logo.png';
    const HEADER_DARK_LOGO = '/images/zsk_logo.png'; // Header bleibt gleich
    const CENTER_LIGHT_LOGO = '/images/logo_zsk.png';
    const CENTER_DARK_LOGO = '/images/dark_logo.png';

    // System-Theme erkennen
  function getSystemTheme() {
        if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
return 'dark';
    }
 return 'light';
    }

    // Logos aktualisieren basierend auf Theme
    function updateLogos(theme) {
        // Header-Logo (bleibt immer gleich)
        if (headerLogoImg) {
            headerLogoImg.src = HEADER_LIGHT_LOGO;
    headerLogoImg.alt = 'ZSK Logo Header';
        }
      
        // Startseiten-Logo (wechselt im Dark Mode)
        if (centerLogoImg) {
            if (theme === 'dark') {
     centerLogoImg.src = CENTER_DARK_LOGO;
        centerLogoImg.alt = 'ZSK Logo Dark';
   } else {
                centerLogoImg.src = CENTER_LIGHT_LOGO;
     centerLogoImg.alt = 'ZSK Logo';
}
        }
    }

    // Theme laden beim Seitenstart
    function loadTheme() {
        // Gespeichertes Theme oder System-Theme verwenden
        const savedTheme = localStorage.getItem(THEME_KEY);
        const theme = savedTheme || getSystemTheme();
        applyTheme(theme);
    }

    // Theme anwenden
    function applyTheme(theme) {
        // Setze data-theme auf <html> Element
    htmlElement.setAttribute('data-theme', theme);

      // Icon aktualisieren
      if (themeIcon) {
            themeIcon.textContent = theme === 'dark' ? '☀️' : '🌙';
        }

        // Logos aktualisieren
        updateLogos(theme);

        // In localStorage speichern
        localStorage.setItem(THEME_KEY, theme);
    }

    // Theme wechseln
  function toggleTheme() {
      const currentTheme = htmlElement.getAttribute('data-theme') || 'light';
     const newTheme = currentTheme === 'light' ? 'dark' : 'light';
        applyTheme(newTheme);
    }

    // Event Listener für Toggle-Button
    if (themeToggleBtn) {
     themeToggleBtn.addEventListener('click', toggleTheme);
    }

  // System-Theme-Änderungen überwachen (optional)
    if (window.matchMedia) {
        window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', (e) => {
            // Nur reagieren, wenn kein manuelles Theme gespeichert wurde
            if (!localStorage.getItem(THEME_KEY)) {
    applyTheme(e.matches ? 'dark' : 'light');
          }
        });
    }

    // Theme beim Laden der Seite anwenden (so früh wie möglich)
    loadTheme();

})();
