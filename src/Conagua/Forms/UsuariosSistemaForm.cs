using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Conagua.Data;
using Conagua.Security;

namespace Conagua.Forms
{
    public partial class UsuariosSistemaForm : Form
    {
        private readonly TextBox _txtId;
        private readonly TextBox _txtUsuario;
        private readonly TextBox _txtClave;
        private readonly ComboBox _cbRol;
        private readonly Label _lblClaveAyuda;
        private readonly Button _btnEliminar;
        private readonly DataGridView _grid;
        private readonly UsuarioSistema _usuario = new();
        private int? _idSeleccionado;

        public UsuariosSistemaForm()
        {
            Ui.ConfigurarFormulario(this, "Usuarios del sistema", new Size(900, 600));
            Label titulo = Ui.Titulo("Usuarios del sistema", new Point(28, 18));
            Label lblId = Ui.Etiqueta("ID:", new Point(28, 72));
            _txtId = Ui.Campo(new Point(80, 68), 60, soloLectura: true);
            Label lblUsuario = Ui.Etiqueta("Usuario:", new Point(170, 72));
            _txtUsuario = Ui.Campo(new Point(250, 68), 220, maxLength: 20);
            Label lblRol = Ui.Etiqueta("Rol:", new Point(500, 72));
            _cbRol = Ui.Combo(new Point(550, 68), 180);

            Label lblClave = Ui.Etiqueta("Contraseña:", new Point(28, 116));
            _txtClave = Ui.Campo(
                new Point(116, 112), 260, maxLength: 100, contrasena: true);
            _lblClaveAyuda = Ui.Etiqueta("Mínimo 8 caracteres.", new Point(394, 104));
            _lblClaveAyuda.Font = new Font("Segoe UI", 8.5F);
            _lblClaveAyuda.ForeColor = Color.FromArgb(100, 116, 139);

            Button btnNuevo = Ui.BotonSecundario(
                "Nuevo", new Point(28, 164), btnNuevo_Click, ancho: 100);
            Button btnGuardar = Ui.Boton(
                "Guardar", new Point(138, 164), btnGuardar_Click, ancho: 110);
            _btnEliminar = Ui.BotonPeligro(
                "Eliminar", new Point(258, 164), btnEliminar_Click, ancho: 110);
            _btnEliminar.Enabled = false;
            Button btnSalir = Ui.BotonSecundario(
                "Salir", new Point(772, 164), btnSalir_Click, ancho: 100);

            _grid = Ui.Grid(new Point(28, 224), new Size(844, 330));
            _grid.CellClick += Grid_CellClick;

            Controls.AddRange(new Control[]
            {
                titulo, lblId, _txtId, lblUsuario, _txtUsuario, lblRol, _cbRol,
                lblClave, _txtClave, _lblClaveAyuda,
                btnNuevo, btnGuardar, _btnEliminar, btnSalir, _grid
            });
            Load += UsuariosSistemaForm_Load;
        }

        private void UsuariosSistemaForm_Load(object sender, EventArgs e)
        {
            if (!AppSession.EsAdministrador)
            {
                Dialogs.Warn(this, "Solo un administrador puede gestionar usuarios del sistema.");
                Close();
                return;
            }
            _cbRol.Items.AddRange(Roles.Todos);
            CargarGrid();
            PrepararNuevo();
        }

        private void CargarGrid()
        {
            try
            {
                _grid.DataSource = UsuarioSistema.Reporte();
                GridStyle.Configurar(
                    _grid,
                    ("id", "ID"),
                    ("usuario", "Usuario"),
                    ("rol", "Rol"));
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudieron cargar los usuarios del sistema.", ex);
            }
        }

        private void PrepararNuevo()
        {
            _idSeleccionado = null;
            _txtId.Clear();
            _txtUsuario.Clear();
            _txtUsuario.Enabled = true;
            _txtClave.Clear();
            _txtClave.Enabled = true;
            _cbRol.SelectedIndex = -1;
            _lblClaveAyuda.Text = "Mínimo 8 caracteres.";
            _btnEliminar.Enabled = false;
            ActiveControl = _txtUsuario;
            _txtUsuario.Focus();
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
                DataTable table = UsuarioSistema.Consulta(id);
                if (table.Rows.Count == 0)
                {
                    return;
                }
                DataRow row = table.Rows[0];
                _idSeleccionado = id;
                _txtId.Text = id.ToString(CultureInfo.InvariantCulture);
                _txtUsuario.Text = row["usuario"].ToString();
                _txtUsuario.Enabled = false;
                _txtClave.Clear();
                _cbRol.SelectedItem = row["rol"].ToString();
                _lblClaveAyuda.Text = "Deja la contraseña vacía para conservar la actual.";
                _btnEliminar.Enabled = true;
                _cbRol.Focus();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo consultar el usuario del sistema.", ex);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            PrepararNuevo();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string usuario = _txtUsuario.Text.Trim();
            string clave = _txtClave.Text;
            string rol = _cbRol.SelectedItem?.ToString() ?? string.Empty;
            if (usuario.Length == 0)
            {
                Dialogs.Warn(this, "Escribe el nombre de usuario.");
                _txtUsuario.Focus();
                return;
            }
            if (!Roles.EsValido(rol))
            {
                Dialogs.Warn(this, "Selecciona un rol.");
                _cbRol.Focus();
                return;
            }

            try
            {
                if (!_idSeleccionado.HasValue)
                {
                    if (clave.Length < 8)
                    {
                        Dialogs.Warn(
                            this, "La contraseña debe tener al menos 8 caracteres.");
                        _txtClave.Focus();
                        return;
                    }
                    if (UsuarioSistema.ExisteUsuario(usuario))
                    {
                        Dialogs.Warn(this, "Ya existe un usuario con ese nombre.");
                        _txtUsuario.Focus();
                        return;
                    }
                    _usuario.Usuario = usuario;
                    _usuario.Clave = clave;
                    _usuario.Rol = rol;
                    if (!_usuario.Guardar())
                    {
                        Dialogs.Warn(this, "No se pudo crear el usuario.");
                        return;
                    }
                    CargarGrid();
                    Dialogs.Info(this, "Usuario creado.");
                    PrepararNuevo();
                }
                else
                {
                    if (clave.Length > 0 && clave.Length < 8)
                    {
                        Dialogs.Warn(
                            this, "La contraseña debe tener al menos 8 caracteres.");
                        _txtClave.Focus();
                        return;
                    }
                    if (_idSeleccionado.Value == AppSession.UsuarioId
                        && !string.Equals(
                            rol, AppSession.RolActual, StringComparison.OrdinalIgnoreCase))
                    {
                        Dialogs.Warn(
                            this, "No puedes cambiar tu propio rol en la sesión actual.");
                        _cbRol.Focus();
                        return;
                    }
                    _usuario.Id = _idSeleccionado.Value;
                    _usuario.Rol = rol;
                    if (!_usuario.Actualizar(clave))
                    {
                        Dialogs.Warn(this, "No se pudo actualizar el usuario.");
                        return;
                    }
                    CargarGrid();
                    Dialogs.Info(this, "Usuario actualizado.");
                    PrepararNuevo();
                }
            }
            catch (InvalidOperationException ex)
            {
                Dialogs.Warn(this, ex.Message);
            }
            catch (ArgumentException ex)
            {
                Dialogs.Warn(this, ex.Message);
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo guardar el usuario del sistema.", ex);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!_idSeleccionado.HasValue)
            {
                return;
            }
            int id = _idSeleccionado.Value;
            if (id == AppSession.UsuarioId)
            {
                Dialogs.Warn(
                    this, "No puedes eliminar el usuario con el que iniciaste sesión.");
                return;
            }

            try
            {
                DataTable table = UsuarioSistema.Consulta(id);
                string rol = table.Rows.Count > 0 ? table.Rows[0]["rol"].ToString() : string.Empty;
                if (string.Equals(rol, Roles.Administrador, StringComparison.OrdinalIgnoreCase)
                    && UsuarioSistema.ContarAdministradores() <= 1)
                {
                    Dialogs.Warn(this, "Debe quedar al menos un administrador.");
                    return;
                }

                DialogResult confirmation = MessageBox.Show(
                    this,
                    "¿Eliminar al usuario " + _txtUsuario.Text.Trim() + "?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (confirmation != DialogResult.Yes)
                {
                    return;
                }

                if (UsuarioSistema.Eliminar(id))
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
                Dialogs.Error(this, "No se pudo eliminar el usuario del sistema.", ex);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
