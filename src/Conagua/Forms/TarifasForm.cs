using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Conagua.Data;
using Conagua.Security;

namespace Conagua.Forms
{
    public partial class TarifasForm : Form
    {
        private readonly TextBox _txtId;
        private readonly ComboBox _cbServicio;
        private readonly TextBox _txtMin;
        private readonly TextBox _txtMax;
        private readonly TextBox _txtCuota;
        private readonly Button _btnEliminar;
        private readonly DataGridView _grid;
        private readonly Tarifa _tarifa = new();
        private int? _idSeleccionado;

        public TarifasForm()
        {
            Ui.ConfigurarFormulario(this, "Tarifas", new Size(900, 620));
            Label titulo = Ui.Titulo("Tarifas por consumo", new Point(28, 18));
            Label lblId = Ui.Etiqueta("ID:", new Point(28, 72));
            _txtId = Ui.Campo(new Point(80, 68), 65, soloLectura: true);
            Label lblServicio = Ui.Etiqueta("Servicio:", new Point(170, 72));
            _cbServicio = Ui.Combo(new Point(260, 68), 230);

            Label lblMin = Ui.Etiqueta("Consumo mínimo (m³):", new Point(28, 114));
            _txtMin = Ui.Campo(new Point(190, 110), 90, maxLength: 9);
            _txtMin.KeyPress += txtMin_KeyPress;
            Label lblMax = Ui.Etiqueta("Consumo máximo (m³):", new Point(316, 114));
            _txtMax = Ui.Campo(new Point(480, 110), 90, maxLength: 9);
            _txtMax.KeyPress += txtMax_KeyPress;
            Label lblCuota = Ui.Etiqueta("Cuota ($):", new Point(606, 114));
            _txtCuota = Ui.Campo(new Point(692, 110), 120, maxLength: 12);
            _txtCuota.KeyPress += txtCuota_KeyPress;

            Label nota = Ui.Etiqueta(
                "Los rangos de consumo no deben traslaparse dentro del mismo servicio.",
                new Point(28, 148));
            nota.ForeColor = Color.FromArgb(100, 116, 139);
            nota.Font = new Font("Segoe UI", 8.5F);

            Button btnNuevo = Ui.BotonSecundario(
                "Nuevo", new Point(28, 180), btnNuevo_Click, ancho: 100);
            Button btnGuardar = Ui.Boton(
                "Guardar", new Point(138, 180), btnGuardar_Click, ancho: 110);
            _btnEliminar = Ui.BotonPeligro(
                "Eliminar", new Point(258, 180), btnEliminar_Click, ancho: 110);
            _btnEliminar.Enabled = false;
            Button btnSalir = Ui.BotonSecundario(
                "Salir", new Point(772, 180), btnSalir_Click, ancho: 100);

            _grid = Ui.Grid(new Point(28, 236), new Size(844, 340));
            _grid.CellClick += Grid_CellClick;

            Controls.AddRange(new Control[]
            {
                titulo, lblId, _txtId, lblServicio, _cbServicio,
                lblMin, _txtMin, lblMax, _txtMax, lblCuota, _txtCuota, nota,
                btnNuevo, btnGuardar, _btnEliminar, btnSalir, _grid
            });
            Load += TarifasForm_Load;
        }

        private void TarifasForm_Load(object sender, EventArgs e)
        {
            if (!AppSession.EsAdministrador)
            {
                Dialogs.Warn(this, "Solo un administrador puede gestionar tarifas.");
                Close();
                return;
            }
            try
            {
                _cbServicio.DisplayMember = "tipo";
                _cbServicio.ValueMember = "id";
                _cbServicio.DataSource = Servicio.Reporte();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudieron cargar los servicios.", ex);
            }
            CargarGrid();
            PrepararNuevo();
        }

        private void CargarGrid()
        {
            try
            {
                _grid.DataSource = Tarifa.Reporte();
                GridStyle.Configurar(
                    _grid,
                    ("id", "ID"),
                    ("servicio", "Servicio"),
                    ("consumo_min", "Mín. (m³)"),
                    ("consumo_max", "Máx. (m³)"),
                    ("cuota", "Cuota ($)"));
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudieron cargar las tarifas.", ex);
            }
        }

        private void PrepararNuevo()
        {
            _idSeleccionado = null;
            _txtId.Clear();
            _txtMin.Clear();
            _txtMax.Clear();
            _txtCuota.Clear();
            _cbServicio.SelectedIndex = -1;
            _btnEliminar.Enabled = false;
            ActiveControl = _cbServicio;
            _cbServicio.Focus();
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
                DataTable table = Tarifa.Consulta(id);
                if (table.Rows.Count == 0)
                {
                    return;
                }
                DataRow row = table.Rows[0];
                _idSeleccionado = id;
                _txtId.Text = id.ToString(CultureInfo.InvariantCulture);
                _cbServicio.SelectedValue = Convert.ToInt32(
                    row["servicio_id"], CultureInfo.InvariantCulture);
                _txtMin.Text = row["consumo_min"].ToString();
                _txtMax.Text = row["consumo_max"].ToString();
                _txtCuota.Text = Convert.ToDecimal(
                    row["cuota"], CultureInfo.InvariantCulture)
                    .ToString("N2", CultureInfo.CurrentCulture);
                _btnEliminar.Enabled = true;
                _cbServicio.Focus();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo consultar la tarifa.", ex);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            PrepararNuevo();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_cbServicio.SelectedValue == null)
            {
                Dialogs.Warn(this, "Selecciona un servicio.");
                _cbServicio.Focus();
                return;
            }
            if (!FormInput.TryParseEntero(_txtMin.Text, out int consumoMin)
                || !FormInput.TryParseEntero(_txtMax.Text, out int consumoMax))
            {
                Dialogs.Warn(this, "Escribe consumos mínimos y máximos válidos.");
                _txtMin.Focus();
                return;
            }
            if (!FormInput.TryParseDecimal(_txtCuota.Text, out decimal cuota))
            {
                Dialogs.Warn(this, "Escribe una cuota válida.");
                _txtCuota.Focus();
                return;
            }
            if (!Tarifa.RangoValido(consumoMin, consumoMax, cuota))
            {
                Dialogs.Warn(
                    this,
                    "El consumo máximo debe ser mayor o igual al mínimo y los valores " +
                    "no pueden ser negativos.");
                _txtMin.Focus();
                return;
            }

            try
            {
                int servicioId = Convert.ToInt32(
                    _cbServicio.SelectedValue, CultureInfo.InvariantCulture);
                if (Tarifa.ExisteSolapamiento(
                        servicioId, consumoMin, consumoMax, _idSeleccionado))
                {
                    Dialogs.Warn(
                        this, "El rango se traslapa con otra tarifa del mismo servicio.");
                    _txtMin.Focus();
                    return;
                }
                bool updating = _idSeleccionado.HasValue;
                _tarifa.Id = _idSeleccionado ?? 0;
                _tarifa.ServicioId = servicioId;
                _tarifa.ConsumoMin = consumoMin;
                _tarifa.ConsumoMax = consumoMax;
                _tarifa.Cuota = cuota;
                bool saved = updating ? _tarifa.Actualizar() : _tarifa.Guardar();
                if (!saved)
                {
                    Dialogs.Warn(this, "No se pudo guardar la tarifa.");
                    return;
                }
                CargarGrid();
                Dialogs.Info(this, updating ? "Tarifa actualizada." : "Tarifa guardada.");
                PrepararNuevo();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo guardar la tarifa.", ex);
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
                "¿Eliminar la tarifa seleccionada?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (Tarifa.Eliminar(id))
                {
                    CargarGrid();
                    Dialogs.Info(this, "Tarifa eliminada.");
                    PrepararNuevo();
                }
                else
                {
                    Dialogs.Warn(this, "No se pudo eliminar la tarifa.");
                }
            }
            catch (InvalidOperationException ex)
            {
                Dialogs.Warn(this, ex.Message);
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo eliminar la tarifa.", ex);
            }
        }

        private void txtMin_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloNumeros(e);
        }

        private void txtMax_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloNumeros(e);
        }

        private void txtCuota_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloDecimales(e, _txtCuota);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
