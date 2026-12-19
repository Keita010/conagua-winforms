using System.Drawing;
using System.Windows.Forms;

namespace Conagua.Forms
{
    internal static class Ui
    {
        public static readonly Color Fondo = Color.FromArgb(248, 250, 252);
        public static readonly Color Texto = Color.FromArgb(30, 41, 59);
        public static readonly Color Primario = Color.FromArgb(15, 62, 110);
        public static readonly Color Acento = Color.FromArgb(14, 116, 144);
        public static readonly Color Peligro = Color.FromArgb(185, 28, 28);
        public static readonly Color CampoLectura = Color.FromArgb(241, 245, 249);
        public static readonly Color Borde = Color.FromArgb(203, 213, 225);

        public static void ConfigurarFormulario(Form form, string titulo, Size cliente)
        {
            form.Text = titulo;
            form.ClientSize = cliente;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.BackColor = Fondo;
            form.Font = new Font("Segoe UI", 9.5F);
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
        }

        public static Label Titulo(string texto, Point ubicacion)
        {
            return new Label
            {
                AutoSize = true,
                Text = texto,
                Location = ubicacion,
                ForeColor = Primario,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold)
            };
        }

        public static Label Seccion(string texto, Point ubicacion)
        {
            return new Label
            {
                AutoSize = true,
                Text = texto,
                Location = ubicacion,
                ForeColor = Acento,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };
        }

        public static Label Etiqueta(string texto, Point ubicacion)
        {
            return new Label
            {
                AutoSize = true,
                Text = texto,
                Location = ubicacion,
                ForeColor = Texto,
                Font = new Font("Segoe UI", 9.5F)
            };
        }

        public static TextBox Campo(
            Point ubicacion,
            int ancho,
            int maxLength = 0,
            bool soloLectura = false,
            bool contrasena = false)
        {
            var textBox = new TextBox
            {
                Location = ubicacion,
                Width = ancho,
                Font = new Font("Segoe UI", 10.5F),
                BorderStyle = BorderStyle.FixedSingle,
                MaxLength = maxLength,
                ReadOnly = soloLectura
            };
            if (soloLectura)
            {
                textBox.BackColor = CampoLectura;
            }
            if (contrasena)
            {
                textBox.UseSystemPasswordChar = true;
            }
            return textBox;
        }

        public static ComboBox Combo(Point ubicacion, int ancho)
        {
            return new ComboBox
            {
                Location = ubicacion,
                Width = ancho,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10.5F),
                MaxDropDownItems = 12
            };
        }

        public static DateTimePicker Fecha(Point ubicacion, int ancho)
        {
            return new DateTimePicker
            {
                Location = ubicacion,
                Width = ancho,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Font = new Font("Segoe UI", 10.5F)
            };
        }

        public static Button Boton(
            string texto,
            Point ubicacion,
            System.EventHandler click,
            int ancho = 105)
        {
            Button button = CrearBotonBase(texto, ubicacion, click, ancho);
            button.BackColor = Acento;
            button.ForeColor = Color.White;
            return button;
        }

        public static Button BotonSecundario(
            string texto,
            Point ubicacion,
            System.EventHandler click,
            int ancho = 105)
        {
            Button button = CrearBotonBase(texto, ubicacion, click, ancho);
            button.BackColor = Color.FromArgb(226, 232, 240);
            button.ForeColor = Texto;
            return button;
        }

        public static Button BotonPeligro(
            string texto,
            Point ubicacion,
            System.EventHandler click,
            int ancho = 105)
        {
            Button button = CrearBotonBase(texto, ubicacion, click, ancho);
            button.BackColor = Peligro;
            button.ForeColor = Color.White;
            return button;
        }

        public static DataGridView Grid(Point ubicacion, Size tamano)
        {
            var grid = new DataGridView
            {
                Location = ubicacion,
                Size = tamano,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 32,
                RowTemplate = { Height = 28 }
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Texto;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.ForeColor = Texto;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 254);
            grid.DefaultCellStyle.SelectionForeColor = Texto;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            return grid;
        }

        private static Button CrearBotonBase(
            string texto,
            Point ubicacion,
            System.EventHandler click,
            int ancho)
        {
            var button = new Button
            {
                Text = texto,
                Location = ubicacion,
                Size = new Size(ancho, 36),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += click;
            return button;
        }
    }
}
