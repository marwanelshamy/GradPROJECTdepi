// ─────────────────────────────────────────────────────────────
// PropAI — Real-time Notifications via SignalR
// ─────────────────────────────────────────────────────────────

(function () {
    // Only run for authenticated users (bell element exists in layout)
    const bell = document.querySelector('.notification-bell');
    if (!bell) return;

    // ── Build the connection ──────────────────────────────────
    const connection = new signalR.HubConnectionBuilder()
        .withUrl('/hubs/notifications')
        .withAutomaticReconnect([0, 2000, 5000, 10000]) // retry delays in ms
        .configureLogging(signalR.LogLevel.Warning)
        .build();

    // ── Handle incoming notification ─────────────────────────
    connection.on('ReceiveNotification', function (message) {
        // 1. Update the badge count
        incrementBadge();

        // 2. Show a toast popup
        showToast(message);
    });

    // ── Start the connection ──────────────────────────────────
    connection.start()
        .catch(err => console.warn('SignalR connection failed:', err));

    // ─────────────────────────────────────────────────────────
    // Badge helpers
    // ─────────────────────────────────────────────────────────
    function incrementBadge() {
        let badge = bell.querySelector('.notification-badge');

        if (badge) {
            const current = parseInt(badge.textContent) || 0;
            badge.textContent = current + 1;
        } else {
            // Create badge if it doesn't exist yet
            badge = document.createElement('span');
            badge.className = 'notification-badge';
            badge.textContent = '1';
            bell.querySelector('a').appendChild(badge);
        }
    }

    // ─────────────────────────────────────────────────────────
    // Toast popup
    // ─────────────────────────────────────────────────────────
    function showToast(message) {
        // Create container if it doesn't exist
        let container = document.getElementById('toast-container');
        if (!container) {
            container = document.createElement('div');
            container.id = 'toast-container';
            container.style.cssText = `
                position: fixed;
                bottom: 24px;
                right: 24px;
                z-index: 9999;
                display: flex;
                flex-direction: column;
                gap: 10px;
            `;
            document.body.appendChild(container);
        }

        // Build toast element
        const toast = document.createElement('div');
        toast.style.cssText = `
            background: #1a1a2e;
            color: white;
            padding: 14px 18px;
            border-radius: 12px;
            box-shadow: 0 4px 20px rgba(0,0,0,0.3);
            font-size: 14px;
            max-width: 320px;
            display: flex;
            align-items: flex-start;
            gap: 10px;
            animation: slideIn 0.3s ease;
        `;

        toast.innerHTML = `
            <span style="font-size:20px;">🔔</span>
            <div>
                <div style="font-weight:600;margin-bottom:2px;">New Notification</div>
                <div style="color:rgba(255,255,255,0.8);font-size:13px;">${escapeHtml(message)}</div>
            </div>
        `;

        container.appendChild(toast);

        // Auto-remove after 5 seconds
        setTimeout(() => {
            toast.style.transition = 'opacity 0.4s ease';
            toast.style.opacity = '0';
            setTimeout(() => toast.remove(), 400);
        }, 5000);
    }

    // ─────────────────────────────────────────────────────────
    // XSS guard
    // ─────────────────────────────────────────────────────────
    function escapeHtml(str) {
        return str
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#039;');
    }

    // ─────────────────────────────────────────────────────────
    // CSS animation (injected once)
    // ─────────────────────────────────────────────────────────
    if (!document.getElementById('toast-style')) {
        const style = document.createElement('style');
        style.id = 'toast-style';
        style.textContent = `
            @keyframes slideIn {
                from { opacity: 0; transform: translateX(40px); }
                to   { opacity: 1; transform: translateX(0); }
            }
        `;
        document.head.appendChild(style);
    }
})();
