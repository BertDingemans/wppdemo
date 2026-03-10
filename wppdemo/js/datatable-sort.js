// JavaScript Document

//$(document).ready(docStart);

//function docStart() {
//    logging_paging_and_sorting();
//    verwijsindex_paging_and_sorting();

//    var dontSort = [];
//    var id = "#large";

//    $(id + ' thead th').each(function () {
//        if ($(this).hasClass('date')) {
//            dontSort.push({ "sType": "date-euro" });
//        }
//    });
//};

function logging_paging_and_sorting(contentBase) {
    var lTable = $('#loggingtable').dataTable({
        "sPaginationType": "full_numbers",
        "oLanguage": {
            "sUrl": contentBase + "datatables.logging.nl.txt"
        },
        "bLengthChange": false,
        "bFilter": false,
        "iDisplayLength": 10,
        "aaSorting": [[3, "desc"]],
        "bStateSave": true,
        "fnStateSave": function (oSettings, oData) {
            try {
                localStorage.setItem('loggingtable', JSON.stringify(oData));
            } catch (e) {
            }
        },
        "fnStateLoad": function (oSettings) {
            try {
                return JSON.parse(localStorage.getItem('loggingtable'));
            } catch (e) {
                return false;
            }
            
        },
        "aoColumns": [
                null, null, null, { "sType": "date-euro" }, null
        ],
        "fnDrawCallback": function (oSettings) {
            if (lTable.fnGetData().length <= 10) {
                $('#loggingtable_paginate').css({ display: "none" });
            } else {
                $('#loggingtable_paginate').css({ display: "block" });
            }
        }
    });

    $('.sorting, .sorting_asc, .sorting_desc').dblclick(function () {
        lTable.fnSort([]);
        return false;
    });
}

function verwijsindex_paging_and_sorting(contentBase) {
    var vTable = $('#verwijstable').dataTable({
        "sPaginationType": "full_numbers",
        "oLanguage": {
            "sUrl": contentBase + "datatables.verwijsindex.nl.txt"
        },
        "bLengthChange": false,
        "bFilter": false,
        "iDisplayLength": 10,
        "aaSorting": [[2, "desc"]],
        "bStateSave": true,
        "fnStateSave": function (oSettings, oData) {
            try{
                localStorage.setItem('verwijstable', JSON.stringify(oData));
            } catch (e) {
            }
        },
        "fnStateLoad": function (oSettings) {
            try {
                return JSON.parse(localStorage.getItem('verwijstable'));
            } catch (e) {
                return false;
            }
            
        },
        "aoColumns": [
                null, null, { "sType": "date-euro" }
        ],
        "fnDrawCallback": function (oSettings) {
            if (vTable.fnGetData().length <= 10) {
                $('#verwijstable_paginate').css({ display: "none" });
            } else {
                $('#verwijstable_paginate').css({ display: "block" });
            }
        }
    });

    $('.sorting, .sorting_asc, .sorting_desc').dblclick(function () {
        vTable.fnSort([]);
        return false;
    });

    
}

function trim(str) {
    str = str.replace(/^\s+/, '');
    for (var i = str.length - 1; i >= 0; i--) {
        if (/\S/.test(str.charAt(i))) {
            str = str.substring(0, i + 1);
            break;
        }
    }
    return str;
}

function dateHeight(dateStr) {
    if (trim(dateStr) != '') {
        var frDate = trim(dateStr).split(' ');
        var frDateParts = frDate[0].split('-');
        var day = frDateParts[0] * 60 * 24;
        var month = frDateParts[1] * 60 * 24 * 31;
        var year = frDateParts[2] * 60 * 24 * 366;
        var x = day + month + year;
    } else {
        var x = 99999999999999999;
    }
    return x;
}

jQuery.fn.dataTableExt.oSort['date-euro-asc'] = function (a, b) {
    var x = dateHeight(a);
    var y = dateHeight(b);
    var z = ((x < y) ? -1 : ((x > y) ? 1 : 0));
    return z;
};

jQuery.fn.dataTableExt.oSort['date-euro-desc'] = function (a, b) {
    var x = dateHeight(a);
    var y = dateHeight(b);
    var z = ((x < y) ? 1 : ((x > y) ? -1 : 0));
    return z;
};