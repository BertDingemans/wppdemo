// Algemene JavaScript voor alle schermen.

$(document).ready(docStart);
//$(window).resize(docResize);

function docStart() {
    sameHeightColumns();
    datePickers();
    setFormErrorStyles();
    tooltipShow();
}

function datePickers() {
    // Datepicker
    $('.datepicker').datepicker({
        yearRange: "-120:c",
        inline: true,
        changeMonth: true,
        changeYear: true,
        dateFormat: 'dd-mm-yy',
        dayNamesMin: ['zo', 'ma', 'di', 'wo', 'do', 'vr', 'za'],
        monthNamesShort: ['jan', 'feb', 'mrt', 'apr', 'mei', 'jun', 'jul', 'aug', 'sep', 'okt', 'nov', 'dec'],
        onSelect: function (date, obj) {
            $(this).trigger('dateSelected');
        },
        onClose: function (date, obj) {
            $(this).trigger('pickerClosed');
        }
    });

    //hover states on the static widgets
    $('#dialog_link, ul#icons li').hover(
		function () { $(this).addClass('ui-state-hover'); },
		function () { $(this).removeClass('ui-state-hover'); }
	);
}

function openPopup(popupId) {
    $('#' + popupId).fadeIn(200);
}

function closePopup(popupId) {
    $('#' + popupId).fadeOut(200);
}

function setFormErrorStyles() {
    $('.field-validation-error').parents('.form-item').addClass('error');
}

function submitForm(formId, actionUrl) {
    var form = $('#' + formId);
    if (actionUrl) {
        form.attr('action', actionUrl);
    }
    form.submit();
}

function sameHeightColumns() {
    $(window).load(function () {
        var heightArray = $(".eqheight").map(function () {
            return $(this).height();
        }).get();
        var maxHeight = Math.max.apply(Math, heightArray);
        $(".eqheight").height(maxHeight);
    });
}

function _Redirect(url) {

    // IE8 and lower fix
    if (navigator.userAgent.match(/MSIE\s(?!9.0)/)) {
        var referLink = document.createElement('a');
        referLink.href = url;
        document.body.appendChild(referLink);
        referLink.click();
    }

    // All other browsers
    else { window.location.href = url; }
}

function tooltipShow() {
    var speed = 200;
    $('.info').click(function () {
        var tooltipId = $(this).attr('data-tooltip-id');
        var tooltip = $('.tooltip[data-tooltip-id=' + tooltipId + ']');
        if (tooltip.is(':hidden')) {
            $('.tooltip').filter(':visible').fadeOut(speed);
            var tooltipX = $(this).offset().left + ($(this).width() / 2) - (tooltip.width() / 2);
            var tooltipY = $(this).offset().top + $(this).height() + 5;
            tooltip.css({ 'left': tooltipX, 'top': tooltipY });
            tooltip.fadeIn(speed);
        }
        else {
            tooltip.fadeOut(speed);
        }
        return false;
    });
    $('.tooltip .close').click(function () {
        $(this).parents('.tooltip').fadeOut(speed);
    });

    $('.tooltip a').click(function () {
        window.open($(this).attr('href'), '_blank');
    });

    $('.tooltip').click(function () {
        return false;
    });

    $(document).click(function () {
        $('.tooltip').filter(':visible').fadeOut(speed);
    });
}

function disableStoreSubscription() {
    $('#StoreSubscription').attr("disabled", true);
    $(":checkbox").change(function () {
        enableStoreSubscription();
    });
}

function enableStoreSubscription() {
    $('#StoreSubscription').removeAttr('disabled');
    $('.warning-border').slideUp();
}