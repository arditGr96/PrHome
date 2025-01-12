$(document).on('click', '.show-payment-plan', function () {
    var invoiceId = $(this).data('invoice-id');

    // Make a fetch request to the PaymentPlanController's Index action
    fetch(`/PaymentPlan/Index?id=${invoiceId}`, {  // Corrected 'id' to 'invoiceId'
        method: 'GET',
    })
        .then(response => {
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }
            return response.text();  // Parse the response as text (HTML)
        })
        .then(result => {
            $('#modalPlaceholder').html(result);  // Load HTML content into modal placeholder

            // Show the modal
            $('#paymentPlanModal').modal('show');

            // Ensure the DataTable is initialized after content is loaded
            $('#paymentPlanModal').on('shown.bs.modal', function () {
                // Destroy the DataTable if it already exists
                if ($.fn.dataTable.isDataTable('.datatablePayment')) {
                    $('.datatablePayment').DataTable().destroy();  // Destroy existing instance
                }

                // Initialize DataTable
                $('.datatablePayment').DataTable({
                    dom: 'lBfrtip',
                    buttons: [
                        {
                            extend: 'excelHtml5',
                            exportOptions: {
                                columns: ':not(:last-child)',
                                modifier: {
                                    selected: true,
                                    page: 'all'
                                },
                                format: {
                                    body: function (data, row, column, node) {
                                        return node.textContent.trim();
                                    }
                                }
                            },
                            action: function (e, dt, button, config) {
                                $.fn.dataTable.ext.buttons.excelHtml5.action.call(this, e, dt, button, config);
                                location.reload();
                            }
                        },
                        {
                            extend: 'pdfHtml5',
                            exportOptions: {
                                columns: ':not(:last-child)',
                                modifier: {
                                    selected: true,
                                    page: 'all'
                                },
                                format: {
                                    body: function (data, row, column, node) {
                                        return node.textContent.trim();
                                    }
                                }
                            },
                            action: function (e, dt, button, config) {
                                $.fn.dataTable.ext.buttons.pdfHtml5.action.call(this, e, dt, button, config);
                                location.reload();
                            }
                        }
                    ],
                    paging: true,
                    lengthMenu: [[50, 100, 200, -1], [50, 100, 200, "All"]],
                    pageLength: 50
                });
            });
        })
        .catch(error => {
            alert("An error occurred while fetching the payment plan: " + error.message);
        });

});



document.addEventListener('click', function (event) {
    // Check if the clicked element has the class 'show-pay-plan'
    if (event.target.classList.contains('show-pay-plan')) {
        var invoiceId = event.target.getAttribute('data-invoice-id');

        if (!invoiceId) {
            alert('Invoice ID is missing or invalid.');
            return;
        }

        fetch(`/PaymentPlan/GetPayment?invoiceId=${invoiceId}`, {
            method: 'GET',
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error('Network response was not ok: ' + response.statusText);
                }
                return response.text();
            })
            .then(result => {
                document.getElementById('modalPlaceholder').innerHTML = result;

                var paymentPlanModal = document.getElementById('payPlanModal');
                if (paymentPlanModal) {
                    var modal = new bootstrap.Modal(paymentPlanModal);
                    modal.show();
                } else {
                    alert('Modal element not found in the fetched content.');
                }
            })
            .catch(error => {
                console.error('An error occurred:', error);
                alert("An error occurred while fetching the payment plan: " + error.message);
            });
    }
});
