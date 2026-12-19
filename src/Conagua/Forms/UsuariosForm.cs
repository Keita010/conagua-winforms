using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Conagua.Data;

namespace Conagua.Forms
{
    public partial class UsuariosForm : Form
    {
        private readonly TextBox _txtId;
        private readonly TextBox _txtNombre;
        private readonly TextBox _txtCalle;
        private readonly TextBox _txtNumCasa;
        private readonly TextBox _txtTelefono;
        private readonly DateTimePicker _dtFecha;
        private readonly ComboBox _cbColonia;
        private readonly ComboBox _cbServicio;
        private readonly Button _btnEliminar;
        private readonly DataGridView _grid;
        private readonly Usuario _usuario = new();
        private int? _idSeleccionado;

        public UsuariosForm()
        {
            Ui.ConfigurarFormulario(this, "Usuarios", new Size(1040, 680));
            Label titulo = Ui.Titulo("Catálogo de usuarios", new Point(28, 18));

            Label lblId = Ui.Etiqueta("ID:", new Point(28, 72));
            _txtId = Ui.Campo(new Point(80, 68), 60, soloLectura: true);
            Label lblNombre = Ui.Etiqueta("Nombre:", new Point(160, 72));
            _txtNombre = Ui.Campo(new Point(226, 68), 300, maxLength: 48);
            Label lblFecha = Ui.Etiqueta("Registro:", new Point(550, 72));
            _dtFecha = Ui.Fecha(new Point(664, 68), 150);

            Label lblCalle = Ui.Etiqueta("Calle:", new Point(28, 112));
            _txtCalle = Ui.Campo(new Point(80, 108), 280, maxLength: 40);
            Label lblNumCasa = Ui.Etiqueta("Número:", new Point(380, 112));
            _txtNumCasa = Ui.Campo(new Point(452, 108), 80, maxLength: 16);
            Label lblTelefono = Ui.Etiqueta("Teléfono:", new Point(555, 112));
            _txtTelefono = Ui.Campo(new Point(640, 108), 150, maxLength: 16);
            _txtTelefono.KeyPress += txtTelefono_KeyPress;

            Label lblColonia = Ui.Etiqueta("Colonia:", new Point(28, 154));
            _cbColonia = Ui.Combo(new Point(112, 150), 330);
            Label lblServicio = Ui.Etiqueta("Servicio:", new Point(470, 154));
            _cbServicio = Ui.Combo(new Point(556, 150), 210);

            Button btnNuevo = Ui.BotonSecundario(
                "Nuevo", new Point(28, 200), btnNuevo_Click, ancho: 100);
            Button btnGuardar = Ui.Boton(
                "Guardar", new Point(138, 200), btnGuardar_Click, ancho: 110);
            _btnEliminar = Ui.BotonPeligro(
                "Eliminar", new Point(258, 200), btnEliminar_Click, ancho: 110);
            _btnEliminar.Enabled = false;
            Button btnSalir = Ui.BotonSecundario(
                "Salir", new Point(912, 200), btnSalir_Click, ancho: 100);

            _grid = Ui.Grid(new Point(28, 262), new Size(984, 380));
            _grid.CellClick += Grid_CellClick;

            Controls.AddRange(new Control[]
            {
                titulo, lblId, _txtId, lblNombre, _txtNombre, lblFecha, _dtFecha,
                lblCalle, _txtCalle, lblNumCasa, _txtNumCasa, lblTelefono, _txtTelefono,
                lblColonia, _cbColonia, lblServicio, _cbServicio,
                btnNuevo, btnGuardar, _btnEliminar, btnSalir, _grid
            });
            Load += UsuariosForm_Load;
        }

        private void UsuariosForm_Load(object sender, EventArgs e)
        {
            try
            {
                _cbColonia.DisplayMember = "nombre";
                _cbColonia.ValueMember = "id";
                _cbColonia.DataSource = Colonia.ListarParaSeleccion();
                _cbServicio.DisplayMember = "tipo";
                _cbServicio.ValueMember = "id";
                _cbServicio.DataSource = Servicio.Reporte();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudieron cargar los catálogos de apoyo.", ex);
            }
            CargarGrid();
            PrepararNuevo();
        }

        private void CargarGrid()
        {
            try
            {
                _grid.DataSource = Usuario.Reporte();
                GridStyle.Configurar(
                    _grid,
                    ("id", "ID"),
                    ("nombre", "Nombre"),
                    ("fecha_registro", "Registro"),
                    ("calle", "Calle"),
                    ("num_casa", "Núm."),
                    ("colonia", "Colonia"),
                    ("telefono", "Teléfono"),
                    ("servicio", "Servicio"));
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudieron cargar los usuarios.", ex);
            }
        }

        private void PrepararNuevo()
        {
            _idSeleccionado = null;
            _txtId.Clear();
            _txtNombre.Clear();
            _txtCalle.Clear();
            _txtNumCasa.Clear();
            _txtTelefono.Clear();
            _dtFecha.Value = DateTime.Now;
            _cbColonia.SelectedIndex = -1;
            _cbServicio.SelectedIndex = -1;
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
                DataTable table = Usuario.Consulta(id);
                if (table.Rows.Count == 0)
                {
                    return;
                }
                DataRow row = table.Rows[0];
                _idSeleccionado = id;
                _txtId.Text = id.ToString(CultureInfo.InvariantCulture);
                _txtNombre.Text = row["nombre"].ToString();
                _dtFecha.Value = Convert.ToDateTime(row["fecha_registro"]);
                _txtCalle.Text = row["calle"].ToString();
                _txtNumCasa.Text = row["num_casa"].ToString();
                _cbColonia.SelectedValue = Convert.ToInt32(
                    row["colonia_id"], CultureInfo.InvariantCulture);
                _cbServicio.SelectedValue = Convert.ToInt32(
                    row["servicio_id"], CultureInfo.InvariantCulture);
                _txtTelefono.Text = row["telefono"] == DBNull.Value
                    ? string.Empty
                    : row["telefono"].ToString();
                _btnEliminar.Enabled = true;
                _txtNombre.Focus();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo consultar el usuario.", ex);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            PrepararNuevo();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = _txtNombre.Text.Trim();
            string calle = _txtCalle.Text.Trim();
            string numCasa = _txtNumCasa.Text.Trim();
            string telefono = _txtTelefono.Text.Trim();
            if (nombre.Length == 0 || calle.Length == 0 || numCasa.Length == 0)
            {
                Dialogs.Warn(this, "Completa el nombre, la calle y el número de casa.");
                _txtNombre.Focus();
                return;
            }
            if (_cbColonia.SelectedValue == null)
            {
                Dialogs.Warn(this, "Selecciona una colonia.");
                _cbColonia.Focus();
                return;
            }
            if (_cbServicio.SelectedValue == null)
            {
                Dialogs.Warn(this, "Selecciona un servicio.");
                _cbServicio.Focus();
                return;
            }
            if (telefono.Length > 0 && !telefono.All(char.IsDigit))
            {
                Dialogs.Warn(this, "El teléfono solo debe contener números.");
                _txtTelefono.Focus();
                return;
            }

            try
            {
                bool updating = _idSeleccionado.HasValue;
                _usuario.Id = _idSeleccionado ?? 0;
                _usuario.Nombre = nombre;
                _usuario.FechaRegistro = _dtFecha.Value;
                _usuario.Calle = calle;
                _usuario.NumCasa = numCasa;
                _usuario.ColoniaId = Convert.ToInt32(
                    _cbColonia.SelectedValue, CultureInfo.InvariantCulture);
                _usuario.Telefono = telefono;
                _usuario.ServicioId = Convert.ToInt32(
                    _cbServicio.SelectedValue, CultureInfo.InvariantCulture);
                bool saved = updating ? _usuario.Actualizar() : _usuario.Guardar();
                if (!saved)
                {
                    Dialogs.Warn(this, "No se pudo guardar el usuario.");
                    return;
                }
                CargarGrid();
                Dialogs.Info(this, updating ? "Usuario actualizado." : "Usuario guardado.");
                PrepararNuevo();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo guardar el usuario.", ex);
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
                "¿Eliminar el usuario seleccionado?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (Usuario.Eliminar(id))
                {
                    CargarGrid();
                    Dialogs.Info(this, "Usuario eliminado.");
                    PrepararNuevo();
                }
                else
                {
                    Dialogs.Warn(this, "No se pudo eliminar el usuario.");
                }
            }
            catch (InvalidOperationException ex)
            {
                Dialogs.Warn(this, ex.Message);
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo eliminar el usuario.", ex);
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloNumeros(e);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
