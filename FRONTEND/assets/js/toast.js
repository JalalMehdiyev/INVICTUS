// ==========================================
// GLOBAL TOAST NOTIFICATION SYSTEM
// ==========================================
window.showToast = function(message, type = 'success') {
    const toast = document.createElement('div');
    toast.className = `custom-toast ${type}`;
    const iconClass = type === 'success' ? 'fa-check-circle' : 'fa-exclamation-circle';
    const iconColor = type === 'success' ? '#f36100' : '#e53935';
    toast.innerHTML = `<i class="fa ${iconClass}" style="color: ${iconColor}; font-size: 18px;"></i> <span>${message}</span>`;
    document.body.appendChild(toast);
    
    setTimeout(() => toast.classList.add('show'), 10);
    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => toast.remove(), 300);
    }, 3000);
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