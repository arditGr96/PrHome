    $(document).ready(function () {
        // Edit Expenses
        $('.edit-expenses').on('click', function () {
            var id = $(this).data('expenses-id');
            var name = $('#Descripton_' + id).val();
            var amount = $('#Amount_' + id).val();
            var date = $('#Date_' + id).val();
            var categoryName = $('#ExpensesCategory_' + id).val(); // optional, if needed
            var isPaid = $('#IsPaid_' + id).is(':checked');

            var categoryId = 1; 

            $.ajax({
                url: '/Expenses/Edit',
                type: 'POST',
                data: {
                    id: id,
                    name: name,
                    amount: amount,
                    date: date,
                    categoryId: categoryId,
                    isPaid: isPaid
                },
                success: function (response) {
                    Swal.fire({
                        icon: response.success ? 'success' : 'error',
                        title: response.success ? 'Sukses!' : 'Gabim!',
                        text: response.message,
                        confirmButtonText: 'OK'
                    });
                },
                error: function () {
                    Swal.fire({
                        icon: 'error',
                        title: 'Gabim!',
                        text: 'Ndodhi një gabim gjatë ndryshimit.',
                        confirmButtonText: 'OK'
                    });
                }
            });
        });

    // Delete Expenses
    $('.delete-expenses').on('click', function () {
            var id = $(this).data('expenses-id');

    Swal.fire({
        title: 'A jeni të sigurt?',
    text: 'Kjo do të fshijë shpenzimin përgjithmonë!',
    icon: 'warning',
    showCancelButton: true,
    confirmButtonText: 'Po, fshije!',
    cancelButtonText: 'Jo, anulo!',
    reverseButtons: true
            }).then((result) => {
                if (result.isConfirmed) {
        $.ajax({
            url: '/Expenses/Delete',
            type: 'POST',
            data: { id: id },
            success: function () {
                $('button[data-expenses-id="' + id + '"]').closest('tr').remove();
                Swal.fire({
                    icon: 'success',
                    title: 'Fshirë!',
                    text: 'Shpenzimi është fshirë me sukses.',
                    confirmButtonText: 'OK'
                });
            },
            error: function () {
                Swal.fire({
                    icon: 'error',
                    title: 'Gabim!',
                    text: 'Ndodhi një gabim gjatë fshirjes.',
                    confirmButtonText: 'OK'
                });
            }
        });
                }
            });
        });
    });
