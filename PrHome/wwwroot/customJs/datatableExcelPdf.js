
document.addEventListener('DOMContentLoaded', () => {
    try {
        $('.datatable').DataTable({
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
                                if (node.querySelector('.mobile-only')) {
                                    node.querySelector('.mobile-only').remove();
                                }
                                if (node.querySelector(".asd")) {
                                    node.querySelector(".asd").remove();
                                }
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
    } catch (error) {
        console.error('Error:', error);
    }
});