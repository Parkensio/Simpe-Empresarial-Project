$(document).ready(function () {

    let fontSize = 100;

    const savedFont = localStorage.getItem("fontSize");
    if (savedFont) {
        fontSize = parseInt(savedFont);
        $("html").css("font-size", fontSize + "%");
    }

    actualizarBotonesTexto();

    $("#btnTextoPequeno").click(function () {
        fontSize = 90;
        aplicarFontSize();
    });

    $("#btnTextoNormal").click(function () {
        fontSize = 100;
        aplicarFontSize();
    });

    $("#btnTextoGrande").click(function () {
        fontSize = 115;
        aplicarFontSize();
    });

    function aplicarFontSize() {
        $("html").css("font-size", fontSize + "%");
        localStorage.setItem("fontSize", fontSize);
        actualizarBotonesTexto();
    }

    function actualizarBotonesTexto() {

        $("#btnTextoPequeno, #btnTextoNormal, #btnTextoGrande")
            .removeClass("btn-activo btn-primary")
            .addClass("btn-outline-primary");

        if (fontSize === 90) $("#btnTextoPequeno").addClass("btn-activo");
        if (fontSize === 100) $("#btnTextoNormal").addClass("btn-activo");
        if (fontSize === 115) $("#btnTextoGrande").addClass("btn-activo");
    }

    const toggle = $("#switchModoOscuro");
    const body = document.getElementById("appBody") || document.body;

    function applyTheme(theme) {

        if (theme === "dark") {
            body.setAttribute("data-bs-theme", "dark");
            toggle.prop("checked", true);
        } else {
            body.setAttribute("data-bs-theme", "light");
            toggle.prop("checked", false);
        }
    }

    const savedTheme = localStorage.getItem("theme") || "light";
    applyTheme(savedTheme);

    toggle.change(function () {

        const isDark = $(this).is(":checked");

        if (isDark) {
            localStorage.setItem("theme", "dark");
            applyTheme("dark");
        } else {
            localStorage.setItem("theme", "light");
            applyTheme("light");
        }
    });

    if (localStorage.getItem("lectura") === "activo") {
        $("body").addClass("modo-lectura");
    }

    $("#btnModoLectura").click(function () {

        $("body").toggleClass("modo-lectura");

        if ($("body").hasClass("modo-lectura")) {
            localStorage.setItem("lectura", "activo");
        } else {
            localStorage.setItem("lectura", "inactivo");
        }
    });

    $(".tab-btn").click(function () {
        $(".tab-btn").removeClass("active");
        $(this).addClass("active");
    });

});