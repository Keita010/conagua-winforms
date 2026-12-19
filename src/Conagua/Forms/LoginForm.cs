using System;
using System.Drawing;
using System.Windows.Forms;
using Conagua.Data;
using Conagua.Security;
using MySqlConnector;

namespace Conagua.Forms
{
    public partial class LoginForm : Form
    {
        private readonly TextBox _txtUsuario;
        private readonly TextBox _txtClave;

        public LoginForm()
        {
            Ui.ConfigurarFormulario(
                this, "Sistema de Gestión CONAGUA - Acceso", new Size(570, 260));
            BackColor = Color.White;

            var logo = new PictureBox
            {
                Image = AppImages.Login,
                Location = new Point(24, 30),
                Size = new Size(200, 135),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            Label titulo = Ui.Titulo("Iniciar sesión", new Point(256, 28));
            Label usuario = Ui.Etiqueta("Usuario:", new Point(258, 80));
            Label clave = Ui.Etiqueta("Contraseña:", new Point(258, 122));
            _txtUsuario = Ui.Campo(new Point(368, 76), 170, maxLength: 20);
            _txtClave = Ui.Campo(new Point(368, 118), 170, maxLength: 100, contrasena: true);
            Button acceder = Ui.Boton(
                "Acceder", new Point(368, 174), btnAcceder_Click, ancho: 170);
            Button salir = Ui.BotonSecundario(
                "Salir", new Point(258, 174), btnSalir_Click, ancho: 96);

            Controls.AddRange(new Control[]
            {
                logo, titulo, usuario, _txtUsuario, clave, _txtClave, acceder, salir
            });
            AcceptButton = acceder;
            Load += LoginForm_Load;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            ActiveControl = _txtUsuario;
        }

        private void btnAcceder_Click(object sender, EventArgs e)
        {
            string usuario = _txtUsuario.Text.Trim();
            string clave = _txtClave.Text;
            if (usuario.Length == 0 || clave.Length == 0)
            {
                Dialogs.Warn(this, "Escribe tu usuario y contraseña.");
                _txtUsuario.Focus();
                return;
            }

            try
            {
                if (!UsuarioSistema.Autenticar(usuario, clave, out int id, out string rol))
                {
                    Dialogs.Warn(this, "Usuario o contraseña incorrectos.");
                    _txtClave.Clear();
                    _txtClave.Focus();
                    return;
                }

                AppSession.Iniciar(id, usuario, rol);
                _txtClave.Clear();
                var menu = new MenuForm();
                menu.FormClosed += (_, _) =>
                {
                    if (menu.LogoutRequested && !IsDisposed)
                    {
                        _txtClave.Clear();
                        _txtUsuario.SelectAll();
                        Show();
                        _txtUsuario.Focus();
                    }
                    else if (!IsDisposed)
                    {
                        Close();
                    }
                };
                Hide();
                menu.Show();
            }
            catch (MySqlException)
            {
                Dialogs.Error(
                    this,
                    "No se pudo conectar con la base de datos. " +
                    "Revisa las variables CONAGUA_DB_* y que MySQL esté disponible.");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
