(() => {

    const Duenno = {
        tabla: null,

        init() {
            this.inicializarTabla();
            this.registrarEventos();
        },

        inicializarTabla() {
            this.tabla = new DataTable('#tblDuenno', {
                ajax: {
                    url: '/Duenno/ObtenerDuennos',
                    type: 'GET',
                    dataSrc: App.datosTabla
                },
                columns: [
                    { data: 'id' },
                    { data: 'nombre', render: (dato) => App.escapar(dato) },
                    {
                        data: 'telefono',
                        render: (dato, tipo) => tipo === 'display' ? `${dato.substring(0, 4)}-${dato.substring(4)}` : dato // 88887777 -> 8888-7777
                    },
                    {
                        data: null,
                        orderable: false,
                        className: 'text-center',
                        render: (dato, tipo, fila) => `<div class="table-actions">
                            <a class="btn-action btn-action-ver" href="/Mascota?duennoId=${fila.id}" title="Ver mascotas" aria-label="Ver mascotas">
                                <i class="bi bi-heart" aria-hidden="true"></i>
                            </a>
                            ${App.botonAccion('btn-action-edit btn-editar', 'bi-pencil-fill', 'Editar', fila.id)}
                            ${App.botonAccion('btn-action-delete btn-eliminar', 'bi-trash3-fill', 'Eliminar', fila.id)}
                        </div>`
                    }
                ],
                order: [[1, 'asc']],
                language: App.idiomaDataTables
            });
        },

        registrarEventos() {
            $('#btnGuardarDuenno').on('click', () => {
                App.enviarFormulario($('#formCrearDuenno'), $('#modalCrearDuenno'), () => this.recargar());
            });

            $('#btnEditarDuenno').on('click', () => {
                App.enviarFormulario($('#formEditarDuenno'), $('#modalEditarDuenno'), () => this.recargar());
            });

            $('#tblDuenno').on('click', '.btn-editar', function () {
                Duenno.cargarDuenno($(this).data('id'));
            });

            $('#tblDuenno').on('click', '.btn-eliminar', function () {
                App.eliminar(`/Duenno/EliminarDuenno?id=${$(this).data('id')}`,
                    'Solo se puede eliminar un dueño que no tenga mascotas registradas.',
                    () => Duenno.recargar());
            });
        },

        // Carga los datos del dueño en el formulario de edicion
        cargarDuenno(id) {
            $.get(`/Duenno/ObtenerDuennoPorId?id=${encodeURIComponent(id)}`, (respuesta) => {
                if (!respuesta.esCorrecto) {
                    App.error(respuesta.mensaje);
                    return;
                }

                const form = $('#formEditarDuenno');
                App.limpiarFormulario(form);
                form.find('[name="Id"]').val(respuesta.dato.id);
                form.find('[name="Nombre"]').val(respuesta.dato.nombre);
                form.find('[name="Telefono"]').val(respuesta.dato.telefono);
                $('#modalEditarDuenno').modal('show');
            }).fail(App.errorConexion);
        },

        recargar() {
            this.tabla.ajax.reload(null, false); // false: conserva la pagina actual
        }
    };

    $(document).ready(() => Duenno.init());

})();
