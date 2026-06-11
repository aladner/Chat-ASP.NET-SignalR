
function conectarmeSignalR() {
    const conexion = new signalR.HubConnectionBuilder()
        .withUrl("/mensajehub")
        .withAutomaticReconnect()
        .build()
        ;

    conexion.on("NuevoMensaje", function (usuario, mensaje) {
        dibujarMensaje(usuario, mensaje)
    });


    conexion.start()
    .then(function () {
        console.log("Socket conectado");
    })
    .catch(function (err) {
        console.error("Error al intentar conectar: ", err.toString());
    })
    ;
}

function dibujarMensaje(usuario, mensaje) {
    $("#PanelMensajes").append("<p><strong>" + usuario + "</strong> " + mensaje + "</p>");
}

function enviarMensaje() {
    let msj = $("#InputMensaje").val();

    $.ajax({
        type: 'POST',
        url: '/Home/EnviarMensaje',
        data: {
            mensaje: msj
        },
        success: function () {
            $("#InputMensaje").val("");
        },
        error: function (msj) {
            alert(msj)
        }
    })
}