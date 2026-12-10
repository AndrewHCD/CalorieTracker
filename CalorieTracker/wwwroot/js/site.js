// Dark / light theme switch.
// The chosen theme is saved in the browser (localStorage), so it is still there after a refresh.
const themeToggle = document.getElementById('themeToggle');

// The button always shows the theme it will switch TO
function updateToggleText() {
    const current = document.documentElement.getAttribute('data-bs-theme');
    themeToggle.textContent = current === 'dark' ? 'Light mode' : 'Dark mode';
}

themeToggle.addEventListener('click', function () {
    const current = document.documentElement.getAttribute('data-bs-theme');
    const next = current === 'dark' ? 'light' : 'dark';

    // Bootstrap 5.3 restyles the whole page from this one attribute
    document.documentElement.setAttribute('data-bs-theme', next);
    localStorage.setItem('theme', next);
    updateToggleText();
});

updateToggleText();

