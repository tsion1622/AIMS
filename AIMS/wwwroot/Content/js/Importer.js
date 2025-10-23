$('INPUT[type="file"]').change(function () {
    var ext = this.value.match(/\.(.+)$/)[1];
    switch (ext) {
        case 'xlsx':
        case 'csv':
            uploadFile();
            $('#previewBtn').show();
            break;
        default:
            popError('File type not allowed');
            this.value = '';
            $('#previewBtn').hide();
            $('#columns').empty();
    }
});


function uploadFile() {

    if (document.getElementById("fromFiles").files.length == 0) {
        popError('Please Select file to upload');
    }
    else {
        var formData = new FormData();
        formData.append("fromFiles", document.getElementById("fromFiles").files[0]);
        $('#columns').empty();
        $.ajax({
            cache: false,
            url: uploadURL,
            type: 'POST',
            data: formData,
            cache: false,
            dataType: 'json',
            processData: false,
            contentType: false,
            success: function (data) {
                var opts;
                $.each(data.Columns, function (key, value) {
                    opts += "<option>" + value + "</option>";
                });
                $.each(requiredFileds, function (f, d) {
                    var tr = "<tr><td>" + d + "</td><td><select class='selectedColumns' id='" + d + "'>" + opts + "</select></td></tr>";
                    $('#columns').append(tr);
                });
                $('#FileId').val(data.FileId);
                popSuccess('File upload successful. Please select the columns to match with required fields.');
            }
        });
    }
}


$('.btnUpload').on('click', function () {
    var columnMatch = [];
    $.each($('.selectedColumns'), function (i, d) {
        columnMatch.push(d.id + ":" + d.value);
    });
    var formData = new FormData();
    var preview = $(this).attr('data-preview');
    formData.append("columns", columnMatch.toString());
    formData.append("FileId", document.getElementById("FileId").value);
    formData.append("preview", preview);

    $.ajax({
        cache: false,
        url: importURL,
        type: 'POST',
        data: formData,
        cache: false,
        dataType: 'json',
        processData: false,
        contentType: false,
        success: function (data) {
            if ($.fn.DataTable.isDataTable('#tblPreview')) {
                $('#tblPreview').DataTable().destroy();
                $('#tblPreview').empty();
            }
            var Columns = [];
            var TableHeader = "<thead><tr>";
            $.each(data[0], function (key, value) {
                Columns.push({ "data": key })
                TableHeader += "<th>" + key + "</th>"
            });
            TableHeader += "</thead></tr>";
            $("#tblPreview").append(TableHeader);
            $('#tblPreview').dataTable({
                buttons: {
                    dom: {
                        button: {
                            className: 'btn btn-light'
                        }
                    },
                    buttons: []
                },
                "data": data,
                "columns": Columns
            });

            $('#modal_uploadPreview').modal('show');
        }
    });
    if (preview == 'false') {
        window.location.reload();
    }
});