// HealthTrack - Site JavaScript

// Wait for DOM to be ready
(function() {
    'use strict';

    // Vérifier que jQuery est chargé
    if (typeof jQuery === 'undefined' || typeof $ === 'undefined') {
        console.warn('jQuery n\'est pas chargé. Certaines fonctionnalités peuvent ne pas fonctionner.');
        return;
    }

    $(document).ready(function() {
        // Auto-hide alerts after 5 seconds
        var alerts = $('.alert');
        if (alerts.length > 0) {
            setTimeout(function() {
                alerts.fadeOut('slow', function() {
                    $(this).remove();
                });
            }, 5000);
        }

        // Initialize tooltips if Bootstrap is loaded
        if (typeof bootstrap !== 'undefined') {
            var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
            if (tooltipTriggerList.length > 0) {
                var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
                    return new bootstrap.Tooltip(tooltipTriggerEl);
                });
            }
        }
    });
})();

// Theme toggle functionality is handled in _Layout.cshtml
