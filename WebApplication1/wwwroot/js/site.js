// ─────────────────────────────────────────────────────────────
// PropAI — Global JS
// ─────────────────────────────────────────────────────────────

document.addEventListener('DOMContentLoaded', function () {

    // ── 1. Scroll-triggered fade-in animations ────────────────
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.style.opacity = '1';
                entry.target.style.transform = 'translateY(0)';
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.1 });

    document.querySelectorAll('.animate-fade-up').forEach(el => {
        el.style.opacity = '0';
        el.style.transform = 'translateY(24px)';
        el.style.transition = 'opacity 0.6s ease, transform 0.6s ease';
        observer.observe(el);
    });

    // ── 2. Active nav link highlight ─────────────────────────
    const currentPath = window.location.pathname.toLowerCase();
    document.querySelectorAll('.nav-link').forEach(link => {
        const href = link.getAttribute('href');
        if (href && currentPath.startsWith(href.toLowerCase()) && href !== '/') {
            link.classList.add('active');
        }
    });

    // ── 3. Auto-dismiss alerts after 4s ──────────────────────
    document.querySelectorAll('.alert.alert-dismissible').forEach(alert => {
        setTimeout(() => {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
            if (bsAlert) bsAlert.close();
        }, 4000);
    });

    // ── 4. Smooth card hover ripple effect ────────────────────
    document.querySelectorAll('.prop-card').forEach(card => {
        card.addEventListener('mousemove', function (e) {
            const rect = card.getBoundingClientRect();
            const x = ((e.clientX - rect.left) / rect.width  - 0.5) * 8;
            const y = ((e.clientY - rect.top)  / rect.height - 0.5) * 8;
            card.style.transform = `translateY(-8px) rotateX(${-y}deg) rotateY(${x}deg)`;
        });
        card.addEventListener('mouseleave', function () {
            card.style.transform = 'translateY(0) rotateX(0) rotateY(0)';
        });
    });

    // ── 5. Number counter animation for stat numbers ──────────
    document.querySelectorAll('[data-count]').forEach(el => {
        const target = parseInt(el.dataset.count);
        let current = 0;
        const step = Math.ceil(target / 40);
        const timer = setInterval(() => {
            current = Math.min(current + step, target);
            el.textContent = current.toLocaleString();
            if (current >= target) clearInterval(timer);
        }, 30);
    });

    // ── 6. Image lazy loading with fade-in ───────────────────
    document.querySelectorAll('img[src]').forEach(img => {
        if (!img.complete) {
            img.style.opacity = '0';
            img.style.transition = 'opacity 0.4s ease';
            img.addEventListener('load', () => { img.style.opacity = '1'; });
        }
    });

    // ── 7. Form submit loading state ─────────────────────────
    document.querySelectorAll('form').forEach(form => {
        form.addEventListener('submit', function () {
            const btn = form.querySelector('button[type="submit"]');
            if (btn && !btn.dataset.noLoader) {
                btn.disabled = true;
                const original = btn.innerHTML;
                btn.innerHTML = `<span class="spinner-border spinner-border-sm me-2"></span>Loading...`;
                // Re-enable after 8s as fallback
                setTimeout(() => {
                    btn.disabled = false;
                    btn.innerHTML = original;
                }, 8000);
            }
        });
    });

});

// ── Navbar: scroll effect + mobile toggle ────────────────────
(function () {
    const nav = document.getElementById('mainNav');
    const mobileToggle = document.getElementById('mobileToggle');
    const mobileMenu = document.getElementById('mobileMenu');

    // Scroll: deepen shadow on scroll
    if (nav) {
        window.addEventListener('scroll', function () {
            if (window.scrollY > 60) {
                nav.classList.add('scrolled');
            } else {
                nav.classList.remove('scrolled');
            }
        });
    }

    // Mobile toggle
    if (mobileToggle && mobileMenu) {
        mobileToggle.addEventListener('click', function () {
            mobileMenu.classList.toggle('open');
            mobileToggle.classList.toggle('active');
        });
    }

    // Highlight active link
    const path = window.location.pathname.toLowerCase();
    document.querySelectorAll('.propai-link, .propai-mobile-menu a').forEach(link => {
        const href = link.getAttribute('href');
        if (href && path === href.toLowerCase()) {
            link.classList.add('active');
        }
    });
})();
