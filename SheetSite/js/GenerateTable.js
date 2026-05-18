function GenerateTableGroup() {
    if ($("#value").val() == '') {
        $(".table").html("");
    } else {
        $.ajax({
            type: "POST",
            url: "php/GenerateTable.php",
            data: { categoryTitle: $("#category").val(), title: $("#value").val() },
            dataType: "html",
            success: function(data) {
                $(".table").html(data);
            }
        });
    }
}

function FillTitles() {
    $(".table").html("");
    if ($("#category").val() == '') {
        $("#value").hide();
        $("#value").html("");
    } else {
        $("#value").show();
        $.ajax({
            type: "POST",
            url: "php/FillTitle.php",
            data: { categoryTitle: $("#category").val() },
            dataType: "html",
            success: function(data) {
                $("#value").html(data);
            }
        });
    }
}