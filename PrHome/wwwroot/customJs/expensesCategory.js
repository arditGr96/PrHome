$(document).ready(function () {
    // Edit Expenses Category
    $('.edit-expensesCategory').on('click', function () {
        var expensesCategoryId = $(this).data('expensescategory-id');
        var name = $('#Name_' + expensesCategoryId).val();

        $.ajax({
            url: '/ExpensesCategory/Edit',
            type: 'POST',
            data: {
                id: expensesCategoryId,
                name: name
            },
            success: function () {
                Swal.fire({
                    icon: 'success',
                    title: 'Sukses!',
                    text: 'Kategoria u ndryshua me sukses!',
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

    // Delete Expenses Category
    $('.delete-expensesCategory').on('click', function () {
        var expensesCategoryId = $(this).data('expensescategory-id');

        Swal.fire({
            title: 'A jeni të sigurt?',
            text: 'Kjo do të fshijë kategorinë përgjithmonë!',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Po, fshije!',
            cancelButtonText: 'Jo, anulo!',
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    url: '/ExpensesCategory/Delete',
                    type: 'POST',
                    data: { id: expensesCategoryId },
                    success: function () {
                        $('button[data-expensescategory-id="' + expensesCategoryId + '"]').closest('tr').remove();
                        Swal.fire({
                            icon: 'success',
                            title: 'Fshirë!',
                            text: 'Kategoria është fshirë me sukses.',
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
