$(document).on('click', '.show-payment-plan', function () {
    var invoiceId = $(this).data('invoice-id');

    fetch(`/PaymentPlan/Index?id=${invoiceId}`, {
        method: 'GET',
    })
        .then(response => {
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }
            return response.text();
        })
        .then(result => {
            $('#modalPlaceholder').html(result);

            // Show the modal
            $('#paymentPlanModal').modal('show');

            $('#paymentPlanModal').on('shown.bs.modal', function () {
                // Destroy the DataTable if it already exists to prevent reinitialization errors
                if ($.fn.dataTable.isDataTable('.datatablePayment')) {
                    $('.datatablePayment').DataTable().destroy();
                }

                // Initialize DataTable
                $('.datatablePayment').DataTable({
                    dom: 'lBfrtip', // Defines the layout of the table elements (length menu, buttons, filtering, table, information, pagination)
                    buttons: [
                        {
                            extend: 'excelHtml5',
                            exportOptions: {
                                columns: ':not(:last-child)', // Exclude the last column (Komanda) from export
                                modifier: {
                                    selected: true,
                                    page: 'all'
                                },
                                format: {
                                    body: function (data, row, column, node) {
                                        return node.textContent.trim(); // Get plain text content for Excel
                                    }
                                }
                            },
                            action: function (e, dt, button, config) {
                                // Calls the original DataTables Excel export action
                                $.fn.dataTable.ext.buttons.excelHtml5.action.call(this, e, dt, button, config);
                                // Removed location.reload() as it would close the modal after export
                            }
                        },
                        {
                            extend: 'pdfHtml5',
                            text: 'PDF', 
                            exportOptions: {
                                columns: ':not(:last-child)',
                                modifier: {
                                    selected: true,
                                    page: 'all'
                                },
                                format: {
                                    body: function (data, row, column, node) {
                                        return node.textContent.trim(); // Get plain text content for PDF
                                    }
                                }
                            },
                            filename: function () {
                                // Dynamically generate filename using data from the modal
                                let ownerName = $('#infoTable tbody tr:first-child td:nth-child(1)').text().trim() || 'UnknownOwner';
                                let invoiceNum = $('#paymentPlanModal').find('[data-label="LRP nr."]').text().trim() || 'NoInvoice';
                                return `Plani i Pagesës - ${ownerName} - ${invoiceNum}`;
                            },
                            customize: function (doc) {
                                doc.pageSize = 'A4';
                                doc.pageMargins = [40, 60, 40, 60]; // [left, top, right, bottom] margins

                                // Define the header for the entire PDF document
                                doc['header'] = {
                                    columns: [
                                        {
                                            text: 'PR Home', // Company Name
                                            fontSize: 10,
                                            alignment: 'center',
                                            bold: true,
                                            margin: [0, 10, 0, 0]
                                        },
                                        {
                                            text: 'Detajet e Pagesës', // Main title for the PDF
                                            fontSize: 18,
                                            alignment: 'center',
                                            margin: [0, 10, 0, 10],
                                            bold: true
                                        }
                                    ],
                                    margin: [0, 10, 0, 10] 
                                };

                                doc.content.splice(0, doc.content.length);
                                let infoRows = [];
                                let infoHeaders = [];
                                $('#infoTable thead th').each(function () {
                                    infoHeaders.push({ text: $(this).text().trim(), fontSize: 10, bold: true, fillColor: '#2d4154', color: '#FFFFFF' });
                                });
                                infoRows.push(infoHeaders); 

                                $('#infoTable tbody tr').each(function () {
                                    let rowData = [];
                                    $(this).find('td').each(function () {
                                        let textContent = $(this).text().trim();
                                        // Special handling for the status badge content
                                        if ($(this).find('.badge').length) {
                                            textContent = $(this).find('.badge').text().trim();
                                        }
                                        rowData.push({ text: textContent, fontSize: 10 });
                                    });
                                    infoRows.push(rowData);
                                });

                                doc.content.push({
                                    table: {
                                        widths: ['*', '*', '*', '*'], 
                                        body: infoRows 
                                    },
                                    layout: {
                                        hLineWidth: function (i, node) { return 1; },
                                        vLineWidth: function (i, node) { return 1; },
                                        hLineColor: function (i, node) { return '#000'; },
                                        vLineColor: function (i, node) { return '#000'; },
                                        paddingLeft: function (i, node) { return 8; },
                                        paddingRight: function (i, node) { return 4; },
                                        paddingTop: function (i, node) { return 2; },
                                        paddingBottom: function (i, node) { return 2; },
                                        fillColor: function (rowIndex, node, columnIndex) {
                                            return rowIndex === 0 ? '#2d4154' : (rowIndex % 2 === 0 ? '#fff' : '#d3d3d3'); // Header row has a different background
                                        }
                                    },
                                    margin: [0, 20, 0, 20] // Margin after the info table
                                });

                                // --- Add Payment Plan Data Table ---
                                let paymentPlanRows = [];
                                let paymentPlanHeaders = [];
                                // Capture payment plan table headers (excluding the last column)
                                $('#paymentPlanDataTable thead th:not(:last-child)').each(function () {
                                    paymentPlanHeaders.push({ text: $(this).text().trim(), fontSize: 10, bold: true, fillColor: '#2d4154', color: '#FFFFFF' });
                                });
                                paymentPlanRows.push(paymentPlanHeaders); // Add headers as the first row

                                // Capture payment plan table body data (excluding the last column)
                                $('#paymentPlanDataTable tbody tr').each(function () {
                                    let rowData = [];
                                    $(this).find('td:not(:last-child)').each(function () { // Exclude the last td
                                        rowData.push({ text: $(this).text().trim(), fontSize: 10 });
                                    });
                                    paymentPlanRows.push(rowData);
                                });

                                // Push the constructed payment plan table to the PDF content
                                doc.content.push({
                                    table: {
                                        headerRows: 1,
                                        widths: ['auto', '*', '*', '*', '*', 'auto', '*'], // Define column widths for the payment plan table
                                        body: paymentPlanRows // Use the prepared payment plan rows
                                    },
                                    layout: {
                                        hLineWidth: function (i, node) { return 1; },
                                        vLineWidth: function (i, node) { return 1; },
                                        hLineColor: function (i, node) { return '#000'; },
                                        vLineColor: function (i, node) { return '#000'; },
                                        paddingLeft: function (i, node) { return 8; },
                                        paddingRight: function (i, node) { return 4; },
                                        paddingTop: function (i, node) { return 2; },
                                        paddingBottom: function (i, node) { return 2; },
                                        fillColor: function (rowIndex, node, columnIndex) {
                                            return rowIndex % 2 === 0 ? '#fff' : '#d3d3d3'; // Alternating row colors
                                        }
                                    },
                                    margin: [0, 10, 0, 0] // Margin after the payment plan table
                                });

                               
                            },
                            action: function (e, dt, button, config) {
                                // This ensures the default pdfHtml5 action is called AFTER customize,
                                // which will generate and download the PDF with your custom content.
                                $.fn.dataTable.ext.buttons.pdfHtml5.action.call(this, e, dt, button, config);
                            }
                        }
                    ],
                    paging: true,
                    lengthMenu: [[50, 100, 200, -1], [50, 100, 200, "All"]],
                    pageLength: 50,
                    columnDefs: [
                        { "orderable": false, "targets": [7] } // Disable ordering for the "Komanda" (Command) column
                    ]
                });
            });
        })
        .catch(error => {
            alert("An error occurred while fetching the payment plan: " + error.message);
            console.error("Fetch error:", error); // Log the error for debugging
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
