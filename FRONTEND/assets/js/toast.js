// ==========================================
// GLOBAL TOAST NOTIFICATION SYSTEM
// ==========================================
window.showToast = function(message, type = 'success') {
    const toast = document.createElement('div');
    toast.className = `custom-toast ${type}`;
    const iconClass = type === 'success' ? 'fa-check-circle' : 'fa-exclamation-circle';
    const iconColor = type === 'success' ? '#f36100' : '#e53935';

    const icon = document.createElement('i');
    icon.className = `fa ${iconClass}`;
    icon.style.color = iconColor;
    icon.style.fontSize = '18px';

    const text = document.createElement('span');
    text.textContent = message;

    toast.appendChild(icon);
    toast.appendChild(text);
    document.body.appendChild(toast);

    setTimeout(() => toast.classList.add('show'), 10);
    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => toast.remove(), 300);
    }, 3000);
};

// Custom dark-orange Confirm dialog (replaces native browser confirm())
window.showConfirm = function(message, options = {}) {
    const {
        confirmText = 'Təsdiq et',
        cancelText = 'Ləğv et',
        danger = false
    } = options;

    return new Promise((resolve) => {
        const overlay = document.createElement('div');
        overlay.className = 'custom-modal-overlay';

        const modal = document.createElement('div');
        modal.className = `custom-modal${danger ? ' danger' : ''}`;

        const msgEl = document.createElement('p');
        msgEl.className = 'custom-modal-message';
        msgEl.textContent = message;

        const actions = document.createElement('div');
        actions.className = 'custom-modal-actions';

        const cancelBtn = document.createElement('button');
        cancelBtn.type = 'button';
        cancelBtn.className = 'custom-modal-btn cancel';
        cancelBtn.textContent = cancelText;

        const confirmBtn = document.createElement('button');
        confirmBtn.type = 'button';
        confirmBtn.className = `custom-modal-btn confirm${danger ? ' danger' : ''}`;
        confirmBtn.textContent = confirmText;

        const close = (result) => {
            document.removeEventListener('keydown', onKeyDown);
            overlay.classList.remove('show');
            setTimeout(() => overlay.remove(), 200);
            resolve(result);
        };

        const onKeyDown = (e) => {
            if (e.key === 'Escape') close(false);
        };

        cancelBtn.addEventListener('click', () => close(false));
        confirmBtn.addEventListener('click', () => close(true));
        overlay.addEventListener('click', (e) => {
            if (e.target === overlay) close(false);
        });
        document.addEventListener('keydown', onKeyDown);

        actions.appendChild(cancelBtn);
        actions.appendChild(confirmBtn);
        modal.appendChild(msgEl);
        modal.appendChild(actions);
        overlay.appendChild(modal);
        document.body.appendChild(overlay);

        setTimeout(() => {
            overlay.classList.add('show');
            confirmBtn.focus();
        }, 10);
    });
};

// Custom dark-orange Prompt dialog (replaces native browser prompt())
window.showPrompt = function(message, options = {}) {
    const {
        placeholder = '',
        confirmText = 'Göndər',
        cancelText = 'Ləğv et',
        inputType = 'text'
    } = options;

    return new Promise((resolve) => {
        const overlay = document.createElement('div');
        overlay.className = 'custom-modal-overlay';

        const modal = document.createElement('div');
        modal.className = 'custom-modal';

        const msgEl = document.createElement('p');
        msgEl.className = 'custom-modal-message';
        msgEl.textContent = message;

        const input = document.createElement('input');
        input.type = inputType;
        input.className = 'custom-modal-input';
        input.placeholder = placeholder;

        const actions = document.createElement('div');
        actions.className = 'custom-modal-actions';

        const cancelBtn = document.createElement('button');
        cancelBtn.type = 'button';
        cancelBtn.className = 'custom-modal-btn cancel';
        cancelBtn.textContent = cancelText;

        const confirmBtn = document.createElement('button');
        confirmBtn.type = 'button';
        confirmBtn.className = 'custom-modal-btn confirm';
        confirmBtn.textContent = confirmText;

        const close = (value) => {
            document.removeEventListener('keydown', onKeyDown);
            overlay.classList.remove('show');
            setTimeout(() => overlay.remove(), 200);
            resolve(value);
        };

        const submit = () => {
            const val = input.value.trim();
            if (!val) {
                input.focus();
                return;
            }
            close(val);
        };

        const onKeyDown = (e) => {
            if (e.key === 'Escape') close(null);
            if (e.key === 'Enter') submit();
        };

        cancelBtn.addEventListener('click', () => close(null));
        confirmBtn.addEventListener('click', submit);
        overlay.addEventListener('click', (e) => {
            if (e.target === overlay) close(null);
        });
        document.addEventListener('keydown', onKeyDown);

        actions.appendChild(cancelBtn);
        actions.appendChild(confirmBtn);
        modal.appendChild(msgEl);
        modal.appendChild(input);
        modal.appendChild(actions);
        overlay.appendChild(modal);
        document.body.appendChild(overlay);

        setTimeout(() => {
            overlay.classList.add('show');
            input.focus();
        }, 10);
    });
};

// Override default window.alert to automatically use Toast
window.alert = function(message) {
    let type = 'success';
    if (typeof message === 'string') {
        const lowerMsg = message.toLowerCase();
        // Determine if it should be an error toast based on text content
        if (lowerMsg.includes('xəta') ||
            lowerMsg.includes('error') ||
            message.includes('❌') ||
            lowerMsg.includes('mümkün olmadı') ||
            lowerMsg.includes('zəhmət olmasa') ||
            lowerMsg.includes('bilmədi') ||
            lowerMsg.includes('silmək mümkün') ||
            lowerMsg.includes('passwords do not match') ||
            lowerMsg.includes('invalid') ||
            lowerMsg.includes('failed') ||
            lowerMsg.includes('eyni deyil') ||
            lowerMsg.includes('sessiya bitib')) {
            type = 'error';
        }
    }
    window.showToast(message, type);
};
