document.querySelectorAll('.media-upload').forEach(form => {
    const input = form.querySelector('input[type=file]');
    const button = form.querySelector('button');
    const caption = button.textContent;
    input.addEventListener('change', () => {
        let message = '';
        if (input.files.length > Number(input.dataset.count)) {
            message = 'تعداد عکس‌ها بیشتر از ظرفیت باقی‌ماندهٔ گالری است.';
        } else if (Array.from(input.files).some(file => file.size > Number(input.dataset.limit) * 1024 * 1024)) {
            message = 'حجم فایل بیشتر از حد مجاز است.';
        }
        input.setCustomValidity(message);
        if (message) input.reportValidity();
    });
    form.addEventListener('submit', () => {
        button.disabled = true;
        button.textContent = 'در حال بارگذاری…';
    });
    window.addEventListener('pageshow', () => {
        button.disabled = false;
        button.textContent = caption;
    });
});

document.querySelectorAll('.media-remove').forEach(form => {
    form.addEventListener('submit', event => {
        if (!confirm('این فایل از کارت حذف شود؟')) event.preventDefault();
    });
});

const players = document.querySelectorAll('.media-player audio, .media-player video');
players.forEach(player => player.addEventListener('play', () => {
    players.forEach(other => { if (other !== player) other.pause(); });
}));

document.querySelectorAll('.gallery-viewer').forEach(viewer => {
    if (!viewer.showModal) return;
    const photos = viewer.closest('.media-section').querySelectorAll('.gallery-photo');
    const image = viewer.querySelector('img');
    const counter = viewer.querySelector('span');
    let current = 0;

    function show(index) {
        current = (index + photos.length) % photos.length;
        image.src = photos[current].href;
        image.alt = photos[current].querySelector('img').alt;
        counter.textContent = (current + 1).toLocaleString('fa-IR') + ' از ' + photos.length.toLocaleString('fa-IR');
    }

    photos.forEach((photo, index) => photo.addEventListener('click', event => {
        if (event.ctrlKey || event.metaKey || event.shiftKey) return;
        event.preventDefault();
        show(index);
        viewer.showModal();
    }));
    viewer.querySelectorAll('[data-move]').forEach(button => {
        button.addEventListener('click', () => show(current + Number(button.dataset.move)));
    });
    viewer.addEventListener('keydown', event => {
        if (event.key === 'ArrowLeft') show(current + 1);
        if (event.key === 'ArrowRight') show(current - 1);
    });
    let start;
    image.addEventListener('pointerdown', event => { start = event.clientX; });
    image.addEventListener('pointerup', event => {
        const delta = event.clientX - start;
        if (Math.abs(delta) > 50) show(current + Math.sign(delta));
    });
});
