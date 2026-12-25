(function () {
    const eyePath = 'M1 12s4-7 11-7 11 7 11 7-4 7-11 7S1 12 1 12zm11 4a4 4 0 1 0 0-8 4 4 0 0 0 0 8z';
    const eyeSlashPath = 'M3 3l18 18M10.6 10.6a2 2 0 0 0 2.8 2.8M9.9 5.2A11 11 0 0 1 12 5c7 0 11 7 11 7a18 18 0 0 1-4 4.8M6.2 6.2C3.2 8.1 1 12 1 12s4 7 11 7a11 11 0 0 0 4-.7';

    function enhancePasswordInputs() {
        document.querySelectorAll('input[type="password"]:not([data-visibility-enhanced])')
            .forEach(function (input) {
                if (!(input instanceof HTMLInputElement) || !input.parentElement) {
                    return;
                }

                const wrapper = document.createElement('span');
                wrapper.className = 'password-visibility-wrapper';
                input.parentElement.insertBefore(wrapper, input);
                wrapper.appendChild(input);

                const toggle = document.createElement('button');
                toggle.type = 'button';
                toggle.className = 'password-visibility-toggle';
                toggle.setAttribute('aria-label', 'Hiện mật khẩu');
                toggle.setAttribute('aria-pressed', 'false');
                toggle.setAttribute('title', 'Hiện mật khẩu');

                const icon = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
                icon.setAttribute('viewBox', '0 0 24 24');
                icon.setAttribute('aria-hidden', 'true');
                icon.setAttribute('focusable', 'false');

                const path = document.createElementNS('http://www.w3.org/2000/svg', 'path');
                path.setAttribute('d', eyePath);
                icon.appendChild(path);
                toggle.appendChild(icon);
                wrapper.appendChild(toggle);
                input.dataset.visibilityEnhanced = 'true';

                toggle.addEventListener('click', function () {
                    const shouldShow = input.type === 'password';
                    input.type = shouldShow ? 'text' : 'password';
                    toggle.setAttribute('aria-pressed', String(shouldShow));
                    toggle.setAttribute('aria-label', shouldShow ? 'Ẩn mật khẩu' : 'Hiện mật khẩu');
                    toggle.setAttribute('title', shouldShow ? 'Ẩn mật khẩu' : 'Hiện mật khẩu');
                    path.setAttribute('d', shouldShow ? eyeSlashPath : eyePath);
                    input.focus();
                });
            });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', enhancePasswordInputs);
    } else {
        enhancePasswordInputs();
    }
})();
