$(document).ready(function () {
    // Edit Status
    $('.edit-service').on('click', function () {
        var statusId = $(this).data('status-id');
        var name = $('#Name_' + statusId).val();

        $.ajax({
            url: '/Services/Edit',
            type: 'POST',
            data: {
                id: statusId,
                name: name
            },
            success: function (response) {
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
    $(document).on('click', '.delete-service', function () {
        var statusId = $(this).data('status-id');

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
                $.ajax({
                    url: '/Services/Delete',
                    type: 'POST',
                    data: { id: statusId },
                    success: function (response) {
                        // Optionally check response.success if needed
                        $('tr:has(button[data-status-id="' + statusId + '"])').remove();

                        Swal.fire({
                            icon: 'success',
                            title: 'Statusi u fshi!',
                            text: 'Statusi është fshirë me sukses.',
                            confirmButtonText: 'OK'
                        });
                    },
                    error: function () {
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
