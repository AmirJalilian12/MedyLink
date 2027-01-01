const menu = document.querySelector('#menu');
const navigation = document.querySelector('#navigation');

function toggleMenu(open) {
    navigation.classList.toggle('open', open);
    menu.setAttribute('aria-expanded', String(open));
}

menu.addEventListener('click', () => toggleMenu(!navigation.classList.contains('open')));
document.addEventListener('click', event => {
    if (!menu.contains(event.target)) toggleMenu(false);
});
document.addEventListener('keydown', event => {
    if (event.key === 'Escape' && navigation.classList.contains('open')) {
        toggleMenu(false);
        menu.focus();
    }
});
for (const link of document.querySelectorAll('.bar a')) {
    if (link.pathname === location.pathname) link.setAttribute('aria-current', 'page');
}

for (const button of document.querySelectorAll('[data-copy]')) {
    const label = button.textContent;
    let timer;
    button.setAttribute('aria-live', 'polite');
    button.addEventListener('click', async () => {
        clearTimeout(timer);
        const field = document.createElement('input');
        field.readOnly = true;
        field.dir = 'ltr';
        field.value = button.dataset.copy;
        field.className = 'copy-field';
        field.setAttribute('aria-label', label);
        try {
            if (navigator.clipboard?.writeText) {
                await navigator.clipboard.writeText(field.value);
            } else {
                button.after(field);
                field.select();
                if (!document.execCommand('copy')) throw new Error();
            }
            field.remove();
            button.focus();
            button.textContent = 'کپی شد';
        } catch {
            button.after(field);
            field.select();
            button.textContent = 'متن را کپی کنید';
            field.addEventListener('blur', () => field.remove(), {once: true});
        }
        timer = setTimeout(() => button.textContent = label, 2600);
    });
}
