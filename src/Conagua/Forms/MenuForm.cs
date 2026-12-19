using System;
using System.Drawing;
using System.Windows.Forms;
using Conagua.Database;
using Conagua.Security;

namespace Conagua.Forms
{
    public partial class MenuForm : Form
    {
        private readonly Label _lblSesion;
        private readonly Label _lblAccesos;
        private readonly ToolStripMenuItem _administracionItem;

        public bool LogoutRequested { get; private set; }

        public MenuForm()
        {
            Ui.ConfigurarFormulario(
                this, "Sistema de Gestión CONAGUA - Menú principal", new Size(1000, 590));
            BackColor = Color.White;

            var menu = new MenuStrip { BackColor = Color.White };
            var catalogos = new ToolStripMenuItem("Ca&tálogos");
            var ciudades = new ToolStripMenuItem("&Ciudades");
            var colonias = new ToolStripMenuItem("C&olonias");
            var usuarios = new ToolStripMenuItem("&Usuarios");
            ciudades.Click += (_, _) => AbrirFormulario(new CiudadesForm());
            colonias.Click += (_, _) => AbrirFormulario(new ColoniasForm());
            usuarios.Click += (_, _) => AbrirFormulario(new UsuariosForm());
            catalogos.DropDownItems.AddRange(new ToolStripItem[] { ciudades, colonias, usuarios });

            var consumo = new ToolStripMenuItem("&Consumo mensual");
            consumo.Click += (_, _) => AbrirFormulario(new ConsumoMensualForm());

            _administracionItem = new ToolStripMenuItem("&Administración");
            var tarifas = new ToolStripMenuItem("&Tarifas");
            var usuariosSistema = new ToolStripMenuItem("&Usuarios del sistema");
            var respaldar = new ToolStripMenuItem("&Respaldar BD");
            var restaurar = new ToolStripMenuItem("Rest&aurar BD");
            tarifas.Click += (_, _) => AbrirAdministracion(new TarifasForm());
            usuariosSistema.Click += (_, _) => AbrirAdministracion(new UsuariosSistemaForm());
            respaldar.Click += respaldar_Click;
            restaurar.Click += restaurar_Click;
            _administracionItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                tarifas, usuariosSistema, new ToolStripSeparator(), respaldar, restaurar
            });

            var sesion = new ToolStripMenuItem("&Sesión");
            var cerrarSesion = new ToolStripMenuItem("&Cerrar sesión");
            var salir = new ToolStripMenuItem("&Salir");
            cerrarSesion.Click += (_, _) =>
            {
                LogoutRequested = true;
                AppSession.Cerrar();
                Close();
            };
            salir.Click += (_, _) => Application.Exit();
            sesion.DropDownItems.AddRange(new ToolStripItem[] { cerrarSesion, salir });

            menu.Items.AddRange(new ToolStripItem[]
            {
                catalogos, consumo, _administracionItem, sesion
            });
            MainMenuStrip = menu;

            Label titulo = Ui.Titulo("Sistema de Gestión CONAGUA", new Point(36, 56));
            _lblSesion = Ui.Etiqueta("Sesión:", new Point(40, 108));
            _lblSesion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _lblSesion.ForeColor = Ui.Acento;
            Label ayuda = Ui.Etiqueta(
                "Selecciona una opción del menú superior para comenzar.", new Point(40, 140));
            ayuda.ForeColor = Color.FromArgb(71, 85, 105);

            var portada = new PictureBox
            {
                Image = AppImages.Portada,
                Location = new Point(40, 188),
                Size = new Size(420, 260),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            Label accesosTitulo = Ui.Seccion("Accesos de tu rol", new Point(520, 196));
            _lblAccesos = Ui.Etiqueta(string.Empty, new Point(520, 236));
            _lblAccesos.Font = new Font("Segoe UI", 10.5F);
            _lblAccesos.MaximumSize = new Size(420, 0);

            Label aviso = Ui.Etiqueta(
                "Proyecto académico sin afiliación con la Comisión Nacional del Agua.",
                new Point(40, 540));
            aviso.ForeColor = Color.FromArgb(100, 116, 139);
            aviso.Font = new Font("Segoe UI", 8.5F);

            Controls.AddRange(new Control[]
            {
                menu, titulo, _lblSesion, ayuda, portada, accesosTitulo, _lblAccesos, aviso
            });
            Load += MenuForm_Load;
            FormClosing += MenuForm_FormClosing;
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            bool admin = AppSession.EsAdministrador;
            _lblSesion.Text =
                "Sesión: " + AppSession.UsuarioActual + " (" + AppSession.RolActual + ")";
            _administracionItem.Visible = admin;
            _lblAccesos.Text = admin
                ? "• Catálogos: ciudades, colonias y usuarios\n" +
                  "• Consumo mensual\n• Tarifas\n• Usuarios del sistema\n" +
                  "• Respaldo y restauración de la base de datos"
                : "• Catálogos: ciudades, colonias y usuarios\n• Consumo mensual";
        }

        private void MenuForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !LogoutRequested)
            {
                Application.Exit();
            }
        }

        private void AbrirFormulario(Form formulario)
        {
            Hide();
            formulario.FormClosed += (_, args) =>
            {
                if (args.CloseReason == CloseReason.UserClosing && !IsDisposed)
                {
                    Show();
                }
            };
            formulario.Show();
        }

        private void AbrirAdministracion(Form formulario)
        {
            if (!ExigirAdministrador("Solo un administrador puede acceder a esta sección."))
            {
                return;
            }
            AbrirFormulario(formulario);
        }

        private void respaldar_Click(object sender, EventArgs e)
        {
            if (!ExigirAdministrador("Solo un administrador puede respaldar la base de datos."))
            {
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Guardar respaldo",
                Filter = "Archivos SQL (*.sql)|*.sql",
                FileName = "respaldo_conaguadb_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".sql"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                DatabaseBackup.Backup(dialog.FileName);
                Dialogs.Info(this, "Respaldo generado correctamente.");
            }
            catch (Exception ex)
            {
                Dialogs.Error(
                    this,
                    "No se pudo generar el respaldo. Verifica que mysqldump esté en el PATH.\n\n" +
                    ex.Message);
            }
        }

        private void restaurar_Click(object sender, EventArgs e)
        {
            if (!ExigirAdministrador("Solo un administrador puede restaurar la base de datos."))
            {
                return;
            }

            using var dialog = new OpenFileDialog
            {
                Title = "Elegir respaldo SQL",
                Filter = "Archivos SQL (*.sql)|*.sql"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                this,
                "Se reemplazarán los datos actuales con el archivo seleccionado. ¿Continuar?",
                "Restaurar base de datos",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DatabaseBackup.Restore(dialog.FileName);
                Dialogs.Info(this, "Base de datos restaurada correctamente.");
            }
            catch (Exception ex)
            {
                Dialogs.Error(
                    this,
                    "No se pudo restaurar la base de datos. Verifica que mysql esté en el PATH " +
                    "y que el archivo sea un respaldo válido.\n\n" + ex.Message);
            }
        }

        private bool ExigirAdministrador(string mensaje)
        {
            if (AppSession.EsAdministrador)
            {
                return true;
            }
            Dialogs.Warn(this, mensaje);
            return false;
        }
    }
}
