$(document).ready(function () {
    // Edit Status
    $('.edit-status').on('click', function () {
        var statusId = $(this).data('status-id');
        var name = $('#Name_' + statusId).val();

        // Proceed with the edit via AJAX
        $.ajax({
            url: '/Status/Edit',
            type: 'POST',
            data: {
                id: statusId,
                name: name
            },
            success: function (response) {
                // SweetAlert success message
                Swal.fire({
                    icon: 'success',
                    title: 'Sukses!',
                    text: 'Statusi u ndryshua me sukses!',
                    confirmButtonText: 'OK'
                });
            },
            error: function () {
                // SweetAlert error message
                Swal.fire({
                    icon: 'error',
                    title: 'Gabim!',
                    text: 'Ndodhi një gabim. Ju lutem provoni përsëri.',
                    confirmButtonText: 'OK'
                });
            }
        });
    });

    // Delete Status
    $('.delete-status').on('click', function () {
        var statusId = $(this).data('status-id');

        // SweetAlert confirmation dialog
        Swal.fire({
            title: 'A jeni të sigurt?',
            text: 'Kjo do të fshijë statusin përgjithmonë!',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Po, fshije!',
            cancelButtonText: 'Jo, anulo!',
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {
                // Proceed with the deletion via AJAX
                $.ajax({
                    url: '/Status/Delete',
                    type: 'POST',
                    data: { id: statusId },
                    success: function (response) {
                        // Remove the row from the table
                        $('tr:has(button[data-status-id="' + statusId + '"])').remove();

                        // SweetAlert success message
                        Swal.fire({
                            icon: 'success',
                            title: 'Statusi u fshi!',
                            text: 'Statusi është fshirë me sukses.',
                            confirmButtonText: 'OK'
                        });
                    },
                    error: function () {
                        // SweetAlert error message
                        Swal.fire({
                            icon: 'error',
                            title: 'Gabim!',
                            text: 'Ndodhi një gabim. Ju lutem provoni përsëri.',
                            confirmButtonText: 'OK'
                        });
                    }
                });
            }
        });
    });
});
