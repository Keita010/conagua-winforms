using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Conagua.Data;

namespace Conagua.Forms
{
    public partial class CiudadesForm : Form
    {
        private readonly TextBox _txtId;
        private readonly TextBox _txtNombre;
        private readonly Button _btnEliminar;
        private readonly DataGridView _grid;
        private readonly Ciudad _ciudad = new();
        private int? _idSeleccionado;

        public CiudadesForm()
        {
            Ui.ConfigurarFormulario(this, "Ciudades", new Size(820, 560));
            Label titulo = Ui.Titulo("Catálogo de ciudades", new Point(28, 18));
            Label lblId = Ui.Etiqueta("ID:", new Point(28, 78));
            _txtId = Ui.Campo(new Point(100, 74), 80, soloLectura: true);
            Label lblNombre = Ui.Etiqueta("Nombre:", new Point(28, 118));
            _txtNombre = Ui.Campo(new Point(100, 114), 420, maxLength: 45);

            Button btnNuevo = Ui.BotonSecundario(
                "Nuevo", new Point(28, 164), btnNuevo_Click, ancho: 100);
            Button btnGuardar = Ui.Boton(
                "Guardar", new Point(138, 164), btnGuardar_Click, ancho: 110);
            _btnEliminar = Ui.BotonPeligro(
                "Eliminar", new Point(258, 164), btnEliminar_Click, ancho: 110);
            _btnEliminar.Enabled = false;
            Button btnSalir = Ui.BotonSecundario(
                "Salir", new Point(692, 164), btnSalir_Click, ancho: 100);

            _grid = Ui.Grid(new Point(28, 224), new Size(764, 300));
            _grid.CellClick += Grid_CellClick;

            Controls.AddRange(new Control[]
            {
                titulo, lblId, _txtId, lblNombre, _txtNombre,
                btnNuevo, btnGuardar, _btnEliminar, btnSalir, _grid
            });
            Load += CiudadesForm_Load;
        }

        private void CiudadesForm_Load(object sender, EventArgs e)
        {
            CargarGrid();
            PrepararNuevo();
        }

        private void CargarGrid()
        {
            try
            {
                _grid.DataSource = Ciudad.Reporte();
                GridStyle.Configurar(_grid, ("id", "ID"), ("nombre", "Ciudad"));
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudieron cargar las ciudades.", ex);
            }
        }

        private void PrepararNuevo()
        {
            _idSeleccionado = null;
            _txtId.Clear();
            _txtNombre.Clear();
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
            DataGridViewRow row = _grid.Rows[e.RowIndex];
            string idText = row.Cells["id"].Value?.ToString() ?? string.Empty;
            if (!int.TryParse(idText, out int id))
            {
                return;
            }
            _idSeleccionado = id;
            _txtId.Text = id.ToString(CultureInfo.InvariantCulture);
            _txtNombre.Text = row.Cells["nombre"].Value?.ToString() ?? string.Empty;
            _btnEliminar.Enabled = true;
            _txtNombre.Focus();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            PrepararNuevo();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = _txtNombre.Text.Trim();
            if (nombre.Length == 0)
            {
                Dialogs.Warn(this, "Escribe el nombre de la ciudad.");
                _txtNombre.Focus();
                return;
            }

            try
            {
                if (Ciudad.ExisteNombre(nombre, _idSeleccionado))
                {
                    Dialogs.Warn(this, "Ya existe una ciudad con ese nombre.");
                    _txtNombre.Focus();
                    return;
                }
                bool updating = _idSeleccionado.HasValue;
                _ciudad.Id = _idSeleccionado ?? 0;
                _ciudad.Nombre = nombre;
                bool saved = updating ? _ciudad.Actualizar() : _ciudad.Guardar();
                if (!saved)
                {
                    Dialogs.Warn(this, "No se pudo guardar la ciudad.");
                    return;
                }
                CargarGrid();
                Dialogs.Info(this, updating ? "Ciudad actualizada." : "Ciudad guardada.");
                PrepararNuevo();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo guardar la ciudad.", ex);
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
                "¿Eliminar la ciudad seleccionada?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (Ciudad.Eliminar(id))
                {
                    CargarGrid();
                    Dialogs.Info(this, "Ciudad eliminada.");
                    PrepararNuevo();
                }
                else
                {
                    Dialogs.Warn(this, "No se pudo eliminar la ciudad.");
                }
            }
            catch (InvalidOperationException ex)
            {
                Dialogs.Warn(this, ex.Message);
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo eliminar la ciudad.", ex);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
