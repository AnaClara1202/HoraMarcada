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

    // 6. Máscara de CNPJ (suporta padrão numérico e alfanumérico da Receita Federal)
    document.querySelectorAll('input[name*="CNPJ" i], input[id*="CNPJ" i]').forEach((input) => {
        input.setAttribute("maxlength", "18");
        input.addEventListener("input", () => {
            let v = input.value.toUpperCase().replace(/[^0-9A-Z]/g, "").slice(0, 14);
            // Os 2 últimos dígitos (DV) são sempre numéricos
            if (v.length > 12) {
                v = v.slice(0, 12) + v.slice(12).replace(/[^0-9]/g, "");
            }
            if (v.length > 12) v = v.replace(/^(.{2})(.{3})(.{3})(.{4})(.{1,2})$/, "$1.$2.$3/$4-$5");
            else if (v.length > 8) v = v.replace(/^(.{2})(.{3})(.{3})(.{1,4})$/, "$1.$2.$3/$4");
            else if (v.length > 5) v = v.replace(/^(.{2})(.{3})(.{1,3})$/, "$1.$2.$3");
            else if (v.length > 2) v = v.replace(/^(.{2})(.{1,3})$/, "$1.$2");
            input.value = v;
        });
    });

    // 7. Máscara de CEP + Busca automática no ViaCEP
    document.querySelectorAll('input[name*="CEP" i], input[id*="CEP" i]').forEach((cepInput) => {
        cepInput.setAttribute("maxlength", "9");

        const buscarCep = async () => {
            const cep = cepInput.value.replace(/\D/g, "");
            if (cep.length !== 8) return;

            const form = cepInput.closest("form") || document;
            const rua = form.querySelector('input[name*="Rua" i], input[name*="Logradouro" i]');
            const bairro = form.querySelector('input[name*="Bairro" i]');
            const cidade = form.querySelector('input[name*="Cidade" i]');
            const uf = form.querySelector('input[name*="UF" i], input[name*="Estado" i], select[name*="UF" i]');
            const numero = form.querySelector('input[name*="Numero" i]');

            try {
                cepInput.classList.remove("is-invalid");
                const resp = await fetch(`https://viacep.com.br/ws/${cep}/json/`);
                const data = await resp.json();

                if (data.erro) {
                    cepInput.classList.add("is-invalid");
                    return;
                }

                if (rua && data.logradouro) rua.value = data.logradouro;
                if (bairro && data.bairro) bairro.value = data.bairro;
                if (cidade && data.localidade) cidade.value = data.localidade;
                if (uf && data.uf) uf.value = data.uf;
                if (numero) numero.focus();
            } catch {
                // Falha de rede silenciosa para não travar o preenchimento manual
            }
        };

        cepInput.addEventListener("input", () => {
            let v = cepInput.value.replace(/\D/g, "").slice(0, 8);
            if (v.length > 5) v = v.replace(/^(\d{5})(\d{1,3})$/, "$1-$2");
            cepInput.value = v;
            if (v.length === 9) buscarCep();
        });

        cepInput.addEventListener("blur", buscarCep);
    });
});