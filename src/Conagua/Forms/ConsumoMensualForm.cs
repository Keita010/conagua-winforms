using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Conagua.Data;

namespace Conagua.Forms
{
    public partial class ConsumoMensualForm : Form
    {
        private readonly TextBox _txtIdConsumo;
        private readonly TextBox _txtIdUsuario;
        private readonly TextBox _txtNombreUsuario;
        private readonly TextBox _txtCalle;
        private readonly TextBox _txtNumCasa;
        private readonly TextBox _txtTelefono;
        private readonly TextBox _txtServicio;
        private readonly TextBox _txtConsumo;
        private readonly DateTimePicker _dtFecha;
        private readonly Label _lblCuota;
        private readonly Label _lblRango;
        private readonly Button _btnEliminar;
        private readonly DataGridView _grid;
        private readonly ConsumoMensual _consumo = new();
        private int? _idSeleccionado;
        private int _usuarioIdActual;
        private int _servicioIdActual;
        private int _tarifaActualId;
        private int _consumoM3Actual;
        private decimal _cuotaActual;

        public ConsumoMensualForm()
        {
            Ui.ConfigurarFormulario(this, "Consumo mensual", new Size(1120, 700));
            Label titulo = Ui.Titulo("Registro de consumo mensual", new Point(28, 18));
            Label seccionUsuario = Ui.Seccion("Datos del usuario", new Point(28, 62));

            Label lblIdUsuario = Ui.Etiqueta("ID usuario:", new Point(28, 104));
            _txtIdUsuario = Ui.Campo(new Point(130, 100), 70, maxLength: 9);
            _txtIdUsuario.KeyPress += txtIdUsuario_KeyPress;
            Label lblNombre = Ui.Etiqueta("Nombre:", new Point(230, 104));
            _txtNombreUsuario = Ui.Campo(
                new Point(300, 100), 280, soloLectura: true);
            Label lblTelefono = Ui.Etiqueta("Teléfono:", new Point(612, 104));
            _txtTelefono = Ui.Campo(new Point(690, 100), 140, soloLectura: true);

            Label lblCalle = Ui.Etiqueta("Calle:", new Point(28, 144));
            _txtCalle = Ui.Campo(new Point(130, 140), 300, soloLectura: true);
            Label lblNumCasa = Ui.Etiqueta("Número:", new Point(462, 144));
            _txtNumCasa = Ui.Campo(new Point(540, 140), 86, soloLectura: true);
            Label lblServicio = Ui.Etiqueta("Servicio:", new Point(652, 144));
            _txtServicio = Ui.Campo(new Point(724, 140), 150, soloLectura: true);

            Label seccionConsumo = Ui.Seccion("Datos del consumo", new Point(28, 188));
            Label lblIdConsumo = Ui.Etiqueta("ID consumo:", new Point(28, 230));
            _txtIdConsumo = Ui.Campo(new Point(130, 226), 65, soloLectura: true);
            Label lblFecha = Ui.Etiqueta("Fecha:", new Point(236, 230));
            _dtFecha = Ui.Fecha(new Point(294, 226), 140);
            Label lblConsumo = Ui.Etiqueta("Consumo (m³):", new Point(470, 230));
            _txtConsumo = Ui.Campo(new Point(590, 226), 80, maxLength: 9);
            _txtConsumo.KeyPress += txtConsumo_KeyPress;
            _txtConsumo.Leave += txtConsumo_Leave;
            Label lblCuotaTitulo = Ui.Etiqueta("Cuota:", new Point(706, 230));
            _lblCuota = new Label
            {
                AutoSize = true,
                Text = "—",
                Location = new Point(760, 225),
                ForeColor = Ui.Acento,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold)
            };
            Label lblRangoTitulo = Ui.Etiqueta("Rango:", new Point(886, 230));
            _lblRango = Ui.Etiqueta("—", new Point(942, 230));
            _lblRango.ForeColor = Color.FromArgb(100, 116, 139);

            Label nota = Ui.Etiqueta(
                "La cuota se calcula automáticamente según el servicio del usuario y " +
                "el rango de consumo.",
                new Point(28, 270));
            nota.Font = new Font("Segoe UI", 8.5F);
            nota.ForeColor = Color.FromArgb(100, 116, 139);

            Button btnNuevo = Ui.BotonSecundario(
                "Nuevo", new Point(28, 300), btnNuevo_Click, ancho: 100);
            Button btnGuardar = Ui.Boton(
                "Guardar", new Point(138, 300), btnGuardar_Click, ancho: 110);
            _btnEliminar = Ui.BotonPeligro(
                "Eliminar", new Point(258, 300), btnEliminar_Click, ancho: 110);
            _btnEliminar.Enabled = false;
            Button btnSalir = Ui.BotonSecundario(
                "Salir", new Point(992, 300), btnSalir_Click, ancho: 100);

            _grid = Ui.Grid(new Point(28, 356), new Size(1064, 310));
            _grid.CellClick += Grid_CellClick;

            Controls.AddRange(new Control[]
            {
                titulo, seccionUsuario, lblIdUsuario, _txtIdUsuario, lblNombre,
                _txtNombreUsuario, lblTelefono, _txtTelefono, lblCalle, _txtCalle,
                lblNumCasa, _txtNumCasa, lblServicio, _txtServicio, seccionConsumo,
                lblIdConsumo, _txtIdConsumo, lblFecha, _dtFecha, lblConsumo, _txtConsumo,
                lblCuotaTitulo, _lblCuota, lblRangoTitulo, _lblRango, nota,
                btnNuevo, btnGuardar, _btnEliminar, btnSalir, _grid
            });
            Load += ConsumoMensualForm_Load;
        }

        private void ConsumoMensualForm_Load(object sender, EventArgs e)
        {
            CargarGrid();
            PrepararNuevo();
        }

        private void CargarGrid()
        {
            try
            {
                _grid.DataSource = ConsumoMensual.Reporte();
                GridStyle.Configurar(
                    _grid,
                    ("id", "ID"),
                    ("usuario", "Usuario"),
                    ("servicio", "Servicio"),
                    ("consumo_m3", "Consumo (m³)"),
                    ("cuota", "Cuota ($)"),
                    ("fecha_consumo", "Fecha"),
                    ("calle", "Calle"));
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudieron cargar los consumos.", ex);
            }
        }

        private void PrepararNuevo()
        {
            _idSeleccionado = null;
            _usuarioIdActual = 0;
            _servicioIdActual = 0;
            LimpiarCalculo();
            _txtIdConsumo.Clear();
            _txtIdUsuario.Enabled = true;
            _txtIdUsuario.Clear();
            _txtNombreUsuario.Clear();
            _txtCalle.Clear();
            _txtNumCasa.Clear();
            _txtTelefono.Clear();
            _txtServicio.Clear();
            _txtConsumo.Clear();
            _dtFecha.Value = DateTime.Now;
            _btnEliminar.Enabled = false;
            ActiveControl = _txtIdUsuario;
            _txtIdUsuario.Focus();
        }

        private bool CargarUsuario(int id, bool mostrarAviso)
        {
            if (id <= 0)
            {
                if (mostrarAviso)
                {
                    Dialogs.Warn(this, "Escribe un código de usuario válido.");
                }
                return false;
            }

            try
            {
                DataTable table = Usuario.Consulta(id);
                if (table.Rows.Count == 0)
                {
                    if (mostrarAviso)
                    {
                        Dialogs.Warn(this, "Usuario inexistente.");
                    }
                    return false;
                }
                DataRow row = table.Rows[0];
                _usuarioIdActual = id;
                _txtIdUsuario.Text = id.ToString(CultureInfo.InvariantCulture);
                _txtNombreUsuario.Text = row["nombre"].ToString();
                _txtCalle.Text = row["calle"].ToString();
                _txtNumCasa.Text = row["num_casa"].ToString();
                _txtTelefono.Text = row["telefono"] == DBNull.Value
                    ? string.Empty
                    : row["telefono"].ToString();
                _servicioIdActual = Convert.ToInt32(
                    row["servicio_id"], CultureInfo.InvariantCulture);
                _txtServicio.Text = Servicio.ObtenerTipo(_servicioIdActual);
                _txtIdUsuario.Enabled = false;
                return true;
            }
            catch (Exception ex)
            {
                if (mostrarAviso)
                {
                    Dialogs.Error(this, "No se pudo consultar el usuario.", ex);
                }
                return false;
            }
        }

        private void txtIdUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloNumeros(e);
            if (e.KeyChar != (char)Keys.Enter)
            {
                return;
            }
            if (!FormInput.TryParseEntero(_txtIdUsuario.Text, out int id) || id <= 0)
            {
                Dialogs.Warn(this, "Escribe un código de usuario válido.");
                _txtIdUsuario.SelectAll();
                _txtIdUsuario.Focus();
                return;
            }
            if (CargarUsuario(id, true))
            {
                _txtConsumo.Focus();
            }
            else
            {
                _txtIdUsuario.SelectAll();
                _txtIdUsuario.Focus();
            }
        }

        private void txtConsumo_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloNumeros(e);
        }

        private void txtConsumo_Leave(object sender, EventArgs e)
        {
            if (_usuarioIdActual <= 0)
            {
                return;
            }
            bool hasText = _txtConsumo.Text.Trim().Length > 0;
            ActualizarCalculo(hasText);
        }

        private bool ActualizarCalculo(bool mostrarAviso)
        {
            if (_servicioIdActual <= 0)
            {
                LimpiarCalculo();
                if (mostrarAviso)
                {
                    Dialogs.Warn(this, "Carga un usuario antes de calcular la tarifa.");
                }
                return false;
            }
            string texto = _txtConsumo.Text.Trim();
            if (texto.Length == 0)
            {
                LimpiarCalculo();
                if (mostrarAviso)
                {
                    Dialogs.Warn(this, "Escribe el consumo mensual en m³.");
                }
                return false;
            }
            if (!FormInput.TryParseEntero(texto, out int consumo) || consumo < 0)
            {
                LimpiarCalculo();
                if (mostrarAviso)
                {
                    Dialogs.Warn(
                        this, "El consumo debe ser un número entero mayor o igual a cero.");
                }
                return false;
            }

            try
            {
                Tarifa tarifa = Tarifa.ObtenerAplicable(_servicioIdActual, consumo);
                _tarifaActualId = tarifa.Id;
                _consumoM3Actual = consumo;
                _cuotaActual = tarifa.Cuota;
                _lblCuota.Text = tarifa.Cuota.ToString("N2", CultureInfo.CurrentCulture);
                _lblRango.Text =
                    tarifa.ConsumoMin.ToString(CultureInfo.InvariantCulture) + " - " +
                    tarifa.ConsumoMax.ToString(CultureInfo.InvariantCulture) + " m³";
                return true;
            }
            catch (InvalidOperationException ex)
            {
                LimpiarCalculo();
                if (mostrarAviso)
                {
                    Dialogs.Warn(this, ex.Message);
                }
                return false;
            }
            catch (Exception ex)
            {
                LimpiarCalculo();
                if (mostrarAviso)
                {
                    Dialogs.Error(this, "No se pudo calcular la tarifa.", ex);
                }
                return false;
            }
        }

        private void LimpiarCalculo()
        {
            _tarifaActualId = 0;
            _consumoM3Actual = 0;
            _cuotaActual = 0m;
            _lblCuota.Text = "—";
            _lblRango.Text = "—";
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _grid.Rows.Count)
            {
                return;
            }
            string idText = _grid.Rows[e.RowIndex].Cells["id"].Value?.ToString() ?? string.Empty;
            if (!int.TryParse(idText, out int id))
            {
                return;
            }

            try
            {
                DataTable table = ConsumoMensual.Consulta(id);
                if (table.Rows.Count == 0)
                {
                    return;
                }
                DataRow row = table.Rows[0];
                int usuarioId = Convert.ToInt32(
                    row["usuario_id"], CultureInfo.InvariantCulture);
                if (!CargarUsuario(usuarioId, true))
                {
                    return;
                }
                _idSeleccionado = id;
                _txtIdConsumo.Text = id.ToString(CultureInfo.InvariantCulture);
                _txtConsumo.Text = row["consumo_m3"].ToString();
                _dtFecha.Value = Convert.ToDateTime(row["fecha_consumo"]);
                ActualizarCalculo(false);
                _btnEliminar.Enabled = true;
                _txtConsumo.Focus();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo consultar el consumo.", ex);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            PrepararNuevo();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_usuarioIdActual <= 0)
            {
                Dialogs.Warn(this, "Carga un usuario válido antes de guardar.");
                _txtIdUsuario.Focus();
                return;
            }
            if (!ActualizarCalculo(true))
            {
                _txtConsumo.Focus();
                return;
            }

            try
            {
                bool updating = _idSeleccionado.HasValue;
                _consumo.Id = _idSeleccionado ?? 0;
                _consumo.UsuarioId = _usuarioIdActual;
                _consumo.TarifaId = _tarifaActualId;
                _consumo.ConsumoM3 = _consumoM3Actual;
                _consumo.FechaConsumo = _dtFecha.Value;
                _consumo.Cuota = _cuotaActual;
                bool saved = updating ? _consumo.Actualizar() : _consumo.Guardar();
                if (!saved)
                {
                    Dialogs.Warn(this, "No se pudo guardar el consumo.");
                    return;
                }
                CargarGrid();
                Dialogs.Info(
                    this, updating ? "Consumo actualizado." : "Consumo registrado.");
                PrepararNuevo();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo guardar el consumo.", ex);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!_idSeleccionado.HasValue)
            {
                return;
            }
            int id = _idSeleccionado.Value;
            DialogResult confirmation = MessageBox.Show(
                this,
                "¿Eliminar el consumo seleccionado?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (ConsumoMensual.Eliminar(id))
                {
                    CargarGrid();
                    Dialogs.Info(this, "Consumo eliminado.");
                    PrepararNuevo();
                }
                else
                {
                    Dialogs.Warn(this, "No se pudo eliminar el consumo.");
                }
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo eliminar el consumo.", ex);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
