// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

const btn = document.getElementById('profileBtn');
const menu = btn?.closest('.account-menu');

btn?.addEventListener('click', (e) => {
    e.stopPropagation();
    menu.classList.toggle('open');
});

document.addEventListener('click', (e) => {
    if (!menu?.contains(e.target)) {
        menu.classList.remove('open');
    }
});