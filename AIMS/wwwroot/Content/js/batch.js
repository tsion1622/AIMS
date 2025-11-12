$(document).ready(function () {
    $("#dv_batch").css('visibility', 'visible');

    GetAcademicYears();

    GetSections();

    $("#AcademicYearId").on("change",function () {
        GetBatches($("#AcademicYearId").val());
    });

    $("#BatchSectionId").on("change",function () {
        var BatchSectionId = $("#BatchSectionId").val();
        $.ajax({
            cache: false,
            type: 'POST',
            url: '/Batches/SelectSections',
            async: false,
            data: { "id": BatchSectionId },
            success: function (data) {
                $("#BatchSectionId").val(data);
            },
            error: function () {
                alert("errr61hg");
            }
        });
        location.reload();
    });

    function GetAcademicYears() {

        $.ajax({
            cache: false,
            type: 'POST',
            url: '/Batches/GetAcademicYears',
            async: false,
            success: function (data) {
                var options = "";
                $.each(data.academicYears, function (index, item) {
                    options = options + '<option value="' + item.Id + '"> ' + item.Name + '</option>';
                })
                $("#AcademicYearId").append(options);
                $("#AcademicYearId").val(data.SelectedAcademicYearId);
                GetBatches(data.SelectedAcademicYearId);
            },
            error: function () {
                alert("error 1");
            }
        });
    }

    function GetBatches(AcademicYearId) {

        $("#Tab_Batch").empty();
        $("#Tab_Content_Batch").empty();
        $.ajax({
            cache: false,
            type: 'POST',
            url: '/Batches/GetBatches',
            async: false,
            data: { 'AcademicYearId': AcademicYearId },
            success: function (data) {

                var stream = "";
                $.each(data, function (index, item) {
                    stream = stream + '<li class="nav-item"><a class="nav-link" id="' + item.Id + '-tab" data-toggle="tab" href="#app_' + item.Id + '" role="tab" aria-controls="' + item.Name + '" aria-selected="true">' + item.Name + '</a></li>';
                })

                $("#Tab_Batch").append(stream);

                var tab_pane = "";

                $.each(data, function (index, stream) {
                    tab_pane = tab_pane +
                        '<div class="tab-pane" id="app_' + stream.Id + '" role="tabpanel" aria-labelledby="' + stream.Id + '-tab">' +
                        '<ul class="list-group list-group-unbordered">';
                    var list_group_item = "";
                    $.each(stream.batches, function (index, batch) {
                        list_group_item = list_group_item +
                            '<li class="list-group-item">' +
                            '<form action="/Batches/SelectBatch" method="post">' +
                            '<div class="row">' +
                            '<div class="col-md-7">' +
                            '<input type="hidden" id="BatchId" name="BatchId" value="' + batch.Id + '" />' +
                            '<strong>' + batch.GradeLevel + ' | ' + batch.AcademicYear + ' | ' + stream.Name +
                            '</strong>' +
                            '</div>' +
                            '<div class="col-md-3">' +
                            '<span class="float-right text-muted text-sm">' +
                            '<select id="SectionId" name="SectionId" class="form-control">' +
                            '<option value="">' +
                            'All' +
                            '</option>';
                        var sections = "";
                        $.each(batch.sections, function (index, section) {
                            sections = sections + '<option value="' + section.Id + '">' + section.Name + '</option>';
                        })
                        sections = sections +
                            '<option value="">' +
                            'None' +
                            '</option>' +
                            '</select>' +
                            '</span>' +
                            '</div>' +
                            '<div class="col-md-2">' +
                            '<button type="submit" class="btn btn btn-outline-success">' +
                            '<i class="fas fa-check"></i>' +
                            '</button>' +
                            '</div>' +
                            '</div>' +
                            '</li ></form> ';
                        list_group_item = list_group_item + sections;
                    })
                    tab_pane = tab_pane + list_group_item +
                        '</ul>' +
                        '</div >';

                    $("#Tab_Content_Batch").append(tab_pane);
                })
            },
            error: function () {
                alert("error 2");
            }
        });
    }

    function GetSections() {
        $.ajax({
            cache: false,
            type: 'POST',
            url: '/Batches/GetSections',
            async: false,
            success: function (data) {
                var options = '<option value="0">All</option>';
                $.each(data.sections, function (index, item) {
                    options = options + '<option value="' + item.Id + '"> ' + item.Name + '</option>';
                })
                options = options + '<option value="-1">None</option>';
                $("#BatchSectionId").append(options);
                $("#BatchSectionId").val(data.SectionId);
            },
            error: function () {
                alertify.error("Can't get section.");
            }
        });
    }

//    show_modal_batch();
//    function show_modal_batch() {
//        if (@Session["BatchId"] == '') {
//    $('#modal_batch').modal({ backdrop: 'static', keyboard: false });
//    $('#modal_batch').modal('show');
//}
//        }
});