// ═══════════════════════════════════════════════════════
//  K.U.R.T. — main.js
// ═══════════════════════════════════════════════════════

'use strict';

// ── Custom Cursor ──────────────────────────────────────
const cursor = document.getElementById('cursor');
const follower = document.getElementById('cursorFollower');

if (cursor && follower && window.matchMedia('(pointer: fine)').matches) {
  let mx = 0, my = 0, fx = 0, fy = 0;
  document.addEventListener('mousemove', e => { mx = e.clientX; my = e.clientY; });
  function animCursor() {
    cursor.style.left = mx + 'px'; cursor.style.top = my + 'px';
    fx += (mx - fx) * 0.12; fy += (my - fy) * 0.12;
    follower.style.left = fx + 'px'; follower.style.top = fy + 'px';
    requestAnimationFrame(animCursor);
  }
  animCursor();
}

// ── Nav scroll ────────────────────────────────────────
const nav = document.getElementById('nav');
window.addEventListener('scroll', () => {
  nav.classList.toggle('scrolled', window.scrollY > 40);
  updateActiveNav();
}, { passive: true });

// ── Nav active link on scroll ─────────────────────────
const sections = document.querySelectorAll('.section');
const navLinks = document.querySelectorAll('.nav-link');

function updateActiveNav() {
  let current = '';
  sections.forEach(sec => {
    const top = sec.offsetTop - 120;
    if (window.scrollY >= top) current = sec.getAttribute('id');
  });
  navLinks.forEach(link => {
    link.classList.toggle('active', link.dataset.section === current);
  });
}

// ── Mobile burger ─────────────────────────────────────
const burger = document.getElementById('burger');
const mobileMenu = document.getElementById('mobileMenu');

burger?.addEventListener('click', () => {
  const open = mobileMenu.classList.toggle('open');
  burger.querySelectorAll('span').forEach((s, i) => {
    if (open) {
      if (i === 0) { s.style.transform = 'rotate(45deg) translate(4px, 4px)'; }
      if (i === 1) { s.style.opacity = '0'; }
      if (i === 2) { s.style.transform = 'rotate(-45deg) translate(4px, -4px)'; }
    } else {
      s.style.transform = ''; s.style.opacity = '';
    }
  });
});

mobileMenu?.querySelectorAll('.mobile-link').forEach(link => {
  link.addEventListener('click', () => {
    mobileMenu.classList.remove('open');
    burger.querySelectorAll('span').forEach(s => { s.style.transform = ''; s.style.opacity = ''; });
  });
});

// ── Reveal on scroll ──────────────────────────────────
const revealEls = document.querySelectorAll('.reveal');
const observer = new IntersectionObserver(entries => {
  entries.forEach(e => {
    if (e.isIntersecting) {
      e.target.classList.add('visible');
      observer.unobserve(e.target);
    }
  });
}, { threshold: 0.12, rootMargin: '0px 0px -40px 0px' });
revealEls.forEach(el => observer.observe(el));

// Trigger home reveals on load
window.addEventListener('load', () => {
  document.querySelectorAll('#home .reveal').forEach(el => {
    setTimeout(() => el.classList.add('visible'), 100);
  });
});

// ── Excerpts tabs ─────────────────────────────────────
document.querySelectorAll('.tab').forEach(tab => {
  tab.addEventListener('click', () => {
    const idx = tab.dataset.tab;
    document.querySelectorAll('.tab').forEach(t => t.classList.remove('active'));
    document.querySelectorAll('.excerpt').forEach(e => e.classList.remove('active'));
    tab.classList.add('active');
    document.querySelector(`.excerpt[data-tab="${idx}"]`).classList.add('active');
  });
});

// ── Contact Form ──────────────────────────────────────
const form = document.getElementById('contactForm');

function validateField(id, errorId, message, condition) {
  const el = document.getElementById(id);
  const err = document.getElementById(errorId);
  if (condition) {
    el?.classList.add('error');
    if (err) err.textContent = message;
    return false;
  }
  el?.classList.remove('error');
  if (err) err.textContent = '';
  return true;
}

function validateForm() {
  const nome = document.getElementById('nome')?.value.trim();
  const email = document.getElementById('email')?.value.trim();
  const emailRe = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  let ok = true;
  if (!validateField('nome', 'nomeError', 'O nome é obrigatório.', !nome)) ok = false;
  if (!validateField('email', 'emailError', 'Email inválido.', !emailRe.test(email))) ok = false;
  return ok;
}

form?.addEventListener('submit', async e => {
  e.preventDefault();
  if (!validateForm()) return;

  const btn = document.getElementById('submitBtn');
  const btnText = btn.querySelector('.btn-text');
  const btnLoading = btn.querySelector('.btn-loading');
  const feedback = document.getElementById('formFeedback');

  btnText.style.display = 'none';
  btnLoading.style.display = 'inline';
  btn.disabled = true;
  feedback.textContent = '';
  feedback.className = 'form-feedback';

  const payload = {
    nome:        document.getElementById('nome').value.trim(),
    email:       document.getElementById('email').value.trim(),
    mensagem:    document.getElementById('mensagem')?.value.trim() || '',
    newsletter:  document.getElementById('newsletter')?.checked ?? false
  };

  try {
    const res = await fetch('/api/contact', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });

    if (res.ok) {
      feedback.textContent = '✓ Mensagem enviada. Obrigado, ' + payload.nome + '!';
      feedback.classList.add('success');
      form.reset();
    } else {
      const data = await res.json().catch(() => ({}));
      feedback.textContent = data.error || 'Algo correu mal. Tenta de novo.';
      feedback.classList.add('error-msg');
    }
  } catch {
    // Fallback: se o servidor não estiver a correr (abrir HTML directamente)
    feedback.textContent = '✓ (Demo) Mensagem recebida — servidor não disponível nesta pré-visualização.';
    feedback.classList.add('success');
    form.reset();
  } finally {
    btnText.style.display = 'inline';
    btnLoading.style.display = 'none';
    btn.disabled = false;
  }
});

// ── Smooth nav click scroll ───────────────────────────
document.querySelectorAll('a[href^="#"]').forEach(a => {
  a.addEventListener('click', e => {
    const target = document.querySelector(a.getAttribute('href'));
    if (target) {
      e.preventDefault();
      target.scrollIntoView({ behavior: 'smooth' });
    }
  });
});
