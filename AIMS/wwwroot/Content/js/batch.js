$(document).ready(function () {

    $("#dv_batch").css("visibility", "visible");

    GetAcademicYears();
    GetSections();

    /* Academic Year Change (Delegated event) */
    $(document).on("change", "#AcademicYearId", function () {
        GetBatches($(this).val());
    });

    $("#BatchSectionId").on("change", function () {
        var sectionId = $(this).val();
        $.ajax({
            cache: false,
            type: "POST",
            url: "/Batches/SelectSections",
            data: { id: sectionId },
            success: function () {
                GetSections();
            },
            error: function () {
                alert("Error selecting section");
            }
        });
    });

    function GetAcademicYears() {
        $.ajax({
            type: "POST",
            url: "/Batches/GetAcademicYears",
            success: function (data) {
                $("#AcademicYearId").empty();
                var options = '<option value="">Select Academic Year</option>';

                // Use 'id' and 'name' lowercase!
                $.each(data.academicYears, function (index, item) {
                    options += `<option value="${item.id}">${item.name}</option>`;
                });

                $("#AcademicYearId").append(options);
                $("#AcademicYearId").val(data.selectedAcademicYearId);
                GetBatches(data.selectedAcademicYearId);
            }
        });
    }

    function GetBatches(yearId) {
        if (!yearId) return;
        $.ajax({
            type: "POST",
            url: "/Batches/GetBatches",
            data: { AcademicYearId: yearId },
            success: function (data) {
                $("#Tab_Batch, #Tab_Content_Batch").empty();

                $.each(data, function (index, stream) {
                    // TABS
                    $("#Tab_Batch").append(`
                    <li class="nav-item">
                        <a class="nav-link ${index === 0 ? 'active' : ''}" 
                           data-toggle="tab" href="#pane_${stream.id}">${stream.name}</a>
                    </li>`);

                    // CONTENT
                    var listItems = "";
                    if (stream.batches && stream.batches.length > 0) {
                        $.each(stream.batches, function (i, b) {
                            var sectionOpts = b.sections.map(s => `<option value="${s.id}">${s.name}</option>`).join('');

                            listItems += `
                            <li class="list-group-item">
                                <form action="/Batches/SelectBatch" method="post">
                                    <input type="hidden" name="BatchId" value="${b.id}" />
                                    <div class="row align-items-center">
                                        <div class="col-7"><strong>${b.gradeLevel} | ${b.academicYear}</strong></div>
                                        <div class="col-3"><select name="SectionId" class="form-control form-control-sm"><option value="0">All</option>${sectionOpts}</select></div>
                                        <div class="col-2 text-right"><button type="submit" class="btn btn-sm btn-success"><i class="icon-check"></i></button></div>
                                    </div>
                                </form>
                            </li>`;
                        });
                    } else {
                        listItems = '<li class="list-group-item text-muted">No batches found</li>';
                    }

                    $("#Tab_Content_Batch").append(`
                    <div class="tab-pane fade ${index === 0 ? 'show active' : ''}" id="pane_${stream.id}">
                        <ul class="list-group">${listItems}</ul>
                    </div>`);
                });
            }
        });
    }
    function GetSections() {
        $.ajax({
            cache: false,
            type: "POST",
            url: "/Batches/GetSections",
            success: function (data) {
                var options = '<option value="0">All</option>';
                var sections = data.sections || data.Sections || [];

                $.each(sections, function (index, item) {
                    var id = item.id || item.Id;
                    var name = item.name || item.Name;
                    options += '<option value="' + id + '">' + name + "</option>";
                });

                options += '<option value="-1">None</option>';
                $("#BatchSectionId").empty().append(options);
                $("#BatchSectionId").val(data.sectionId || data.SectionId);
            },
            error: function () {
                alert("Can't get section.");
            }
        });
    }
});