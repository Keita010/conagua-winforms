using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Conagua.Data;

namespace Conagua.Forms
{
    public partial class ColoniasForm : Form
    {
        private readonly TextBox _txtId;
        private readonly TextBox _txtNombre;
        private readonly TextBox _txtCodigoPostal;
        private readonly ComboBox _cbCiudad;
        private readonly Button _btnEliminar;
        private readonly DataGridView _grid;
        private readonly Colonia _colonia = new();
        private int? _idSeleccionado;

        public ColoniasForm()
        {
            Ui.ConfigurarFormulario(this, "Colonias", new Size(880, 600));
            Label titulo = Ui.Titulo("Catálogo de colonias", new Point(28, 18));
            Label lblId = Ui.Etiqueta("ID:", new Point(28, 78));
            _txtId = Ui.Campo(new Point(90, 74), 70, soloLectura: true);
            Label lblNombre = Ui.Etiqueta("Nombre:", new Point(190, 78));
            _txtNombre = Ui.Campo(new Point(272, 74), 300, maxLength: 48);
            Label lblCp = Ui.Etiqueta("C.P.:", new Point(600, 78));
            _txtCodigoPostal = Ui.Campo(new Point(680, 74), 120, maxLength: 8);
            _txtCodigoPostal.KeyPress += txtCodigoPostal_KeyPress;

            Label lblCiudad = Ui.Etiqueta("Ciudad:", new Point(28, 118));
            _cbCiudad = Ui.Combo(new Point(110, 114), 360);

            Button btnNuevo = Ui.BotonSecundario(
                "Nuevo", new Point(28, 164), btnNuevo_Click, ancho: 100);
            Button btnGuardar = Ui.Boton(
                "Guardar", new Point(138, 164), btnGuardar_Click, ancho: 110);
            _btnEliminar = Ui.BotonPeligro(
                "Eliminar", new Point(258, 164), btnEliminar_Click, ancho: 110);
            _btnEliminar.Enabled = false;
            Button btnSalir = Ui.BotonSecundario(
                "Salir", new Point(752, 164), btnSalir_Click, ancho: 100);

            _grid = Ui.Grid(new Point(28, 224), new Size(824, 330));
            _grid.CellClick += Grid_CellClick;

            Controls.AddRange(new Control[]
            {
                titulo, lblId, _txtId, lblNombre, _txtNombre, lblCp, _txtCodigoPostal,
                lblCiudad, _cbCiudad, btnNuevo, btnGuardar, _btnEliminar, btnSalir, _grid
            });
            Load += ColoniasForm_Load;
        }

        private void ColoniasForm_Load(object sender, EventArgs e)
        {
            try
            {
                _cbCiudad.DisplayMember = "nombre";
                _cbCiudad.ValueMember = "id";
                _cbCiudad.DataSource = Ciudad.Reporte();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudieron cargar las ciudades.", ex);
            }
            CargarGrid();
            PrepararNuevo();
        }

        private void CargarGrid()
        {
            try
            {
                _grid.DataSource = Colonia.Reporte();
                GridStyle.Configurar(
                    _grid,
                    ("id", "ID"),
                    ("nombre", "Colonia"),
                    ("codigo_postal", "C.P."),
                    ("ciudad", "Ciudad"));
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudieron cargar las colonias.", ex);
            }
        }

        private void PrepararNuevo()
        {
            _idSeleccionado = null;
            _txtId.Clear();
            _txtNombre.Clear();
            _txtCodigoPostal.Clear();
            _cbCiudad.SelectedIndex = -1;
            _btnEliminar.Enabled = false;
            ActiveControl = _txtNombre;
            _txtNombre.Focus();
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
                System.Data.DataTable table = Colonia.Consulta(id);
                if (table.Rows.Count == 0)
                {
                    return;
                }
                System.Data.DataRow row = table.Rows[0];
                _idSeleccionado = id;
                _txtId.Text = id.ToString(CultureInfo.InvariantCulture);
                _txtNombre.Text = row["nombre"].ToString();
                _txtCodigoPostal.Text = row["codigo_postal"] == DBNull.Value
                    ? string.Empty
                    : row["codigo_postal"].ToString();
                _cbCiudad.SelectedValue = Convert.ToInt32(
                    row["ciudad_id"], CultureInfo.InvariantCulture);
                _btnEliminar.Enabled = true;
                _txtNombre.Focus();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo consultar la colonia.", ex);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            PrepararNuevo();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = _txtNombre.Text.Trim();
            string codigoPostal = _txtCodigoPostal.Text.Trim();
            if (nombre.Length == 0)
            {
                Dialogs.Warn(this, "Escribe el nombre de la colonia.");
                _txtNombre.Focus();
                return;
            }
            if (_cbCiudad.SelectedValue == null)
            {
                Dialogs.Warn(this, "Selecciona una ciudad.");
                _cbCiudad.Focus();
                return;
            }
            if (codigoPostal.Length > 0 && !int.TryParse(codigoPostal, out _))
            {
                Dialogs.Warn(this, "El código postal debe contener solo números.");
                _txtCodigoPostal.Focus();
                return;
            }

            try
            {
                int ciudadId = Convert.ToInt32(
                    _cbCiudad.SelectedValue, CultureInfo.InvariantCulture);
                if (Colonia.ExisteNombre(nombre, ciudadId, _idSeleccionado))
                {
                    Dialogs.Warn(this, "Ya existe una colonia con ese nombre en la ciudad.");
                    _txtNombre.Focus();
                    return;
                }
                bool updating = _idSeleccionado.HasValue;
                _colonia.Id = _idSeleccionado ?? 0;
                _colonia.Nombre = nombre;
                _colonia.CodigoPostal = codigoPostal;
                _colonia.CiudadId = ciudadId;
                bool saved = updating ? _colonia.Actualizar() : _colonia.Guardar();
                if (!saved)
                {
                    Dialogs.Warn(this, "No se pudo guardar la colonia.");
                    return;
                }
                CargarGrid();
                Dialogs.Info(this, updating ? "Colonia actualizada." : "Colonia guardada.");
                PrepararNuevo();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo guardar la colonia.", ex);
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
                "¿Eliminar la colonia seleccionada?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (Colonia.Eliminar(id))
                {
                    CargarGrid();
                    Dialogs.Info(this, "Colonia eliminada.");
                    PrepararNuevo();
                }
                else
                {
                    Dialogs.Warn(this, "No se pudo eliminar la colonia.");
                }
            }
            catch (InvalidOperationException ex)
            {
                Dialogs.Warn(this, ex.Message);
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo eliminar la colonia.", ex);
            }
        }

        private void txtCodigoPostal_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloNumeros(e);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
