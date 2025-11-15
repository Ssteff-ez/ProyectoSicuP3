using BLL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace GUI.View
{
    public partial class AdminView : Window
    {
        private EstudianteService estudianteService;
        private ReservaService reservaService;
        private ObservableCollection<Estudiante> estudiantes;
        private ObservableCollection<Reserva> reservas;
        private DetalleCompraService detalleCompraService;
        private ObservableCollection<DetalleCompra> compras;

        private DispatcherTimer timer;

        public AdminView()
        {
            InitializeComponent();
            InicializarCapas();
            InicializarTimer();
            CargarDatos();
            ActualizarFechaHora();
        }

        private void InicializarCapas()
        {
            estudianteService = new EstudianteService();
            reservaService = new ReservaService();
            detalleCompraService = new DetalleCompraService();

            estudiantes = new ObservableCollection<Estudiante>();
            reservas = new ObservableCollection<Reserva>();
            compras = new ObservableCollection<DetalleCompra>();
        }

        private void InicializarTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            ActualizarFechaHora();
        }

        private void ActualizarFechaHora()
        {
            txtFechaHora.Text = DateTime.Now.ToString("dd '/' MMMM '/' yyyy / HH:mm:ss");
        }

        private void CargarDatos()
        {
            CargarUltimasReservas();
            CargarMetricasDashboard();
        }

        private void CargarMetricasDashboard()
        {
            try
            {
                var resultadoActivos = estudianteService.ObtenerEstudiantesActivos();
                if (resultadoActivos.Exito && resultadoActivos.DataList != null)
                {
                    txtEstudiantesActivos.Text = resultadoActivos.DataList.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar métricas: {ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void CargarUltimasReservas()
        {
            try
            {
                var resultado = reservaService.ObtenerTodos();

                if (resultado.Exito && resultado.DataList != null && resultado.DataList.Count > 0)
                {
                    var ultimasReservas = resultado.DataList
                        .OrderByDescending(r => r.FechaReserva)
                        .Take(20)
                        .ToList();

                    dgUltimasReservas.ItemsSource = ultimasReservas;
                    txtReservas.Text = resultado.DataList.Count.ToString();
                }
                else
                {
                    dgUltimasReservas.ItemsSource = null;
                    txtReservas.Text = "0";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar últimas reservas: {ex.Message}");
                dgUltimasReservas.ItemsSource = null;
                txtReservas.Text = "0";
            }
        }

        // ============ NAVEGACIÓN DEL MENÚ ============
        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            panelDashboard.Visibility = Visibility.Visible;
            panelEstudiantes.Visibility = Visibility.Collapsed;
            PanelReservas.Visibility = Visibility.Collapsed;
            PanelCompras.Visibility = Visibility.Collapsed;

            CargarMetricasDashboard();
        }

        private void BtnEstudiantes_Click(object sender, RoutedEventArgs e)
        {
            panelDashboard.Visibility = Visibility.Collapsed;
            panelEstudiantes.Visibility = Visibility.Visible;
            PanelReservas.Visibility = Visibility.Collapsed;
            PanelCompras.Visibility = Visibility.Collapsed;

            CargarEstudiantes();
        }

        private void BtnImportarExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ImportarEstudiantesExcel ventanaImportar = new ImportarEstudiantesExcel();
                bool? resultado = ventanaImportar.ShowDialog();

                if (resultado == true && ventanaImportar.DatosImportados)
                {
                    // Obtener los datos del Excel
                    DataTable datosExcel = ventanaImportar.ObtenerDatosExcel();

                    if (datosExcel != null && datosExcel.Rows.Count > 0)
                    {
                        // Mostrar los datos del Excel directamente en la grilla de estudiantes
                        dgEstudiantes.ItemsSource = datosExcel.DefaultView;

                        MessageBox.Show($"Se han cargado {datosExcel.Rows.Count} registros en la grilla.\n\n" +
                                      "Los datos provienen del archivo Excel y AÚN NO se han guardado en la base de datos.",
                                      "Datos Cargados",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir ventana de importación:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void BtnReservas_Click(object sender, RoutedEventArgs e)
        {
            panelDashboard.Visibility = Visibility.Collapsed;
            panelEstudiantes.Visibility = Visibility.Collapsed;
            PanelReservas.Visibility = Visibility.Visible;
            PanelCompras.Visibility = Visibility.Collapsed;

            CargarReservas();
        }

        private void BtnCompras_Click(object sender, RoutedEventArgs e)
        {
            panelDashboard.Visibility = Visibility.Collapsed;
            panelEstudiantes.Visibility = Visibility.Collapsed;
            PanelReservas.Visibility = Visibility.Collapsed;
            PanelCompras.Visibility = Visibility.Visible;

            CargarCompras();
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("¿Estás seguro que deseas cerrar sesión?",
                "Confirmar",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                timer?.Stop();
                LoginView loginView = new LoginView();
                loginView.Show();
                this.Close();
            }
        }

        // ============ MÓDULO: ESTUDIANTES ============
        private void CargarEstudiantes()
        {
            try
            {
                this.Cursor = Cursors.Wait;
                var resultado = estudianteService.ObtenerTodos();

                if (resultado.Exito)
                {
                    if (resultado.DataList != null && resultado.DataList.Count > 0)
                    {
                        estudiantes = new ObservableCollection<Estudiante>(resultado.DataList);
                        dgEstudiantes.ItemsSource = estudiantes;
                        Console.WriteLine($"Se cargaron {estudiantes.Count} estudiantes");
                    }
                    else
                    {
                        estudiantes = new ObservableCollection<Estudiante>();
                        dgEstudiantes.ItemsSource = estudiantes;
                        MessageBox.Show("No hay estudiantes registrados en el sistema.",
                                      "Información",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show($"Error al cargar estudiantes:\n\n{resultado.Mensaje}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    estudiantes = new ObservableCollection<Estudiante>();
                    dgEstudiantes.ItemsSource = estudiantes;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado al cargar estudiantes:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                estudiantes = new ObservableCollection<Estudiante>();
                dgEstudiantes.ItemsSource = estudiantes;
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private void BtnEliminarEstudiante_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn == null) return;

                var estudiante = btn.DataContext as Estudiante;

                if (estudiante == null)
                {
                    MessageBox.Show("No se pudo obtener el estudiante seleccionado.",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"¿Estás seguro que deseas eliminar a:\n\n" +
                    $"{estudiante.NombreCompleto}?\n" +
                    $"Documento: {estudiante.Documento}\n\n" +
                    "Esta acción no se puede deshacer.",
                    "Confirmar Eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    this.Cursor = Cursors.Wait;
                    var resultadoEliminar = estudianteService.Eliminar(estudiante.IdEstudiante);
                    this.Cursor = Cursors.Arrow;

                    if (resultadoEliminar.Exito)
                    {
                        MessageBox.Show("Estudiante eliminado exitosamente.",
                                      "Éxito",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                        CargarEstudiantes();
                        CargarMetricasDashboard();
                    }
                    else
                    {
                        MessageBox.Show($"Error al eliminar:\n\n{resultadoEliminar.Mensaje}",
                                      "Error",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show($"Error inesperado:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void txtBuscarEstudiante_GotFocus(object sender, RoutedEventArgs e)
        {
            txtPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void txtBuscarEstudiante_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarEstudiante.Text))
            {
                txtPlaceholder.Visibility = Visibility.Visible;
            }
        }

        private void txtBuscarEstudiante_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtBuscarEstudiante.Text))
            {
                txtPlaceholder.Visibility = Visibility.Collapsed;
            }
            else
            {
                txtPlaceholder.Visibility = Visibility.Visible;
            }

            string textoBusqueda = txtBuscarEstudiante.Text.ToLower().Trim();

            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                CargarEstudiantes();
            }
            else
            {
                try
                {
                    var estudiantesFiltrados = estudiantes.Where(est =>
                        est.Nombres.ToLower().Contains(textoBusqueda) ||
                        est.Apellidos.ToLower().Contains(textoBusqueda) ||
                        est.NombreCompleto.ToLower().Contains(textoBusqueda) ||
                        est.Documento.Contains(textoBusqueda) ||
                        (est.Correo != null && est.Correo.ToLower().Contains(textoBusqueda))
                    ).ToList();

                    dgEstudiantes.ItemsSource = estudiantesFiltrados;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al filtrar: {ex.Message}");
                }
            }
        }

        // ============ MÓDULO: RESERVAS ============
        private void CargarReservas()
        {
            try
            {
                this.Cursor = Cursors.Wait;
                var resultado = reservaService.ObtenerTodos();

                if (resultado.Exito)
                {
                    if (resultado.DataList != null && resultado.DataList.Count > 0)
                    {
                        reservas = new ObservableCollection<Reserva>(resultado.DataList);
                        AplicarFiltrosReservas();
                        CargarGraficoFrecuenciaDias();
                        Console.WriteLine($"Se cargaron {reservas.Count} reservas");
                    }
                    else
                    {
                        reservas = new ObservableCollection<Reserva>();
                        if (dgTodasReservas != null)
                            dgTodasReservas.ItemsSource = reservas;
                        if (txtTotalReservas != null)
                            txtTotalReservas.Text = "Total: 0 reservas";
                        LimpiarGraficoYResumen();
                        MessageBox.Show("No hay reservas registradas en el sistema.",
                                      "Información",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show($"Error al cargar reservas:\n\n{resultado.Mensaje}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    reservas = new ObservableCollection<Reserva>();
                    if (dgTodasReservas != null)
                        dgTodasReservas.ItemsSource = reservas;
                    if (txtTotalReservas != null)
                        txtTotalReservas.Text = "Total: 0 reservas";
                    LimpiarGraficoYResumen();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado al cargar reservas:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                reservas = new ObservableCollection<Reserva>();
                if (dgTodasReservas != null)
                    dgTodasReservas.ItemsSource = reservas;
                if (txtTotalReservas != null)
                    txtTotalReservas.Text = "Total: 0 reservas";
                LimpiarGraficoYResumen();
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        // NUEVO: Botón para agregar reserva
        private void BtnAgregarReserva_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MessageBox.Show("Funcionalidad para agregar nueva reserva.\n\n" +
                              "Aquí puedes crear una ventana de diálogo (AgregarReservaView) " +
                              "similar a EditarEstudianteView para permitir al administrador " +
                              "crear una nueva reserva.",
                              "Agregar Nueva Reserva",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);

                // TODO: Implementar ventana de diálogo para agregar reserva
                // AgregarReservaView agregarView = new AgregarReservaView();
                // bool? resultado = agregarView.ShowDialog();
                // if (resultado == true)
                // {
                //     CargarReservas();
                //     CargarUltimasReservas();
                // }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir ventana de agregar reserva:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void AplicarFiltrosReservas()
        {
            if (dgTodasReservas == null || txtTotalReservas == null)
                return;

            if (reservas == null || reservas.Count == 0)
            {
                dgTodasReservas.ItemsSource = null;
                txtTotalReservas.Text = "Total: 0 reservas";
                return;
            }

            IEnumerable<Reserva> reservasFiltradas = reservas;

            string textoBusqueda = txtBuscarReserva?.Text?.ToLower().Trim();
            if (!string.IsNullOrWhiteSpace(textoBusqueda))
            {
                reservasFiltradas = reservasFiltradas.Where(r =>
                    r.IdReserva.ToString().Contains(textoBusqueda) ||
                    r.IdEstudiante.ToString().Contains(textoBusqueda) ||
                    (r.NombreEstudiante != null && r.NombreEstudiante.ToLower().Contains(textoBusqueda)) ||
                    (r.DocumentoEstudiante != null && r.DocumentoEstudiante.Contains(textoBusqueda)) ||
                    (r.Estado != null && r.Estado.ToLower().Contains(textoBusqueda))
                );
            }

            if (dpFechaReserva?.SelectedDate.HasValue == true)
            {
                DateTime fechaSeleccionada = dpFechaReserva.SelectedDate.Value.Date;
                reservasFiltradas = reservasFiltradas.Where(r =>
                    r.FechaReserva.Date == fechaSeleccionada
                );
            }

            if (cmbEstadoReserva?.SelectedItem != null)
            {
                ComboBoxItem itemSeleccionado = cmbEstadoReserva.SelectedItem as ComboBoxItem;
                string estadoSeleccionado = itemSeleccionado?.Content?.ToString();

                if (!string.IsNullOrEmpty(estadoSeleccionado) && estadoSeleccionado != "Todos los estados")
                {
                    reservasFiltradas = reservasFiltradas.Where(r =>
                        r.Estado == estadoSeleccionado
                    );
                }
            }

            var listaFiltrada = reservasFiltradas.ToList();
            dgTodasReservas.ItemsSource = listaFiltrada;
            txtTotalReservas.Text = $"Total: {listaFiltrada.Count} reservas";
        }

        private void BtnCambiarEstadoReserva_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn == null) return;

                string nuevoEstado = btn.Tag?.ToString();
                if (string.IsNullOrEmpty(nuevoEstado))
                {
                    MessageBox.Show("Error al identificar el estado.",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    return;
                }

                var reserva = btn.DataContext as Reserva;

                if (reserva == null)
                {
                    MessageBox.Show("No se pudo obtener la reserva seleccionada.",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                if (reserva.Estado == nuevoEstado)
                {
                    MessageBox.Show($"La reserva ya está en estado {nuevoEstado}.",
                                  "Información",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                    return;
                }

                if (nuevoEstado == "Usado" && reserva.Estado == "Cancelado")
                {
                    MessageBox.Show("No se puede marcar como usada una reserva cancelada.",
                                  "Advertencia",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                if (nuevoEstado == "Cancelado" && reserva.Estado == "Usado")
                {
                    MessageBox.Show("No se puede cancelar una reserva que ya fue usada.",
                                  "Advertencia",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                string mensaje = $"¿Estás seguro que deseas cambiar el estado de la reserva?\n\n" +
                                $"Estado actual: {reserva.EstadoDisplay}\n" +
                                $"Nuevo estado: {nuevoEstado}\n\n" +
                                $"ID Reserva: {reserva.IdReserva}\n" +
                                $"Estudiante: {reserva.NombreEstudiante}";

                var result = MessageBox.Show(mensaje,
                                            "Confirmar Cambio de Estado",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    this.Cursor = Cursors.Wait;

                    var reservaActualizar = new Reserva
                    {
                        IdReserva = reserva.IdReserva,
                        Estado = nuevoEstado
                    };

                    var resultadoActualizar = reservaService.Actualizar(reservaActualizar);
                    this.Cursor = Cursors.Arrow;

                    if (resultadoActualizar.Exito)
                    {
                        reserva.Estado = nuevoEstado;
                        dgTodasReservas.Items.Refresh();

                        MessageBox.Show($"Estado actualizado exitosamente a: {nuevoEstado}",
                                      "Éxito",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);

                        if (panelDashboard.Visibility == Visibility.Visible)
                        {
                            CargarUltimasReservas();
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Error al actualizar el estado:\n\n{resultadoActualizar.Mensaje}",
                                      "Error",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show($"Error al cambiar el estado:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void TxtBuscarReserva_GotFocus(object sender, RoutedEventArgs e)
        {
            txtPlaceholderReserva.Visibility = Visibility.Collapsed;
        }

        private void TxtBuscarReserva_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarReserva.Text))
            {
                txtPlaceholderReserva.Visibility = Visibility.Visible;
            }
        }

        private void TxtBuscarReserva_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtPlaceholderReserva != null)
            {
                if (!string.IsNullOrWhiteSpace(txtBuscarReserva.Text))
                {
                    txtPlaceholderReserva.Visibility = Visibility.Collapsed;
                }
                else
                {
                    txtPlaceholderReserva.Visibility = Visibility.Visible;
                }
            }

            AplicarFiltrosReservas();
        }

        private void DpFechaReserva_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltrosReservas();
        }

        private void CmbEstadoReserva_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltrosReservas();
        }

        private void LimpiarFiltrosReservas()
        {
            if (txtBuscarReserva != null)
                txtBuscarReserva.Text = string.Empty;

            if (dpFechaReserva != null)
                dpFechaReserva.SelectedDate = null;

            if (cmbEstadoReserva != null)
                cmbEstadoReserva.SelectedIndex = 0;

            AplicarFiltrosReservas();
        }

        private void BtnLimpiarFiltrosReservas_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFiltrosReservas();
            MessageBox.Show("Filtros limpiados correctamente.",
                          "Información",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        // ============ GRÁFICO DE BARRAS ============
        private void CargarGraficoFrecuenciaDias()
        {
            try
            {
                if (reservas == null || reservas.Count == 0)
                {
                    LimpiarGraficoYResumen();
                    return;
                }

                var reservasPorDia = reservas
                    .GroupBy(r => r.FechaReserva.DayOfWeek)
                    .Select(g => new
                    {
                        DiaSemana = g.Key,
                        Cantidad = g.Count()
                    })
                    .OrderBy(x => (int)x.DiaSemana)
                    .ToList();

                Dictionary<DayOfWeek, int> diasSemana = new Dictionary<DayOfWeek, int>
                {
                    { DayOfWeek.Monday, 0 },
                    { DayOfWeek.Tuesday, 0 },
                    { DayOfWeek.Wednesday, 0 },
                    { DayOfWeek.Thursday, 0 },
                    { DayOfWeek.Friday, 0 }
                };

                foreach (var item in reservasPorDia)
                {
                    if (diasSemana.ContainsKey(item.DiaSemana))
                    {
                        diasSemana[item.DiaSemana] = item.Cantidad;
                    }
                }

                ActualizarResumenSemanal(diasSemana);
                DibujarGraficoBarras(diasSemana);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar gráfico: {ex.Message}");
                LimpiarGraficoYResumen();
            }
        }

        private void ActualizarResumenSemanal(Dictionary<DayOfWeek, int> diasSemana)
        {
            if (txtReservasLunes != null)
                txtReservasLunes.Text = $"{diasSemana[DayOfWeek.Monday]} reservas";
            if (txtReservasMartes != null)
                txtReservasMartes.Text = $"{diasSemana[DayOfWeek.Tuesday]} reservas";
            if (txtReservasMiercoles != null)
                txtReservasMiercoles.Text = $"{diasSemana[DayOfWeek.Wednesday]} reservas";
            if (txtReservasJueves != null)
                txtReservasJueves.Text = $"{diasSemana[DayOfWeek.Thursday]} reservas";
            if (txtReservasViernes != null)
                txtReservasViernes.Text = $"{diasSemana[DayOfWeek.Friday]} reservas";
        }

        private void DibujarGraficoBarras(Dictionary<DayOfWeek, int> diasSemana)
        {
            var borderGrafico = FindName("borderGrafico") as Border;
            if (borderGrafico == null)
            {
                Console.WriteLine("No se encontró el control borderGrafico");
                return;
            }

            borderGrafico.Child = null;

            Canvas canvas = new Canvas
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F8FAFC"))
            };

            int maxValor = diasSemana.Values.Max();
            if (maxValor == 0) maxValor = 1;

            double anchoCanvas = 350;
            double altoCanvas = 350;
            double margenIzquierdo = 40;
            double margenDerecho = 20;
            double margenSuperior = 30;
            double margenInferior = 50;

            double anchoUtil = anchoCanvas - margenIzquierdo - margenDerecho;
            double altoUtil = altoCanvas - margenSuperior - margenInferior;

            double anchoBarra = anchoUtil / 5 * 0.6;
            double espacioEntreBarra = (anchoUtil - (anchoBarra * 5)) / 6;

            string[] diasNombres = { "L", "M", "M", "J", "V" };
            DayOfWeek[] diasOrden =
            {
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday
            };

            for (int i = 0; i <= 5; i++)
            {
                double y = margenSuperior + (altoUtil * i / 5);

                Line linea = new Line
                {
                    X1 = margenIzquierdo,
                    Y1 = y,
                    X2 = anchoCanvas - margenDerecho,
                    Y2 = y,
                    Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E2E8F0")),
                    StrokeThickness = 1,
                    StrokeDashArray = new DoubleCollection { 2, 2 }
                };
                canvas.Children.Add(linea);

                int valor = (int)(maxValor * (5 - i) / 5);
                TextBlock txtValor = new TextBlock
                {
                    Text = valor.ToString(),
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94A3B8")),
                    FontSize = 10,
                    Width = 30,
                    TextAlignment = TextAlignment.Right
                };
                Canvas.SetLeft(txtValor, 5);
                Canvas.SetTop(txtValor, y - 7);
                canvas.Children.Add(txtValor);
            }

            for (int i = 0; i < 5; i++)
            {
                DayOfWeek dia = diasOrden[i];
                int cantidad = diasSemana[dia];

                double x = margenIzquierdo + espacioEntreBarra + (i * (anchoBarra + espacioEntreBarra));
                double alturaBarra = maxValor > 0 ? (cantidad * altoUtil / maxValor) : 0;
                double y = margenSuperior + altoUtil - alturaBarra;

                Rectangle barra = new Rectangle
                {
                    Width = anchoBarra,
                    Height = alturaBarra,
                    Fill = new LinearGradientBrush(
                        (Color)ColorConverter.ConvertFromString("#6366F1"),
                        (Color)ColorConverter.ConvertFromString("#8B5CF6"),
                        90
                    ),
                    RadiusX = 6,
                    RadiusY = 6
                };

                barra.Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Colors.Black,
                    Opacity = 0.2,
                    BlurRadius = 8,
                    ShadowDepth = 0
                };

                Canvas.SetLeft(barra, x);
                Canvas.SetTop(barra, y);
                canvas.Children.Add(barra);

                if (cantidad > 0)
                {
                    TextBlock txtCantidad = new TextBlock
                    {
                        Text = cantidad.ToString(),
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E293B")),
                        FontSize = 13,
                        FontWeight = FontWeights.Bold,
                        TextAlignment = TextAlignment.Center,
                        Width = anchoBarra
                    };
                    Canvas.SetLeft(txtCantidad, x);
                    Canvas.SetTop(txtCantidad, y - 20);
                    canvas.Children.Add(txtCantidad);
                }

                TextBlock txtDia = new TextBlock
                {
                    Text = diasNombres[i],
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748B")),
                    FontSize = 12,
                    FontWeight = FontWeights.SemiBold,
                    TextAlignment = TextAlignment.Center,
                    Width = anchoBarra
                };
                Canvas.SetLeft(txtDia, x);
                Canvas.SetTop(txtDia, altoCanvas - margenInferior + 10);
                canvas.Children.Add(txtDia);
            }

            borderGrafico.Child = canvas;
        }

        private void LimpiarGraficoYResumen()
        {
            if (txtReservasLunes != null) txtReservasLunes.Text = "0 reservas";
            if (txtReservasMartes != null) txtReservasMartes.Text = "0 reservas";
            if (txtReservasMiercoles != null) txtReservasMiercoles.Text = "0 reservas";
            if (txtReservasJueves != null) txtReservasJueves.Text = "0 reservas";
            if (txtReservasViernes != null) txtReservasViernes.Text = "0 reservas";

            var borderGrafico = FindName("borderGrafico") as Border;
            if (borderGrafico != null)
            {
                StackPanel panel = new StackPanel
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                Border iconBorder = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EEF2FF")),
                    CornerRadius = new CornerRadius(20),
                    Width = 80,
                    Height = 80,
                    Padding = new Thickness(20),
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                TextBlock txtSinDatos = new TextBlock
                {
                    Text = "Sin datos para mostrar",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94A3B8")),
                    FontSize = 14,
                    FontWeight = FontWeights.SemiBold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 10, 0, 0)
                };

                panel.Children.Add(iconBorder);
                panel.Children.Add(txtSinDatos);
                borderGrafico.Child = panel;
            }
        }

        // ============ MÓDULO: FACTURACIÓN (COMPRAS) ============
        private void CargarCompras()
        {
            try
            {
                this.Cursor = Cursors.Wait;
                var resultado = detalleCompraService.ObtenerTodos();

                if (resultado.Exito)
                {
                    if (resultado.DataList != null && resultado.DataList.Count > 0)
                    {
                        compras = new ObservableCollection<DetalleCompra>(resultado.DataList);
                        AplicarFiltrosCompras();
                        CargarMetricasCompras();
                        Console.WriteLine($"Se cargaron {compras.Count} compras");
                    }
                    else
                    {
                        compras = new ObservableCollection<DetalleCompra>();
                        if (dgTodasCompras != null)
                            dgTodasCompras.ItemsSource = compras;
                        if (txtTotalCompras != null)
                            txtTotalCompras.Text = "Total: 0 facturas";
                        CargarMetricasCompras();
                        MessageBox.Show("No hay facturas registradas en el sistema.",
                                      "Información",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show($"Error al cargar facturas:\n\n{resultado.Mensaje}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    compras = new ObservableCollection<DetalleCompra>();
                    if (dgTodasCompras != null)
                        dgTodasCompras.ItemsSource = compras;
                    if (txtTotalCompras != null)
                        txtTotalCompras.Text = "Total: 0 facturas";
                    CargarMetricasCompras();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado al cargar facturas:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                compras = new ObservableCollection<DetalleCompra>();
                if (dgTodasCompras != null)
                    dgTodasCompras.ItemsSource = compras;
                if (txtTotalCompras != null)
                    txtTotalCompras.Text = "Total: 0 facturas";
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        // NUEVO: Botón para agregar factura
        private void BtnAgregarFactura_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MessageBox.Show("Funcionalidad para agregar nueva factura.\n\n" +
                              "Aquí puedes crear una ventana de diálogo (AgregarFacturaView) " +
                              "para permitir al administrador crear una nueva factura/compra.",
                              "Agregar Nueva Factura",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);

                // TODO: Implementar ventana de diálogo para agregar factura
                // AgregarFacturaView agregarView = new AgregarFacturaView();
                // bool? resultado = agregarView.ShowDialog();
                // if (resultado == true)
                // {
                //     CargarCompras();
                //     CargarMetricasCompras();
                // }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir ventana de agregar factura:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void AplicarFiltrosCompras()
        {
            if (dgTodasCompras == null || txtTotalCompras == null)
                return;

            if (compras == null || compras.Count == 0)
            {
                dgTodasCompras.ItemsSource = null;
                txtTotalCompras.Text = "Total: 0 facturas";
                return;
            }

            IEnumerable<DetalleCompra> comprasFiltradas = compras;

            string textoBusqueda = txtBuscarCompra?.Text?.ToLower().Trim();
            if (!string.IsNullOrWhiteSpace(textoBusqueda))
            {
                comprasFiltradas = comprasFiltradas.Where(c =>
                    c.CodigoCompra.ToString().Contains(textoBusqueda) ||
                    (c.NombreEstudiante != null && c.NombreEstudiante.ToLower().Contains(textoBusqueda)) ||
                    (c.DocumentoEstudiante != null && c.DocumentoEstudiante.Contains(textoBusqueda)) ||
                    (c.EstadoFactura != null && c.EstadoFactura.ToLower().Contains(textoBusqueda))
                );
            }

            if (dpFechaCompra?.SelectedDate.HasValue == true)
            {
                DateTime fechaSeleccionada = dpFechaCompra.SelectedDate.Value.Date;
                comprasFiltradas = comprasFiltradas.Where(c =>
                    c.FechaCompra.Date == fechaSeleccionada
                );
            }

            if (cmbEstadoFactura?.SelectedItem != null)
            {
                ComboBoxItem itemSeleccionado = cmbEstadoFactura.SelectedItem as ComboBoxItem;
                string estadoSeleccionado = itemSeleccionado?.Content?.ToString();

                if (!string.IsNullOrEmpty(estadoSeleccionado) && estadoSeleccionado != "Todos los estados")
                {
                    comprasFiltradas = comprasFiltradas.Where(c =>
                        c.EstadoFactura.Equals(estadoSeleccionado, StringComparison.OrdinalIgnoreCase)
                    );
                }
            }

            var listaFiltrada = comprasFiltradas.ToList();
            dgTodasCompras.ItemsSource = listaFiltrada;
            txtTotalCompras.Text = $"Total: {listaFiltrada.Count} facturas";
        }

        private void CargarMetricasCompras()
        {
            try
            {
                if (compras == null || compras.Count == 0)
                {
                    txtTotalComprasMetrica.Text = "0";
                    txtComprasPagadas.Text = "0";
                    txtComprasPendientes.Text = "0";
                    return;
                }

                txtTotalComprasMetrica.Text = compras.Count.ToString();
                int pagadas = compras.Count(c => c.EsPagada);
                txtComprasPagadas.Text = pagadas.ToString();
                int pendientes = compras.Count(c => c.EsPendiente);
                txtComprasPendientes.Text = pendientes.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar métricas de compras: {ex.Message}");
                txtTotalComprasMetrica.Text = "0";
                txtComprasPagadas.Text = "0";
                txtComprasPendientes.Text = "0";
            }
        }

        private void BtnCambiarEstadoCompra_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn == null) return;

                string nuevoEstado = btn.Tag?.ToString();
                if (string.IsNullOrEmpty(nuevoEstado))
                {
                    MessageBox.Show("Error al identificar el estado.",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    return;
                }

                var compra = btn.DataContext as DetalleCompra;

                if (compra == null)
                {
                    MessageBox.Show("No se pudo obtener la factura seleccionada.",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                if (compra.EstadoFactura == nuevoEstado)
                {
                    return;
                }

                if (nuevoEstado == "Pagado" && compra.EsPagada)
                {
                    MessageBox.Show("Esta factura ya está marcada como pagada.",
                                  "Información",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                    return;
                }

                if (nuevoEstado == "Cancelado" && compra.EsPagada)
                {
                    MessageBox.Show("No se puede cancelar una factura que ya ha sido pagada.",
                                  "Advertencia",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                string mensaje = $"¿Estás seguro que deseas cambiar el estado de la factura?\n\n" +
                                $"Estado actual: {compra.EstadoFacturaDisplay}\n" +
                                $"Nuevo estado: {nuevoEstado}\n\n" +
                                $"Código: {compra.CodigoCompra}\n" +
                                $"Estudiante: {compra.NombreEstudiante}\n" +
                                $"Monto: {compra.MontoTotalFormateado}";

                var result = MessageBox.Show(mensaje,
                                            "Confirmar Cambio de Estado",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    this.Cursor = Cursors.Wait;

                    var compraActualizar = new DetalleCompra
                    {
                        CodigoCompra = compra.CodigoCompra,
                        IdEstudiante = compra.IdEstudiante,
                        CantidadAlmuerzo = compra.CantidadAlmuerzo,
                        PrecioUnitario = compra.PrecioUnitario,
                        MontoTotal = compra.MontoTotal,
                        EstadoFactura = nuevoEstado
                    };

                    var resultadoActualizar = detalleCompraService.Actualizar(compraActualizar);
                    this.Cursor = Cursors.Arrow;

                    if (resultadoActualizar.Exito)
                    {
                        compra.EstadoFactura = nuevoEstado;
                        dgTodasCompras.Items.Refresh();
                        CargarMetricasCompras();

                        MessageBox.Show($"Estado actualizado exitosamente a: {nuevoEstado}",
                                      "Éxito",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Error al actualizar el estado:\n\n{resultadoActualizar.Mensaje}",
                                      "Error",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show($"Error al cambiar el estado:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void BtnVerDetalleCompra_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn == null) return;

                var compra = btn.DataContext as DetalleCompra;

                if (compra != null)
                {
                    string detalle = $"═══════════════════════════════════\n" +
                                   $"   DETALLE DE FACTURA\n" +
                                   $"═══════════════════════════════════\n\n" +
                                   $"Código: {compra.CodigoCompra}\n" +
                                   $"Estudiante: {compra.NombreEstudiante}\n" +
                                   $"Documento: {compra.DocumentoEstudiante}\n" +
                                   $"Fecha: {compra.FechaCompraFormateada}\n\n" +
                                   $"Cantidad: {compra.CantidadAlmuerzo} almuerzo(s)\n" +
                                   $"Precio Unitario: {compra.PrecioUnitarioFormateado}\n" +
                                   $"Monto Total: {compra.MontoTotalFormateado}\n\n" +
                                   $"Estado: {compra.EstadoFacturaDisplay}";

                    MessageBox.Show(detalle,
                                  "Detalle de Factura",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ver detalle:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void TxtBuscarCompra_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtPlaceholderCompra != null)
                txtPlaceholderCompra.Visibility = Visibility.Collapsed;
        }

        private void TxtBuscarCompra_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txtPlaceholderCompra != null && string.IsNullOrWhiteSpace(txtBuscarCompra?.Text))
            {
                txtPlaceholderCompra.Visibility = Visibility.Visible;
            }
        }

        private void TxtBuscarCompra_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtPlaceholderCompra != null)
            {
                if (!string.IsNullOrWhiteSpace(txtBuscarCompra?.Text))
                {
                    txtPlaceholderCompra.Visibility = Visibility.Collapsed;
                }
                else
                {
                    txtPlaceholderCompra.Visibility = Visibility.Visible;
                }
            }

            AplicarFiltrosCompras();
        }

        private void DpFechaCompra_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltrosCompras();
        }

        private void CmbEstadoFactura_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltrosCompras();
        }

        private void LimpiarFiltrosCompras()
        {
            if (txtBuscarCompra != null)
                txtBuscarCompra.Text = string.Empty;

            if (dpFechaCompra != null)
                dpFechaCompra.SelectedDate = null;

            if (cmbEstadoFactura != null)
                cmbEstadoFactura.SelectedIndex = 0;

            AplicarFiltrosCompras();
        }

        private void BtnLimpiarFiltrosCompras_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFiltrosCompras();
            MessageBox.Show("Filtros limpiados correctamente.",
                          "Información",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            timer?.Stop();
        }
    }
}