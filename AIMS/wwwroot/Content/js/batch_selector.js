//let showSectionSelector = false;
//let showBatchSelector = false;
//function setBatchSelector() {
  
//   showBatchSelector = true;
//}
//function setSectionSelector() {
//    showSectionSelector = true;
//}
function GetAcademicPrograms() {
    $("#tblAcademicProgram").empty();
    let departmentName = $("#departmentName").val() != null ? $("#departmentName").val() : "";
    $.ajax({
        url: '/DataAccess/GetAcademicPrograms',
        data: { 'departmentName': departmentName },
        async: false,
        success: function (data) {
            $(data).each(function (index, item) {
                let tr = `
                         <tr class="parent" data-toggle="collapse" data-target="#child_${item.id}">
                             <td class="font-weight-bold">
                                 <i class="icon-plus22 mr-1"></i>  ${item.department}
                             </td>
                             <td class="text-right">
                                 <span class="badge badge-pill bg-info-600">
                                     ${item.program}
                                 </span>
                             </td>
                         </tr>
                         <tr id="child_${item.id}" class="collapse p-0">
                             <td colspan="2" class="p-0">
                                 <ul class="navbar font-weight-bold" style="list-style-type:none" id="academicProgram_${item.id}"> </ul>
                             </td>
                         </tr>`;

                $("#tblAcademicProgram").append(tr);

                $(item.campuses).each(function (i, c) {
                    let campus = `<li class="nav-item">
                                         <a class="nav-link text-info-800" href="#" onclick="GetBatches('${c.id}')">${c.name}</a>
                                    </li>`;
                    $("#academicProgram_" + item.id).append(campus);
                })
            });
        }
    });
}
function GetBatches(id) {
    $("#tblBatchs tbody").empty();
    let batchName = $("#batchName").val() != null ? $("#batchName").val() : "";
    $.ajax({
        url: '/DataAccess/GetBatches',
        data: { 'academicProgramId': id, 'batchName': batchName },
        async: false,
        success: function (data) {
            let count = 1;
            $(data).each(function (index, item) {
                let tr = `
                              <tr>
                                  <th>${count}</th>
                                  <th>
                                       <a href="#" class="text-info-800" onclick="SelectBatch('${item.id}')">
                                             ${item.fiscalYear}
                                       </a>
                                  </th>
                                  <th>${item.program}</th>
                                  <th>${item.admissionType}</th>
                                  <th>${item.batchType}</th>
                                  <th class="text-right">
                                      
                                  </th>
                              </tr>
                        `;
                //<button type ="button" class="btn btn-outline-success btn-sm" onclick="SelectBatch('${item.id}')">
                //    <i class="icon-check2"></i> Select
                //</button>
                count++;
                $("#tblBatchs tbody").append(tr);
            });
        }
    });
}

function SelectBatch(id) {
    $.ajax({
        url: '/DataAccess/SelectBatch',
        data: { 'id': id },
        async: false,
        success: function (data) {
            location.reload();
        }
    });
}
function GetSections() {
    $.ajax({
        url: '/DataAccess/GetSections',
        async: false,
        success: function (data) {
            $("#section_selector").empty();
            $(data).each(function (index, item) {
                let option = `<option value="${item.id}">${item.name}</option>`;
                $("#section_selector").append(option);
            });
        }
    });
}

function selectSection() {
    let section = $("#section_selector").val();
    $.ajax({
        url: '/DataAccess/SelectSection',
        data: { 'section': section },
        async: false,
        success: function (data) {
            location.reload();
        }
    });
}

//$(document).ready(function () {

//    if (showBatchSelector == true) {
//        $("#batchSelector").show();

//        if (showSectionSelector == true)
//        {
//            $("#sectionSelector").show();
//        }
//        else
//        {
//            $("#sectionSelector").hide();
//        }
//    }
//    else
//    {
//        $("#batchSelector").hide();
//    }
//});

$(document).ready(function () {
    if (typeof showBatchSelector !== "undefined" && showBatchSelector == true) {
        $("#batchSelector").show();
    } else {
        $("#batchSelector").hide();
    }

    if (typeof showSectionSelector !== "undefined" && showSectionSelector == true) {
        $("#sectionSelector").show();
    } else {
        $("#sectionSelector").hide();
    }
});


