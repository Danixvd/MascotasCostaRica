(() => {

    const Cita = {
        tablaFuturas: null,
        tablaHistorial: null,

        init() {
            this.inicializarTablas();
            this.registrarEventos();
        },

        mascotaFiltrada() {
            return $('#filtroMascota').val();
        },

        // Columna de fecha: se muestra formateada pero se ordena por el valor ISO
        columnaFecha() {
            return {
                data: 'fechaHora',
                type: 'string', // El formato ISO ordena bien como texto y evita que DataTables alinee la fecha a la derecha
                render: (dato, tipo) => tipo === 'display' ? `<strong>${App.formatearFecha(dato)}</strong>` : dato
            };
        },

        botonesAcciones(fila, permitirEditar) {
            const editar = permitirEditar ? App.botonAccion('btn-action-edit btn-editar', 'bi-pencil-fill', 'Editar', fila.id) : '';
            return `<div class="table-actions">
                        ${editar}
                        ${App.botonAccion('btn-action-delete btn-eliminar', 'bi-trash3-fill', 'Eliminar', fila.id)}
                    </div>`;
        },

        inicializarTablas() {
            this.tablaFuturas = new DataTable('#tblCitasFuturas', {
                ajax: {
                    url: '/Cita/ObtenerCitasFuturas',
                    type: 'GET',
                    dataSrc: App.datosTabla
                },
                columns: [
                    this.columnaFecha(),
                    { data: 'mascota.nombre', defaultContent: '', render: (dato) => App.escapar(dato) },
                    { data: 'mascota.duenno.nombre', defaultContent: '', render: (dato) => App.escapar(dato) },
                    { data: 'motivo', render: (dato) => App.escapar(dato) },
                    { data: null, orderable: false, className: 'text-center', render: (dato, tipo, fila) => this.botonesAcciones(fila, true) }
                ],
                order: [[0, 'asc']], // De la mas proxima a la mas lejana
                language: App.idiomaDataTables
            });

            this.tablaHistorial = new DataTable('#tblHistorial', {
                ajax: {
                    url: '/Cita/ObtenerHistorial',
                    type: 'GET',
                    data: (parametros) => { parametros.mascotaId = this.mascotaFiltrada(); },
                    dataSrc: App.datosTabla
                },
                columns: [
                    this.columnaFecha(),
                    { data: 'motivo', render: (dato) => App.escapar(dato) },
                    {
                        data: 'fechaHora',
                        orderable: false,
                        render: (dato) => App.esFutura(dato)
                            ? '<span class="badge badge-proxima">Próxima</span>'
                            : '<span class="badge badge-pasada">Realizada</span>'
                    },
                    // Solo las citas futuras se pueden reprogramar
                    { data: null, orderable: false, className: 'text-center', render: (dato, tipo, fila) => this.botonesAcciones(fila, App.esFutura(fila.fechaHora)) }
                ],
                order: [[0, 'desc']], // De la mas reciente a la mas antigua
                language: {
                    ...App.idiomaDataTables,
                    emptyTable: 'Seleccione una mascota para ver su historial, o la mascota aún no tiene citas.'
                }
            });
        },

        registrarEventos() {
            $('#filtroMascota').on('change', () => {
                this.tablaHistorial.ajax.reload();
                const id = this.mascotaFiltrada();
                history.replaceState(null, '', id === '0' ? '/Cita' : `/Cita?mascotaId=${id}`);
            });

            // DataTables necesita recalcular el ancho de columnas al mostrar una pestaña oculta
            $('button[data-bs-toggle="pill"]').on('shown.bs.tab', () => {
                this.tablaFuturas.columns.adjust();
                this.tablaHistorial.columns.adjust();
            });

            // Al agendar, no se permiten fechas pasadas en el selector y la mascota del historial queda preseleccionada
            $('#btnNuevaCita').on('click', () => {
                const form = $('#formCrearCita');
                App.limpiarFormulario(form);
                this.fijarFechaMinima(form);
                const id = this.mascotaFiltrada();
                if (id !== '0') {
                    form.find('[name="FkMascota"]').val(id);
                }
            });

            $('#btnGuardarCita').on('click', () => {
                App.enviarFormulario($('#formCrearCita'), $('#modalCrearCita'), () => this.recargar());
            });

            $('#btnEditarCita').on('click', () => {
                App.enviarFormulario($('#formEditarCita'), $('#modalEditarCita'), () => this.recargar());
            });

            $('#tblCitasFuturas, #tblHistorial').on('click', '.btn-editar', function () {
                Cita.cargarCita($(this).data('id'));
            });

            $('#tblCitasFuturas, #tblHistorial').on('click', '.btn-eliminar', function () {
                App.eliminar(`/Cita/EliminarCita?id=${$(this).data('id')}`,
                    'La cita se eliminará de la agenda.',
                    () => Cita.recargar());
            });
        },

        // Minimo del selector: la hora actual (la API tambien lo valida)
        fijarFechaMinima(form) {
            const ahora = new Date();
            ahora.setMinutes(ahora.getMinutes() - ahora.getTimezoneOffset()); // Hora local en formato ISO
            form.find('.input-fecha-cita').attr('min', ahora.toISOString().substring(0, 16));
        },

        cargarCita(id) {
            $.get(`/Cita/ObtenerCitaPorId?id=${encodeURIComponent(id)}`, (respuesta) => {
                if (!respuesta.esCorrecto) {
                    App.error(respuesta.mensaje);
                    return;
                }

                const form = $('#formEditarCita');
                App.limpiarFormulario(form);
                this.fijarFechaMinima(form);
                form.find('[name="Id"]').val(respuesta.dato.id);
                form.find('[name="FkMascota"]').val(respuesta.dato.fkMascota);
                form.find('[name="FechaHora"]').val(App.fechaParaInput(respuesta.dato.fechaHora));
                form.find('[name="Motivo"]').val(respuesta.dato.motivo);
                $('#modalEditarCita').modal('show');
            }).fail(App.errorConexion);
        },

        recargar() {
            this.tablaFuturas.ajax.reload(null, false);
            this.tablaHistorial.ajax.reload(null, false);
        }
    };

    $(document).ready(() => Cita.init());

})();
