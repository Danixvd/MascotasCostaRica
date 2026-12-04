// Utilidades compartidas por los modulos (duenno.js, mascota.js, cita.js).
// Centraliza los mensajes, el formato de fechas y el envio de formularios para no repetir codigo.
const App = (() => {

    const colores = {
        ciruela: '#5B2A86',
        coral: '#F2785C',
        rojo: '#C8344B',
        gris: '#6E6478'
    };

    const idiomaDataTables = { url: 'https://cdn.datatables.net/plug-ins/2.1.8/i18n/es-ES.json' };

    function exito(mensaje) {
        return Swal.fire({
            icon: 'success',
            iconColor: colores.ciruela, // Sin verde: el exito se muestra en ciruela
            title: '¡Listo!',
            text: mensaje,
            confirmButtonText: 'Aceptar',
            confirmButtonColor: colores.ciruela,
            timer: 2200,
            timerProgressBar: true
        });
    }

    function error(mensaje) {
        return Swal.fire({
            icon: 'error',
            iconColor: colores.rojo,
            title: 'No se pudo completar',
            text: mensaje,
            confirmButtonText: 'Aceptar',
            confirmButtonColor: colores.ciruela
        });
    }

    function confirmarEliminar(texto) {
        return Swal.fire({
            icon: 'warning',
            iconColor: colores.coral,
            title: '¿Está seguro?',
            text: texto,
            showCancelButton: true,
            confirmButtonText: 'Sí, eliminar',
            cancelButtonText: 'Cancelar',
            confirmButtonColor: colores.rojo,
            cancelButtonColor: colores.gris,
            reverseButtons: true
        });
    }

    // dataSrc de DataTables: los controladores devuelven Respuesta<List<T>>, la tabla usa respuesta.dato
    function datosTabla(respuesta) {
        if (!respuesta.esCorrecto) {
            error(respuesta.mensaje);
            return [];
        }
        return respuesta.dato ?? [];
    }

    // Errores no controlados (servidor caido, error 500, etc.)
    function errorConexion() {
        error('Ocurrió un error al comunicarse con el servidor. Intente de nuevo.');
    }

    // "2030-01-15T09:00:00" -> "15 ene 2030, 9:00 a. m."
    function formatearFecha(fechaIso) {
        return new Date(fechaIso).toLocaleString('es-CR', { dateStyle: 'medium', timeStyle: 'short' });
    }

    // "2030-01-15T09:00:00" -> "2030-01-15T09:00" (formato del input datetime-local)
    function fechaParaInput(fechaIso) {
        return fechaIso ? fechaIso.substring(0, 16) : '';
    }

    function esFutura(fechaIso) {
        return new Date(fechaIso) > new Date();
    }

    // Evita inyectar HTML al mostrar textos escritos por el usuario dentro de las tablas
    function escapar(texto) {
        return $('<div>').text(texto ?? '').html();
    }

    // Limpia el formulario y los mensajes de validacion
    function limpiarFormulario(form) {
        form[0].reset();
        form.find('.input-validation-error').removeClass('input-validation-error');
        form.find('.field-validation-error').empty().removeClass('field-validation-error').addClass('field-validation-valid');
    }

    // Valida el formulario (jQuery Validation con las DataAnnotations de los DTOs) y lo envia por AJAX.
    // Las reglas de negocio que no se cumplen llegan como respuesta.esCorrecto = false: no son excepciones.
    function enviarFormulario(form, modal, alTerminar) {
        if (form.valid && !form.valid()) {
            return;
        }

        const boton = modal.find('.btn-primario').prop('disabled', true);

        $.ajax({
            url: form.attr('action'),
            type: 'POST',
            data: form.serialize(),
            success: function (respuesta) {
                if (respuesta.esCorrecto) {
                    modal.modal('hide');
                    limpiarFormulario(form);
                    exito(respuesta.mensaje);
                    alTerminar();
                } else {
                    error(respuesta.mensaje);
                }
            },
            error: errorConexion,
            complete: () => boton.prop('disabled', false)
        });
    }

    // Pide confirmacion y elimina el registro por AJAX
    function eliminar(url, texto, alTerminar) {
        confirmarEliminar(texto).then((resultado) => {
            if (!resultado.isConfirmed) {
                return;
            }

            $.ajax({
                url: url,
                type: 'DELETE',
                success: function (respuesta) {
                    if (respuesta.esCorrecto) {
                        exito(respuesta.mensaje);
                        alTerminar();
                    } else {
                        error(respuesta.mensaje);
                    }
                },
                error: errorConexion
            });
        });
    }

    // Botones de accion de las tablas
    function botonAccion(clase, icono, titulo, id, extra = '') {
        return `<button type="button" class="btn-action ${clase}" data-id="${id}" title="${titulo}" aria-label="${titulo}" ${extra}>
                    <i class="bi ${icono}" aria-hidden="true"></i>
                </button>`;
    }

    return {
        idiomaDataTables, datosTabla, exito, error, errorConexion, formatearFecha, fechaParaInput, esFutura,
        escapar, limpiarFormulario, enviarFormulario, eliminar, botonAccion
    };
})();
