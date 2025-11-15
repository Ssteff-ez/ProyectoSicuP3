using System;
using System.Data;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using ExcelDataReader;
using Microsoft.Office.Interop.Excel; // El mismo package que usaste en Windows Forms

namespace GUI.View
{
    public partial class ImportarEstudiantesExcel : System.Windows.Window
    {
        private System.Data.DataTable datosExcel;

        public bool DatosImportados { get; private set; }

        public ImportarEstudiantesExcel()
        {
            InitializeComponent();
            DatosImportados = false;

            // Registrar el proveedor de codificación para ExcelDataReader
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }

        private void BtnSeleccionarArchivo_Click(object sender, RoutedEventArgs e)
        {
            // MISMA LÓGICA QUE WINDOWS FORMS: OpenFileDialog con filtro de Excel
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Excel Workbook|*.xlsx|Excel 97-2003 Workbook|*.xls",
                Title = "Seleccionar archivo de Excel"
            };

            if (ofd.ShowDialog() == true) // En WPF se usa == true en lugar de == DialogResult.OK
            {
                try
                {
                    this.Cursor = System.Windows.Input.Cursors.Wait;
                    txtArchivoSeleccionado.Text = ofd.FileName;

                    // MISMA LÓGICA QUE WINDOWS FORMS: Abrir el archivo con File.Open
                    using (var stream = File.Open(ofd.FileName, FileMode.Open, FileAccess.Read))
                    {
                        // MISMA LÓGICA: Crear el lector de Excel con ExcelReaderFactory
                        using (IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream))
                        {
                            // MISMA LÓGICA: Convertir a DataSet con configuración
                            var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration()
                            {
                                ConfigureDataTable = (tableReader) => new ExcelDataTableConfiguration()
                                {
                                    UseHeaderRow = true // Primera fila como encabezado
                                }
                            });

                            // Obtener la primera hoja del Excel
                            datosExcel = dataSet.Tables[0];

                            // Asignar al DataGrid (equivalente a dataGridView1.DataSource en WinForms)
                            dgVistaPrevia.ItemsSource = datosExcel.DefaultView;

                            // MISMA LÓGICA: Personalizar nombres de columnas
                            PersonalizarNombresColumnas();

                            // Actualizar contador de registros
                            txtTotalRegistros.Text = $"{datosExcel.Rows.Count} registros cargados";

                            // Habilitar botón de importar
                            btnImportarDatos.IsEnabled = true;

                            MessageBox.Show($"Archivo cargado exitosamente.\n\n" +
                                          $"Se encontraron {datosExcel.Rows.Count} registros.",
                                          "Éxito",
                                          MessageBoxButton.OK,
                                         MessageBoxImage.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al leer el archivo de Excel:\n\n{ex.Message}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    LimpiarDatos();
                }
                finally
                {
                    this.Cursor = System.Windows.Input.Cursors.Arrow;
                }
            }
        }

        private void PersonalizarNombresColumnas()
        {
            // MISMA LÓGICA QUE WINDOWS FORMS: Cambiar nombres de columnas
            if (datosExcel != null && datosExcel.Columns.Count >= 11)
            {
                datosExcel.Columns[0].ColumnName = "Numero de identificacion";
                datosExcel.Columns[1].ColumnName = "Tipo de identificacion";
                datosExcel.Columns[2].ColumnName = "Nombres";
                datosExcel.Columns[3].ColumnName = "Apellidos";
                datosExcel.Columns[4].ColumnName = "Correo personal";
                datosExcel.Columns[5].ColumnName = "Correo institucional";
                datosExcel.Columns[6].ColumnName = "Lunes";
                datosExcel.Columns[7].ColumnName = "Martes";
                datosExcel.Columns[8].ColumnName = "Miercoles";
                datosExcel.Columns[9].ColumnName = "Jueves";
                datosExcel.Columns[10].ColumnName = "Viernes";

                // Actualizar el DataGrid
                dgVistaPrevia.ItemsSource = null;
                dgVistaPrevia.ItemsSource = datosExcel.DefaultView;
            }
        }

        private void BtnImportarDatos_Click(object sender, RoutedEventArgs e)
        {
            if (datosExcel == null || datosExcel.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para importar.",
                              "Advertencia",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                return;
            }

            // POR AHORA: Solo confirmar y cerrar la ventana para que los datos se muestren en AdminView
            MessageBox.Show($"Se cargarán {datosExcel.Rows.Count} registros en la grilla de estudiantes.",
                          "Cargar Datos",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);

            DatosImportados = true;
            this.DialogResult = true;
            this.Close();
        }

        // Propiedad para que AdminView pueda acceder a los datos cargados
        public System.Data.DataTable ObtenerDatosExcel()
        {
            return datosExcel;
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("¿Estás seguro que deseas cancelar?\n\nLos datos no se importarán.",
                                       "Confirmar",
                                       MessageBoxButton.YesNo,
                                       MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.DialogResult = false;
                this.Close();
            }
        }

        private void LimpiarDatos()
        {
            datosExcel = null;
            dgVistaPrevia.ItemsSource = null;
            txtArchivoSeleccionado.Text = "Ningún archivo seleccionado";
            txtTotalRegistros.Text = "0 registros cargados";
            btnImportarDatos.IsEnabled = false;
        }
    }
}