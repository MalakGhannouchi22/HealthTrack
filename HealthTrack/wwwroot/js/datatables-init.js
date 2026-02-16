// Script réutilisable pour initialiser DataTables sur tous les tableaux
(function() {
    'use strict';

    // Configuration par défaut pour DataTables
    const defaultConfig = {
        language: {
            processing: "Traitement en cours...",
            search: "Rechercher :",
            lengthMenu: "Afficher _MENU_ entrées",
            info: "Affichage de l'élément _START_ à _END_ sur _TOTAL_ éléments",
            infoEmpty: "Affichage de l'élément 0 à 0 sur 0 élément",
            infoFiltered: "(filtré de _MAX_ éléments au total)",
            infoPostFix: "",
            loadingRecords: "Chargement en cours...",
            zeroRecords: "Aucun élément à afficher",
            emptyTable: "Aucune donnée disponible dans le tableau",
            paginate: {
                first: "Premier",
                previous: "Précédent",
                next: "Suivant",
                last: "Dernier"
            },
            aria: {
                sortAscending: ": activer pour trier la colonne par ordre croissant",
                sortDescending: ": activer pour trier la colonne par ordre décroissant"
            }
        },
        pageLength: 25,
        lengthMenu: [[10, 25, 50, 100], [10, 25, 50, 100]],
        order: [[0, 'desc']], // Trier par la première colonne par défaut (ordre décroissant)
        responsive: true,
        dom: '<"row"<"col-sm-12 col-md-6"l><"col-sm-12 col-md-6"f>>rt<"row"<"col-sm-12 col-md-5"i><"col-sm-12 col-md-7"p>>',
        drawCallback: function() {
            // Réinitialiser AOS après le redessinage de la table
            if (typeof AOS !== 'undefined') {
                AOS.refresh();
            }
        }
    };

    // Initialiser DataTables sur tous les tableaux avec la classe 'data-table'
    function initDataTables() {
        // Vérifier que jQuery est chargé
        if (typeof jQuery === 'undefined' || typeof $ === 'undefined') {
            console.warn('jQuery n\'est pas chargé. DataTables ne peut pas être initialisé.');
            return;
        }

        if (typeof $.fn.DataTable === 'undefined') {
            console.warn('DataTables n\'est pas chargé');
            return;
        }

        $('.data-table').each(function() {
            const $table = $(this);
            const tableId = $table.attr('id');
            
            // Vérifier si DataTables n'est pas déjà initialisé
            if ($.fn.DataTable.isDataTable($table)) {
                return;
            }

            // Configuration personnalisée selon l'ID du tableau
            // Utiliser Object.assign pour une meilleure compatibilité
            let config = Object.assign({}, defaultConfig);
            
            // Configurations spécifiques par tableau
            if (tableId) {
                switch(tableId) {
                    case 'rendezVousAVenirTable':
                    case 'rendezVousPlanifiesTable':
                        config.order = [[0, 'asc']]; // Trier par date croissante pour les rendez-vous à venir
                        break;
                    case 'dossiersRecentsTable':
                    case 'dossiersTable':
                    case 'visitesTable':
                        config.order = [[0, 'desc']]; // Trier par date décroissante pour les dossiers
                        break;
                    case 'rendezVousPassesTable':
                    case 'historiqueTable':
                        config.order = [[0, 'desc']]; // Trier par date décroissante pour l'historique
                        break;
                }

                // Désactiver le tri sur la colonne Actions (dernière colonne)
                const headerCells = $table.find('thead tr th');
                const actionColumnIndex = headerCells.length - 1;
                if (actionColumnIndex >= 0 && headerCells.length > 0) {
                    // S'assurer que columnDefs est un tableau
                    if (!config.columnDefs) {
                        config.columnDefs = [];
                    }
                    config.columnDefs.push({
                        orderable: false,
                        targets: [actionColumnIndex]
                    });
                }
            }

            // Initialiser DataTables
            $table.DataTable(config);
        });
    }

    // Initialiser quand le DOM est prêt
    $(document).ready(function() {
        initDataTables();
    });

    // Réinitialiser après les mises à jour AJAX si nécessaire
    $(document).on('dataTablesReady', function() {
        initDataTables();
    });
})();

