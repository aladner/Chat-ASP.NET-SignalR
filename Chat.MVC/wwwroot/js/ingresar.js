
function ingresar() {
    let usuario = $("#InputUsuario").val();

    $.ajax({
        type: 'POST',
        url: '/Usuario/Ingresar',
        data: {
            nombre: usuario
        },
        success: function () {
            document.location.href = "/";
        },
        danger: function (texto) {
            alert(texto);
        }
    })
}