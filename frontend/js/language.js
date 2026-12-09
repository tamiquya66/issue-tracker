const Language = (() => {
    const key = 'squash-language';
    const originals = new WeakMap();
    const requested = new URLSearchParams(location.search).get('lang');
    let saved;
    try {
        saved = localStorage.getItem(key);
    } catch {
        saved = null;
    }
    let current = [requested, saved].find((value) => value === 'en' || value === 'ru') || 'ru';

    function t(russian, english) {
        return current === 'en' ? english : russian;
    }

    function setText(element, russian, english) {
        const original = originals.get(element) || {};
        original.textContent = russian;
        originals.set(element, original);
        element.dataset.en = english;
        element.textContent = t(russian, english);
    }

    function apply() {
        document.documentElement.lang = current;
        const targets = [
            ['data-en', 'textContent'],
            ['data-en-placeholder', 'placeholder'],
            ['data-en-label', 'aria-label']
        ];
        for (const [attribute, property] of targets) {
            document.querySelectorAll(`[${attribute}]`).forEach((element) => {
                const original = originals.get(element) || {};
                const read = property === 'textContent' ? element.textContent : element.getAttribute(property);
                original[property] ??= read;
                originals.set(element, original);
                const value = t(original[property], element.getAttribute(attribute));
                if (property === 'textContent') {
                    element.textContent = value;
                } else {
                    element.setAttribute(property, value);
                }
            });
        }
        document.querySelectorAll('.language-toggle').forEach((button) => {
            button.textContent = t('EN', 'RU');
            button.setAttribute('aria-label', t('Переключить на английский', 'Switch to Russian'));
        });
        if (location.protocol === 'file:') {
            document.querySelectorAll('a[href]').forEach((link) => {
                const url = new URL(link.href);
                if (url.protocol === 'file:' && url.pathname.endsWith('.html') && url.pathname !== location.pathname) {
                    url.searchParams.set('lang', current);
                    link.href = url;
                }
            });
        }
    }

    function change() {
        current = t('en', 'ru');
        try {
            localStorage.setItem(key, current);
        } catch {
            // The current page can still be translated when storage is unavailable.
        }
        const url = new URL(location.href);
        if (location.protocol === 'file:' || url.searchParams.has('lang')) {
            url.searchParams.set('lang', current);
            history.replaceState(null, '', url);
        }
        apply();
        document.dispatchEvent(new Event('languagechange'));
    }

    if (document.body.matches('.auth-screen')) {
        const button = document.createElement('button');
        button.type = 'button';
        button.className = 'language-toggle';
        document.body.prepend(button);
    }
    document.addEventListener('click', (event) => {
        if (event.target.closest('.language-toggle')) {
            change();
        }
    });
    apply();
    return { t, setText, apply, current: () => current };
})();
