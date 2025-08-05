// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
$(document).ready(function () {
    // Initialize DataTables
    if ($.fn.DataTable) {
        $('.table').DataTable({
            "pageLength": 25,
            "order": [[0, "asc"]],
            "language": {
                "search": "Search:",
                "lengthMenu": "Show _MENU_ entries per page",
                "info": "Showing _START_ to _END_ of _TOTAL_ entries",
                "infoEmpty": "Showing 0 to 0 of 0 entries",
                "infoFiltered": "(filtered from _MAX_ total entries)",
                "paginate": {
                    "first": "First",
                    "last": "Last",
                    "next": "Next",
                    "previous": "Previous"
                }
            },
            "responsive": true
        });
    }

    // Auto-hide alerts after 5 seconds
    setTimeout(function () {
        $('.alert').fadeOut('slow');
    }, 5000);

    // Confirm delete actions
    $('form[asp-action="Delete"]').on('submit', function (e) {
        if (!confirm('Are you sure you want to delete this item? This action cannot be undone.')) {
            e.preventDefault();
        }
    });

    // Confirm status toggle actions
    $('form[asp-action="ToggleStatus"]').on('submit', function (e) {
        if (!confirm('Are you sure you want to change the status of this item?')) {
            e.preventDefault();
        }
    });

    // Product code validation
    $('#Code').on('blur', function () {
        var code = $(this).val();
        var id = $('#Id').val();
        if (code) {
            $.post('/Products/CheckProductCode', { code: code, id: id })
                .done(function (data) {
                    if (!data.exists) {
                        $('#Code').addClass('is-invalid');
                        if (!$('#code-error').length) {
                            $('#Code').after('<div class="invalid-feedback" id="code-error">Product code must be unique.</div>');
                        }
                    } else {
                        $('#Code').removeClass('is-invalid');
                        $('#code-error').remove();
                    }
                });
        }
    });

    // Unit name validation
    $('#Name').on('blur', function () {
        var name = $(this).val();
        var id = $('#Id').val();
        if (name) {
            $.post('/Units/CheckUnitName', { name: name, id: id })
                .done(function (data) {
                    if (!data.exists) {
                        $('#Name').addClass('is-invalid');
                        if (!$('#name-error').length) {
                            $('#Name').after('<div class="invalid-feedback" id="name-error">Unit name must be unique.</div>');
                        }
                    } else {
                        $('#Name').removeClass('is-invalid');
                        $('#name-error').remove();
                    }
                });
        }
    });

    // Vendor PAN validation
    $('#PAN').on('blur', function () {
        var pan = $(this).val();
        var id = $('#Id').val();
        if (pan) {
            $.post('/Vendors/CheckPAN', { pan: pan, id: id })
                .done(function (data) {
                    if (!data.exists) {
                        $('#PAN').addClass('is-invalid');
                        if (!$('#pan-error').length) {
                            $('#PAN').after('<div class="invalid-feedback" id="pan-error">PAN number must be unique.</div>');
                        }
                    } else {
                        $('#PAN').removeClass('is-invalid');
                        $('#pan-error').remove();
                    }
                });
        }
    });

    // Invoice number validation
    $('#InvoiceNumber').on('blur', function () {
        var invoiceNumber = $(this).val();
        var id = $('#Id').val();
        if (invoiceNumber) {
            $.post('/Purchases/CheckInvoiceNumber', { invoiceNumber: invoiceNumber, id: id })
                .done(function (data) {
                    if (!data.exists) {
                        $('#InvoiceNumber').addClass('is-invalid');
                        if (!$('#invoice-error').length) {
                            $('#InvoiceNumber').after('<div class="invalid-feedback" id="invoice-error">Invoice number must be unique.</div>');
                        }
                    } else {
                        $('#InvoiceNumber').removeClass('is-invalid');
                        $('#invoice-error').remove();
                    }
                });
        }
    });

    // Stock validation for sales
    $('#ProductId, #UnitId, #Quantity').on('change blur', function () {
        var productId = $('#ProductId').val();
        var unitId = $('#UnitId').val();
        var quantity = $('#Quantity').val();

        if (productId && unitId && quantity) {
            $.post('/Sales/GetCurrentStock', { productId: productId, unitId: unitId })
                .done(function (data) {
                    var currentStock = data.currentStock;
                    var requestedQuantity = parseFloat(quantity);

                    if (requestedQuantity > currentStock) {
                        $('#Quantity').addClass('is-invalid');
                        if (!$('#quantity-error').length) {
                            $('#Quantity').after('<div class="invalid-feedback" id="quantity-error">Insufficient stock. Available: ' + currentStock + '</div>');
                        }
                    } else {
                        $('#Quantity').removeClass('is-invalid');
                        $('#quantity-error').remove();
                    }
                });
        }
    });

    // Calculate total amount for purchases and sales
    $('#Quantity, #Price').on('input', function () {
        var quantity = parseFloat($('#Quantity').val()) || 0;
        var price = parseFloat($('#Price').val()) || 0;
        var total = quantity * price;
        $('#TotalAmount').val(total.toFixed(2));
    });

    // Form validation
    $('form').on('submit', function () {
        var isValid = true;

        // Check for invalid fields
        $(this).find('.is-invalid').each(function () {
            isValid = false;
        });

        if (!isValid) {
            alert('Please correct the errors before submitting.');
            return false;
        }
    });

    // Tooltip initialization
    if ($.fn.tooltip) {
        $('[data-toggle="tooltip"]').tooltip();
    }

    // Popover initialization
    if ($.fn.popover) {
        $('[data-toggle="popover"]').popover();
    }

    // Date picker initialization
    if ($.fn.datepicker) {
        $('.datepicker').datepicker({
            format: 'yyyy-mm-dd',
            autoclose: true,
            todayHighlight: true
        });
    }

    // Select2 initialization for dropdowns
    if ($.fn.select2) {
        $('.select2').select2({
            placeholder: "Select an option",
            allowClear: true
        });
    }

    // Print functionality
    $('.btn-print').on('click', function () {
        window.print();
    });

    // Export functionality
    $('.btn-export').on('click', function () {
        var table = $($(this).data('table')).DataTable();
        var data = table.data().toArray();

        // Convert to CSV
        var csv = '';
        var headers = [];

        // Get headers
        table.columns().every(function () {
            headers.push($(this.header()).text().trim());
        });

        csv += headers.join(',') + '\n';

        // Get data
        data.forEach(function (row) {
            csv += row.join(',') + '\n';
        });

        // Download CSV
        var blob = new Blob([csv], { type: 'text/csv' });
        var url = window.URL.createObjectURL(blob);
        var a = document.createElement('a');
        a.href = url;
        a.download = 'export.csv';
        a.click();
        window.URL.revokeObjectURL(url);
    });

    // Chart.js global configuration
    if (typeof Chart !== 'undefined') {
        Chart.defaults.global.responsive = true;
        Chart.defaults.global.maintainAspectRatio = false;
        Chart.defaults.global.defaultFontFamily = "'Nunito', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif";
        Chart.defaults.global.defaultFontSize = 11;
        Chart.defaults.global.defaultFontColor = '#858796';
        Chart.defaults.global.defaultFontStyle = 'bold';
        Chart.defaults.global.defaultFontColor = '#858796';
    }

    // Sidebar toggle for mobile
    $('.sidebar-toggle').on('click', function () {
        $('.sidebar').toggleClass('toggled');
    });

    // Dropdown menu functionality
    $('.dropdown-toggle').on('click', function (e) {
        e.preventDefault();
        $(this).next('.dropdown-menu').toggle();
    });

    // Close dropdowns when clicking outside
    $(document).on('click', function (e) {
        if (!$(e.target).closest('.dropdown').length) {
            $('.dropdown-menu').hide();
        }
    });

    // Modal functionality
    $('.modal').on('show.bs.modal', function () {
        // Reset form when modal opens
        $(this).find('form')[0].reset();
        $(this).find('.is-invalid').removeClass('is-invalid');
        $(this).find('.invalid-feedback').remove();
    });

    // Tab functionality
    $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
        // Refresh charts when tab is shown
        if (typeof Chart !== 'undefined') {
            Chart.instances.forEach(function (instance) {
                instance.resize();
            });
        }
    });

    // Auto-refresh functionality
    if ($('.auto-refresh').length) {
        setInterval(function () {
            location.reload();
        }, 300000); // Refresh every 5 minutes
    }

    // Keyboard shortcuts
    $(document).keydown(function (e) {
        // Ctrl/Cmd + N for new item
        if ((e.ctrlKey || e.metaKey) && e.keyCode === 78) {
            e.preventDefault();
            $('.btn-primary[href*="Create"]').click();
        }

        // Ctrl/Cmd + S for save
        if ((e.ctrlKey || e.metaKey) && e.keyCode === 83) {
            e.preventDefault();
            $('form').submit();
        }

        // Ctrl/Cmd + F for search
        if ((e.ctrlKey || e.metaKey) && e.keyCode === 70) {
            e.preventDefault();
            $('.dataTables_filter input').focus();
        }
    });

    // Loading indicators
    $('form').on('submit', function () {
        $(this).find('button[type="submit"]').prop('disabled', true).html('<i class="fas fa-spinner fa-spin"></i> Saving...');
    });

    // Success message auto-hide
    $('.alert-success').delay(3000).fadeOut();

    // Error message auto-hide
    $('.alert-danger').delay(5000).fadeOut();
});
