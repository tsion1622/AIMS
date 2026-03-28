$(document).ready(function () {

    $("#dv_batch").css("visibility", "visible");

    GetAcademicYears();
    GetSections();


    /* Academic Year Change */
    $("#AcademicYearId").on("change", function () {
        GetBatches($("#AcademicYearId").val());
    });


    /* Section Change */
    $("#BatchSectionId").on("change", function () {

        var sectionId = $("#BatchSectionId").val();

        $.ajax({
            cache: false,
            type: "POST",
            url: "/Batches/SelectSections",
            async: false,
            data: { id: sectionId },

            success: function (data) {
                $("#BatchSectionId").val(data);
            },

            error: function () {
                alert("errr61hg");
            }
        });

        location.reload();
    });


    /* Get Academic Years */
    function GetAcademicYears() {

        $.ajax({
            cache: false,
            type: "POST",
            url: "/Batches/GetAcademicYears",
            async: false,

            success: function (data) {

                var options = "";

                $.each(data.academicYears, function (index, item) {
                    options += '<option value="' + item.Id + '">' + item.Name + "</option>";
                });

                $("#AcademicYearId").append(options);
                $("#AcademicYearId").val(data.SelectedAcademicYearId);

                GetBatches(data.SelectedAcademicYearId);
            },

            error: function () {
                alert("Academic year not found");
            }
        });
    }



    /* Get Batches */
    function GetBatches(AcademicYearId) {

        $("#Tab_Batch").empty();
        $("#Tab_Content_Batch").empty();

        $.ajax({
            cache: false,
            type: "POST",
            url: "/Batches/GetBatches",
            async: false,
            data: { AcademicYearId: AcademicYearId },

            success: function (data) {

                /* Create Tabs */
                var stream = "";

                $.each(data, function (index, item) {

                    stream +=
                        '<li class="nav-item">' +
                        '<a class="nav-link" id="' + item.id + '-tab" data-toggle="tab" href="#app_' + item.id + '" role="tab">' +
                        item.name +
                        "</a></li>";
                });

                $("#Tab_Batch").append(stream);


                /* Create Tab Content */
                $.each(data, function (index, stream) {

                    var tabPane =
                        '<div class="tab-pane" id="app_' + stream.id + '" role="tabpanel">' +
                        '<ul class="list-group list-group-unbordered">';

                    $.each(stream.batches, function (index, batch) {

                        var sections = "";

                        $.each(batch.sections, function (index, section) {
                            sections += `<option value="${section.id}">${section.name}</option>`;
                        });

                        sections += `<option value="">None</option>`;

                        tabPane +=
                            `<li class="list-group-item">
                                <form action="/Batches/SelectBatch" method="post">

                                    <div class="row">

                                        <div class="col-md-7">
                                            <input type="hidden" name="BatchId" value="${batch.id}" />
                                            <strong>
                                                ${batch.gradeLevel} | ${batch.academicYear} | ${stream.name}
                                            </strong>
                                        </div>

                                        <div class="col-md-3">
                                            <span class="float-right text-muted text-sm">

                                                <select id="SectionId" name="SectionId">
                                                    <option value="">All</option>
                                                    ${sections}
                                                </select>

                                            </span>
                                        </div>

                                        <div class="col-md-2">

                                            <button type="submit" class="btn btn-sm btn-outline-success">
                                                <i class="icon-check"></i>
                                            </button>

                                        </div>

                                    </div>

                                </form>
                            </li>`;
                    });

                    tabPane += "</ul></div>";

                    $("#Tab_Content_Batch").append(tabPane);

                });

            },

            error: function () {
                alert("error 2");
            }

        });
    }



    /* Get Sections */
    function GetSections() {

        $.ajax({
            cache: false,
            type: "POST",
            url: "/Batches/GetSections",
            async: false,

            success: function (data) {

                var options = '<option value="0">All</option>';

                $.each(data.sections, function (index, item) {
                    options += '<option value="' + item.id + '">' + item.name + "</option>";
                });

                options += '<option value="-1">None</option>';

                $("#BatchSectionId").empty().append(options);
                $("#BatchSectionId").val(data.sectionId);
            },

            error: function () {
                alert("Can't get section.");
            }
        });
    }

});