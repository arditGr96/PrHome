
function openDateModal(invoiceId) {
    fetch(`/PaymentPlan/LoadPayPlanStartAndEndDatePartial?invoiceId=${invoiceId}`, {
        method: 'GET'
    })
        .then(async response => {
            const res = await response.text();
            $('#dateModal').html(res);  // Insert the loaded partial into the modal container
            $('#customModal').modal('show');  // Show the modal
        })
        .catch(error => {
            console.error("Error loading modal:", error);
        });
}
function ChangeDatesFunction(e) {
    const form = e.closest('form');
    const formData = new FormData(form);
    const formFields = Object.fromEntries(formData.entries());
}


$(document).ready(function () {
    // Edit Payment
    $('.edit-payment').on('click', function () {
        var paymentId = $(this).data('payment-id');
        var kategoria = $('#Kategoria_' + paymentId).val();
        var meterKatror = $('#MetraKatror_' + paymentId).val();
        var shuma = $('#Shuma_' + paymentId).val();

        // Proceed with the edit via AJAX
        $.ajax({
            url: '/Payment/Edit',
            type: 'POST',
            data: {
                id: paymentId,
                kategoria: kategoria,
                meterKatror: meterKatror,
                shuma: parseFloat(shuma) // Ensure 'shuma' is passed as a float
            },
            success: function (response) {
                // SweetAlert success message
                Swal.fire({
                    icon: 'success',
                    title: 'Sukses!',
                    text: 'Pagesa u ndryshua me sukses!',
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

    // Delete Payment
    $('.delete-payment').on('click', function () {
        var paymentId = $(this).data('payment-id');

        // SweetAlert confirmation dialog
        Swal.fire({
            title: 'A jeni të sigurt?',
            text: 'Kjo do të fshijë llojin e pagesës përgjithmonë!',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Po, fshije!',
            cancelButtonText: 'Jo, anulo!',
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {
                // Proceed with the deletion via AJAX
                $.ajax({
                    url: '/Payment/Delete',
                    type: 'POST',
                    data: { id: paymentId },
                    success: function (response) {
                        // Remove the row from the table
                        $('tr:has(button[data-payment-id="' + paymentId + '"])').remove();

                        // SweetAlert success message
                        Swal.fire({
                            icon: 'success',
                            title: 'Pagesa u fshi!',
                            text: 'Pagesa është fshirë me sukses.',
                            confirmButtonText: 'OK'
                        });
                    },
                    error: function () {
                        // SweetAlert error message
                        Swal.fire({
                            icon: 'error',
                            title: 'Gabim!',
                            text: 'Error deleting payment. Ju lutem provoni përsëri.',
                            confirmButtonText: 'OK'
                        });
                    }
                });
            }
        });
    });
});
