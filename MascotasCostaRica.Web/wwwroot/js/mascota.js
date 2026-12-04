(() => {

    const Mascota = {
        tabla: null,

        init() {
            this.inicializarTabla();
            this.registrarEventos();
        },

        // Id del dueño seleccionado en el filtro (0 = todos)
        duennoFiltrado() {
            return $('#filtroDuenno').val();
        },

        inicializarTabla() {
            this.tabla = new DataTable('#tblMascota', {
                ajax: {
                    url: '/Mascota/ObtenerMascotas',
                    type: 'GET',
                    data: (parametros) => { parametros.duennoId = this.duennoFiltrado(); },
                    dataSrc: App.datosTabla
                },
                columns: [
                    { data: 'id' },
                    { data: 'nombre', render: (dato) => `<strong>${App.escapar(dato)}</strong>` },
                    { data: 'especie', render: (dato) => `<span class="badge badge-especie">${App.escapar(dato)}</span>` },
                    {
                        data: 'edad',
                        render: (dato, tipo) => {
                            if (tipo !== 'display') return dato;
                            if (dato === 0) return 'Menos de 1 año';
                            return dato === 1 ? '1 año' : `${dato} años`;
                        }
                    },
                    { data: 'duenno.nombre', defaultContent: '', render: (dato) => App.escapar(dato) },
                    {
                        data: null,
                        orderable: false,
                        className: 'text-center',
                        render: (dato, tipo, fila) => `<div class="table-actions">
                            <a class="btn-action btn-action-ver" href="/Cita?mascotaId=${fila.id}" title="Historial de citas" aria-label="Historial de citas">
                                <i class="bi bi-clock-history" aria-hidden="true"></i>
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
            $('#filtroDuenno').on('change', () => {
                this.recargar();
                // Actualiza la URL para que el filtro se mantenga al refrescar la pagina
                const id = this.duennoFiltrado();
                history.replaceState(null, '', id === '0' ? '/Mascota' : `/Mascota?duennoId=${id}`);
            });

            // Al crear, el dueño del filtro queda preseleccionado
            $('#btnNuevaMascota').on('click', () => {
                const form = $('#formCrearMascota');
                App.limpiarFormulario(form);
                const id = this.duennoFiltrado();
                if (id !== '0') {
                    form.find('[name="FkDuenno"]').val(id);
                }
            });

            $('#btnGuardarMascota').on('click', () => {
                App.enviarFormulario($('#formCrearMascota'), $('#modalCrearMascota'), () => this.recargar());
            });

            $('#btnEditarMascota').on('click', () => {
                App.enviarFormulario($('#formEditarMascota'), $('#modalEditarMascota'), () => this.recargar());
            });

            $('#tblMascota').on('click', '.btn-editar', function () {
                Mascota.cargarMascota($(this).data('id'));
            });

            $('#tblMascota').on('click', '.btn-eliminar', function () {
                App.eliminar(`/Mascota/EliminarMascota?id=${$(this).data('id')}`,
                    'También se eliminará el historial de citas de la mascota.',
                    () => Mascota.recargar());
            });
        },

        cargarMascota(id) {
            $.get(`/Mascota/ObtenerMascotaPorId?id=${encodeURIComponent(id)}`, (respuesta) => {
                if (!respuesta.esCorrecto) {
                    App.error(respuesta.mensaje);
                    return;
                }

                const form = $('#formEditarMascota');
                App.limpiarFormulario(form);
                form.find('[name="Id"]').val(respuesta.dato.id);
                form.find('[name="Nombre"]').val(respuesta.dato.nombre);
                form.find('[name="Especie"]').val(respuesta.dato.especie);
                form.find('[name="Edad"]').val(respuesta.dato.edad);
                form.find('[name="FkDuenno"]').val(respuesta.dato.fkDuenno);
                $('#modalEditarMascota').modal('show');
            }).fail(App.errorConexion);
        },

        recargar() {
            this.tabla.ajax.reload(null, false);
        }
    };

    $(document).ready(() => Mascota.init());

})();
