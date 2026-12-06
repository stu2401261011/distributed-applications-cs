(() => {
    const root = document.querySelector('.club-slideshow');
    if (!root) return;
    const slides = root.querySelectorAll('.club-slide');
    const button = root.querySelector('.club-slide-toggle');
    if (slides.length < 2 || !button) return;
    let index = 0;
    let timer = null;
    function start() {
        if (timer !== null) return;
        timer = window.setInterval(() => {
            slides[index].classList.remove('is-active');
            index = (index + 1) % slides.length;
            slides[index].classList.add('is-active');
        }, 5000);
        button.textContent = 'Пауза';
    }
    function stop() {
        window.clearInterval(timer);
        timer = null;
        button.textContent = 'Пусни';
    }
    button.hidden = false;
    button.addEventListener('click', () => timer === null ? start() : stop());
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) stop();
    else start();
})();
