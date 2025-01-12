$(document).ready(function () {
    // Edit client
    $('.edit-client').on('click', function () {
        var clientId = $(this).data('client-id');
        var name = $('#Name_' + clientId).val();
        var qeramarresi = $('#Qeramarresi_' + clientId).val();
        var number = $('#Number_' + clientId).val();
        var email = $('#Email_' + clientId).val();

        $.ajax({
            url: '/Client/Edit', // Ensure this URL is correct
            type: 'POST',
            data: {
                id: clientId,
                name: name,
                qeramarresi: qeramarresi,
                number: number,
                email: email
            },
            success: function (response) {
                // SweetAlert success pop-up
                Swal.fire({
                    icon: 'success',
                    title: 'Sukses',
                    text: 'Klienti u ndryshua!',
                    confirmButtonText: 'OK'
                });
            },
            error: function () {
                // SweetAlert error pop-up
                Swal.fire({
                    icon: 'error',
                    title: 'Gabim',
                    text: 'Error updating client. Please try again.',
                    confirmButtonText: 'OK'
                });
            }
        });
    });

    // Delete client
    $('.delete-client').on('click', function () {
        var clientId = $(this).data('client-id');

        // SweetAlert confirmation dialog
        Swal.fire({
            title: 'A jeni te sigurt?',
            text: 'Kjo do të fshijë klientin përherë!',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Po, fshije!',
            cancelButtonText: 'Jo, anulo!',
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {
                // Proceed with deletion
                $.ajax({
                    url: '/Client/Delete', // Ensure this URL is correct
                    type: 'POST',
                    data: { id: clientId },
                    success: function (response) {
                        // Remove the row from the table
                        $('tr:has(button[data-client-id="' + clientId + '"])').remove();

                        // SweetAlert success message
                        Swal.fire({
                            icon: 'success',
                            title: 'Klienti u fshi!',
                            text: 'Klienti është fshirë me sukses.',
                            confirmButtonText: 'OK'
                        });
                    },
                    error: function () {
                        // SweetAlert error message
                        Swal.fire({
                            icon: 'error',
                            title: 'Gabim',
                            text: 'Error deleting client. Please try again.',
                            confirmButtonText: 'OK'
                        });
                    }
                });
            }
        });
    });
});
