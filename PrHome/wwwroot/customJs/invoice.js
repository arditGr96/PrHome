$(document).ready(function () {
    // Delete invoice functionality
    $('.delete-invoice').on('click', function () {
        var invoiceId = $(this).data('invoice-id');

        // SweetAlert confirmation dialog
        Swal.fire({
            title: 'A jeni të sigurt?',
            text: 'Kjo do të fshijë kontratën përgjithmonë!',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Po, fshije!',
            cancelButtonText: 'Jo, anulo!',
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {
                // Proceed with deletion if confirmed
                $.ajax({
                    url: '/Invoice/Delete', // Ensure this URL is correct
                    type: 'POST',
                    data: { id: invoiceId },
                    success: function (response) {
                        // Remove the row from the table
                        $('tr:has(button[data-invoice-id="' + invoiceId + '"])').remove();

                        // SweetAlert success message
                        Swal.fire({
                            icon: 'success',
                            title: 'Kontrata u fshi!',
                            text: 'Kontrata është fshirë me sukses.',
                            confirmButtonText: 'OK'
                        });
                    },
                    error: function () {
                        // SweetAlert error message
                        Swal.fire({
                            icon: 'error',
                            title: 'Gabim',
                            text: 'Error deleting the contract. Please try again.',
                            confirmButtonText: 'OK'
                        });
                    }
                });
            }
        });
    });
});
