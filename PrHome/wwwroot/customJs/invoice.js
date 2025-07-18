document.addEventListener("DOMContentLoaded", function () {
    const deleteButtons = document.querySelectorAll('.delete-invoice');

    deleteButtons.forEach(function (button) {
        button.addEventListener('click', function () {
            const invoiceId = button.getAttribute('data-invoice-id');

            Swal.fire({
                title: 'A jeni të sigurt?',
                text: 'Kjo do të fshijë kontratën përgjithmonë!',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonText: 'Po, fshije!',
                cancelButtonText: 'Jo, anulo!',
                reverseButtons: true
            }).then(function (result) {
                if (result.isConfirmed) {
                    fetch('/Invoice/Delete', {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/x-www-form-urlencoded',
                            'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
                        },
                        body: `id=${encodeURIComponent(invoiceId)}`
                    })
                        .then(function (response) {
                            if (!response.ok) throw new Error('Server returned an error');

                            // Remove the row from the table
                            const row = button.closest('tr');
                            if (row) row.remove();

                            Swal.fire({
                                icon: 'success',
                                title: 'Kontrata u fshi!',
                                text: 'Kontrata është fshirë me sukses.',
                                confirmButtonText: 'OK'
                            });
                        })
                        .catch(function () {
                            Swal.fire({
                                icon: 'error',
                                title: 'Gabim',
                                text: 'Nuk mund të fshihet kontrata. Provo përsëri.',
                                confirmButtonText: 'OK'
                            });
                        });
                }
            });
        });
    });
});

  