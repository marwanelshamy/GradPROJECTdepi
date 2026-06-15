// ─────────────────────────────────────────────────────────────
// PropAI — Map Module (Leaflet.js — no API key required)
// ─────────────────────────────────────────────────────────────
// Supports two modes:
//   1. Single property map  → element #map  with data-lat / data-lng / data-title
//   2. All properties map   → element #map-all with multiple [data-marker] items
// ─────────────────────────────────────────────────────────────

(function () {

    // ── 1. SINGLE PROPERTY MAP (Details page) ────────────────
    const singleMapEl = document.getElementById('map');

    if (singleMapEl) {
        const lat   = parseFloat(singleMapEl.dataset.lat);
        const lng   = parseFloat(singleMapEl.dataset.lng);
        const title = singleMapEl.dataset.title || 'Property';

        if (!isNaN(lat) && !isNaN(lng)) {
            const map = L.map('map').setView([lat, lng], 15);

            // OpenStreetMap tiles — completely free
            L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                attribution: '© <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>',
                maxZoom: 19
            }).addTo(map);

            // Custom red marker to match PropAI brand
            const redIcon = L.divIcon({
                className: '',
                html: `<div style="
                    width:36px;height:36px;
                    background:#e94560;
                    border-radius:50% 50% 50% 0;
                    transform:rotate(-45deg);
                    border:3px solid white;
                    box-shadow:0 2px 8px rgba(0,0,0,0.3);
                "></div>`,
                iconSize: [36, 36],
                iconAnchor: [18, 36],
                popupAnchor: [0, -36]
            });

            L.marker([lat, lng], { icon: redIcon })
                .addTo(map)
                .bindPopup(`
                    <div style="font-family:Inter,sans-serif;min-width:160px;">
                        <strong style="color:#1a1a2e;">${escapeHtml(title)}</strong>
                    </div>
                `)
                .openPopup();
        }
    }

    // ── 2. ALL PROPERTIES MAP (Index page) ───────────────────
    const allMapEl = document.getElementById('map-all');

    if (allMapEl) {
        const map = L.map('map-all').setView([30.0444, 31.2357], 10); // Cairo center

        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            attribution: '© <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>',
            maxZoom: 19
        }).addTo(map);

        // Read all markers from DOM data attributes
        const markers = document.querySelectorAll('[data-marker]');
        const bounds  = [];

        markers.forEach(function (el) {
            const lat   = parseFloat(el.dataset.lat);
            const lng   = parseFloat(el.dataset.lng);
            const title = el.dataset.title  || 'Property';
            const price = el.dataset.price  || '';
            const url   = el.dataset.url    || '#';
            const type  = el.dataset.type   || '';

            if (isNaN(lat) || isNaN(lng)) return;

            const icon = L.divIcon({
                className: '',
                html: `<div style="
                    background:#e94560;
                    color:white;
                    padding:4px 8px;
                    border-radius:8px;
                    font-size:11px;
                    font-weight:700;
                    white-space:nowrap;
                    box-shadow:0 2px 6px rgba(0,0,0,0.25);
                    font-family:Inter,sans-serif;
                ">${price}</div>`,
                iconAnchor: [0, 0]
            });

            const marker = L.marker([lat, lng], { icon })
                .addTo(map)
                .bindPopup(`
                    <div style="font-family:Inter,sans-serif;min-width:180px;">
                        <div style="font-weight:700;color:#1a1a2e;margin-bottom:4px;">
                            ${escapeHtml(title)}
                        </div>
                        <div style="color:#666;font-size:12px;margin-bottom:6px;">
                            ${escapeHtml(type)}
                        </div>
                        <div style="color:#e94560;font-weight:700;margin-bottom:8px;">
                            ${escapeHtml(price)}
                        </div>
                        <a href="${url}"
                           style="background:#1a1a2e;color:white;
                                  padding:5px 12px;border-radius:6px;
                                  text-decoration:none;font-size:12px;">
                            View Details →
                        </a>
                    </div>
                `);

            bounds.push([lat, lng]);

            // Clicking a property card highlights its marker
            el.addEventListener('click', function () {
                map.setView([lat, lng], 15);
                marker.openPopup();
            });
        });

        // Fit map to show all markers
        if (bounds.length > 0) {
            map.fitBounds(bounds, { padding: [40, 40] });
        }
    }

    // ── XSS guard ─────────────────────────────────────────────
    function escapeHtml(str) {
        if (!str) return '';
        return String(str)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;');
    }

})();
