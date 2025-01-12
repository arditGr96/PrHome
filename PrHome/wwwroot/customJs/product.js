$(document).ready(function () {
    // Edit Product
    $('.edit-product').on('click', function () {
        var productId = $(this).data('product-id');
        var bloku = $('#Bloku_' + productId).val();
        var nrBaneses = $('#NrBaneses_' + productId).val(); // corresponds to numberOfFloors in C#
        var kati = $('#Kati_' + productId).val();
        var siperfaqja = $('#Siperfaqja_' + productId).val();

        $.ajax({
            url: '/Product/Edit',
            type: 'POST',
            data: {
                id: productId,
                bloku: bloku,
                nrBaneses: nrBaneses,
                kati: kati,
                siperfaqja: siperfaqja
            },
            success: function (response) {
                // SweetAlert success message
                Swal.fire({
                    icon: 'success',
                    title: 'Sukses!',
                    text: 'Banesa u ndryshua me sukses!',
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

    // Delete Product
    $('.delete-product').on('click', function () {
        var productId = $(this).data('product-id');

        // SweetAlert confirmation dialog
        Swal.fire({
            title: 'A jeni të sigurt?',
            text: 'Kjo do të fshijë banesën përgjithmonë!',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Po, fshije!',
            cancelButtonText: 'Jo, anulo!',
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {
                // Proceed with the deletion via AJAX
                $.ajax({
                    url: '/Product/Delete',
                    type: 'POST',
                    data: { id: productId },
                    success: function (response) {
                        // Remove the row from the table
                        $('tr:has(button[data-product-id="' + productId + '"])').remove();

                        // SweetAlert success message
                        Swal.fire({
                            icon: 'success',
                            title: 'Banesa u fshi!',
                            text: 'Banesa është fshirë me sukses.',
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
