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
// ===== Senha: botão "olhinho" para mostrar/esconder e confirmação em verde =====
(function () {
    const olhoAberto = '<svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" fill="currentColor" viewBox="0 0 16 16"><path d="M16 8s-3-5.5-8-5.5S0 8 0 8s3 5.5 8 5.5S16 8 16 8M1.17 8a13 13 0 0 1 1.66-2.04C4.12 4.67 5.88 3.5 8 3.5s3.88 1.17 5.17 2.46A13 13 0 0 1 14.83 8c-.06.09-.13.2-.21.32-.36.53-.88 1.23-1.45 1.72C11.88 11.33 10.12 12.5 8 12.5s-3.88-1.17-5.17-2.46A13 13 0 0 1 1.17 8"/><path d="M8 5.5a2.5 2.5 0 1 0 0 5 2.5 2.5 0 0 0 0-5M4.5 8a3.5 3.5 0 1 1 7 0 3.5 3.5 0 0 1-7 0"/></svg>';
    const olhoFechado = '<svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" fill="currentColor" viewBox="0 0 16 16"><path d="M13.36 11.24C15.07 9.71 16 8 16 8s-3-5.5-8-5.5a7 7 0 0 0-2.79.59l.77.77A6 6 0 0 1 8 3.5c2.12 0 3.88 1.17 5.17 2.46A13 13 0 0 1 14.83 8c-.06.09-.13.2-.21.32-.36.53-.88 1.23-1.45 1.72q-.37.33-.81.63z"/><path d="M11.3 9.18a3.5 3.5 0 0 0-4.47-4.47l.82.82a2.5 2.5 0 0 1 2.83 2.83zm-2.94 1.38.82.82a3.5 3.5 0 0 1-4.47-4.47l.82.82a2.5 2.5 0 0 0 2.83 2.83"/><path d="M3.35 5.47q-.27.24-.52.49A13 13 0 0 0 1.17 8l.21.32c.36.53.88 1.23 1.45 1.72C4.12 11.33 5.88 12.5 8 12.5c.72 0 1.4-.13 2.02-.38l.77.78A7 7 0 0 1 8 13.5C3 13.5 0 8 0 8s.94-1.72 2.64-3.24zm10.3 8.89-12-12 .7-.7 12 12z"/></svg>';

    // 1) Olhinho em todo campo de senha
    document.querySelectorAll('input[type="password"]').forEach(function (campo) {
        const caixa = document.createElement('div');
        caixa.className = 'position-relative';
        campo.parentNode.insertBefore(caixa, campo);
        caixa.appendChild(campo);
        campo.classList.add('campo-senha');

        const botao = document.createElement('button');
        botao.type = 'button';
        botao.className = 'btn btn-link position-absolute top-50 end-0 translate-middle-y text-secondary px-2';
        botao.setAttribute('aria-label', 'Mostrar senha');
        botao.title = 'Mostrar senha';
        botao.tabIndex = -1;
        botao.innerHTML = olhoAberto;

        botao.addEventListener('click', function () {
            const mostrando = campo.type === 'text';
            campo.type = mostrando ? 'password' : 'text';
            botao.innerHTML = mostrando ? olhoAberto : olhoFechado;
            botao.title = mostrando ? 'Mostrar senha' : 'Esconder senha';
            botao.setAttribute('aria-label', botao.title);
            campo.focus();
        });

        caixa.appendChild(botao);
    });

    // 2) "Confirmar senha" fica verde quando é igual à senha, vermelho quando diferente
    const senha = document.getElementById('Senha');
    const confirmar = document.getElementById('ConfirmarSenha');
    if (!senha || !confirmar) return;

    let aviso = document.getElementById('aviso-confirmar-senha');
    if (!aviso) {
        aviso = document.createElement('div');
        aviso.id = 'aviso-confirmar-senha';
        aviso.className = 'small mt-1';
        confirmar.closest('.position-relative').insertAdjacentElement('afterend', aviso);
    }

    function conferir() {
        confirmar.classList.remove('is-valid', 'is-invalid');
        aviso.textContent = '';
        aviso.className = 'small mt-1';

        if (confirmar.value === '') return;

        if (confirmar.value === senha.value) {
            confirmar.classList.add('is-valid');
            aviso.textContent = 'As senhas conferem.';
            aviso.classList.add('text-success');
        } else {
            confirmar.classList.add('is-invalid');
            aviso.textContent = 'As senhas não são iguais.';
            aviso.classList.add('text-danger');
        }
    }

    senha.addEventListener('input', conferir);
    confirmar.addEventListener('input', conferir);
})();
