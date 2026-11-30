document.addEventListener("DOMContentLoaded", () => {
    // 1. Injeta automaticamente a barra de progresso no topo se não existir no _Layout
    let progressBar = document.getElementById("hm-scroll-progress");
    if (!progressBar) {
        progressBar = document.createElement("div");
        progressBar.id = "hm-scroll-progress";
        document.body.prepend(progressBar);
    }

    // 2. Barra de progresso de rolagem + sombra dinâmica da Navbar
    const navbar = document.querySelector(".navbar");
    const updateScrollUI = () => {
        const scrollTop = window.scrollY || document.documentElement.scrollTop;
        const docHeight = document.documentElement.scrollHeight - document.documentElement.clientHeight;
        const percent = docHeight > 0 ? Math.min(100, (scrollTop / docHeight) * 100) : 0;

        progressBar.style.width = `${percent}%`;

        if (navbar) {
            navbar.classList.toggle("navbar-scrolled", scrollTop > 18);
        }
    };

    window.addEventListener("scroll", updateScrollUI, { passive: true });
    updateScrollUI();

    // 3. Aplica animação automática nos cards de todas as outras páginas (.cshtml)
    const autoTargets = document.querySelectorAll(
        "main .card:not([class*='reveal']), main .agendamento-card:not([class*='reveal'])"
    );
    autoTargets.forEach((el, index) => {
        // Evita esconder elementos dentro de modais ou accordions fechados
        if (!el.closest(".modal") && !el.closest(".accordion")) {
            el.classList.add("reveal");
            if (index > 0 && index <= 4) {
                el.classList.add(`reveal-delay-${index}`);
            }
        }
    });

    // 4. IntersectionObserver para Scroll Reveal (todas as direções)
    const revealElements = document.querySelectorAll(
        ".reveal, .reveal-left, .reveal-right, .reveal-scale"
    );

    if (!("IntersectionObserver" in window)) {
        revealElements.forEach((el) => el.classList.add("is-visible"));
    } else {
        const revealObserver = new IntersectionObserver(
            (entries, observer) => {
                entries.forEach((entry) => {
                    if (entry.isIntersecting) {
                        entry.target.classList.add("is-visible");
                        observer.unobserve(entry.target);
                    }
                });
            },
            {
                threshold: 0.1,
                rootMargin: "0px 0px -36px 0px",
            }
        );

        revealElements.forEach((el) => revealObserver.observe(el));
    }

    // 5. Contadores numéricos animados ao entrar na tela
    const counters = document.querySelectorAll("[data-hm-counter]");
    if (counters.length > 0 && "IntersectionObserver" in window) {
        const animateCounter = (el) => {
            const target = parseFloat(el.getAttribute("data-hm-counter") || "0");
            const prefix = el.getAttribute("data-hm-prefix") || "";
            const suffix = el.getAttribute("data-hm-suffix") || "";
            const duration = 1200;
            const startTime = performance.now();

            const step = (now) => {
                const elapsed = now - startTime;
                const progress = Math.min(elapsed / duration, 1);
                // Curva easeOutExpo para desaceleração elegante
                const eased = progress === 1 ? 1 : 1 - Math.pow(2, -10 * progress);
                const current = Math.round(target * eased);
                el.textContent = `${prefix}${current}${suffix}`;

                if (progress < 1) {
                    requestAnimationFrame(step);
                }
            };

            requestAnimationFrame(step);
        };

        const counterObserver = new IntersectionObserver(
            (entries, observer) => {
                entries.forEach((entry) => {
                    if (entry.isIntersecting) {
                        animateCounter(entry.target);
                        observer.unobserve(entry.target);
                    }
                });
            },
            { threshold: 0.4 }
        );

        counters.forEach((c) => counterObserver.observe(c));
    }
});