function openChipModal(productId) {
    fetch(`/Chip/GetChip?productId=${productId}`, {
        method: 'GET'
    })
        .then(async response => {
            if (!response.ok) {
                throw new Error("Network response was not ok");
            }
            const res = await response.text();
            $('#chipModal').html(res);
            $('#customModal').data('product-id', productId);
            $('#customModal').modal('show');
        })
        .catch(error => {
            console.error("Error loading modal:", error);
        });
}

function addChipRow() {
    // Retrieve productId from the modal's data attribute
    const productId = $('#customModal').data('product-id');

    // Check if the table exists, if not, create it
    var tableBody = document.querySelector("#chipTable tbody");
    if (!tableBody) {
        // If no table exists, create the entire table structure
        var table = document.createElement("table");
        table.className = "table table-bordered custom-table datatable";
        table.id = "chipTable";

        // Create thead
        var thead = document.createElement("thead");
        thead.className = "thead-dark";
        thead.innerHTML = `
            <tr>
                <th>Numri serik</th>
                <th>Përshkrimi</th>
                <th>Banesa</th>
                <th>Komandat</th>
            </tr>`;
        table.appendChild(thead);

        // Create tbody
        tableBody = document.createElement("tbody");
        table.appendChild(tableBody);

        // Append the table to the modal body
        document.querySelector(".modal-body").appendChild(table);
    }

    // Create a new row element
    var newRow = document.createElement("tr");

    // Set up the columns with empty inputs
    newRow.innerHTML = `
        <td>
            <input class="form-control text-center" value="" id="numriSerik" />
        </td>
        <td>
            <input class="form-control text-center" value="" id="pershkrimi" />
        </td>
        <td></td>
        <td>
            <div class="btn-group">
                <button type="button" class="btn btn-primary save-chip">Ruaj</button>
                <button type="button" class="btn btn-danger remove-chip">Hiq</button>
            </div>
        </td>
    `;

    // Append the new row to the table body
    tableBody.appendChild(newRow);

    // Add event listeners for the new buttons
    newRow.querySelector(".remove-chip").addEventListener("click", function () {
        newRow.remove();  // Remove the row when "Hiq" is clicked
    });

    newRow.querySelector(".save-chip").addEventListener("click", function () {
        // Collect the data from the input fields
        var numriSerik = newRow.querySelector("#numriSerik").value;
        var pershkrimi = newRow.querySelector("#pershkrimi").value;

        // Send the data to the backend using an AJAX call
        $.ajax({
            url: '@Url.Action("CreatePost", "Chip")',  // Adjust controller name here
            type: 'POST',
            data: {
                numriSerik: numriSerik,
                pershkrimi: pershkrimi,
                productId: productId  // Use the productId from modal's data
            },

            success: function (response) {
                alert('Row saved successfully!');
                // Optionally update the UI or reload the table
            },
            error: function (xhr, status, error) {
                console.log('Error occurred: ' + error);
            }
        });
    });
}

$(document).ready(function () {
    $('.edit-client').on('click', function () {
        var clientId = $(this).data('client-id');
        var name = $('#Name_' + clientId).val();
        var qeramarresi = $('#Qeramarresi_' + clientId).val();
        var number = $('#Number_' + clientId).val();
        var email = $('#Email_' + clientId).val();

        $.ajax({
            url: '/Client/Edit', // Ensure this URL is correct
            type: 'POST',
            data: {
                id: clientId,
                name: name,
                qeramarresi: qeramarresi,
                number: number,
                email: email
            },
            success: function (response) {
                // SweetAlert success pop-up
                Swal.fire({
                    icon: 'success',
                    title: 'Sukses',
                    text: 'Klienti u ndryshua!',
                    confirmButtonText: 'OK'
                });
            },
            error: function () {
                // SweetAlert error pop-up
                Swal.fire({
                    icon: 'error',
                    title: 'Gabim',
                    text: 'Error updating client. Please try again.',
                    confirmButtonText: 'OK'
                });
            }
        });
    });


    // Attach click event handler to delete buttons
    $(document).on('click', '.delete-chip', function () {
        var chipId = $(this).data('chip-id');
        console.log("Chip ID to delete:", chipId); // Debug log

        Swal.fire({
            title: 'A jeni te sigurt?',
            text: 'Kjo do të fshijë klientin përherë!',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Po, fshije!',
            cancelButtonText: 'Jo, anulo!',
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    url: '/Chip/Delete', // Ensure this is the correct URL
                    type: 'POST',
                    data: { id: chipId },
                    success: function (response) {
                        $('tr:has(button[data-chip-id="' + chipId + '"])').remove();
                        Swal.fire({
                            icon: 'success',
                            title: 'Cipi u fshi!',
                            text: 'Cip është fshirë me sukses.',
                            confirmButtonText: 'OK'
                        });
                    },
                    error: function (xhr) {
                        console.error(xhr.responseText);
                        Swal.fire({
                            icon: 'error',
                            title: 'Gabim',
                            text: 'Gabim në fshirjen e Cipit. Ju lutem, provoni përsëri.',
                            confirmButtonText: 'OK'
                        });
                    }
                });
            }
        });
    });

});
