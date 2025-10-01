var dataTable;

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Company/GetAll",
            "type": "GET",
            "datatype": "json",
            "dataSrc": "data"   // 👈 Tells DataTables to use the "data" array from JSON
        },
        "columns": [
            { data: "name", width: "20%" },
            { data: "streetAddress", width: "20%" },
            { data: "city", width: "15%" },
            { data: "state", width: "15%" },
            { data: "phoneNumber", width: "15%" },
            {
                data: "id",
                render: function (data) {
                    return `
                        <div class="btn-group" role="group">
                            <a href="/Company/Upsert/${data}" class="btn btn-primary mx-1">
                                <i class="bi bi-pencil-square"></i> Edit
                            </a>
                            <a onClick=Delete('/Company/Delete/${data}') class="btn btn-danger mx-1">
                                <i class="bi bi-trash-fill"></i> Delete
                            </a>
                        </div>`;
                }, width: "15%"
            }
        ]
    });
}

$(document).ready(function () {
    loadDataTable();
});
