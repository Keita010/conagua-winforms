using System.Windows.Forms;

namespace Conagua.Forms
{
    internal static class GridStyle
    {
        public static void Configurar(
            DataGridView grid,
            params (string Columna, string Encabezado)[] columnas)
        {
            foreach ((string columna, string encabezado) in columnas)
            {
                if (!grid.Columns.Contains(columna))
                {
                    continue;
                }
                grid.Columns[columna].HeaderText = encabezado;
                if (columna is "cuota")
                {
                    grid.Columns[columna].DefaultCellStyle.Format = "N2";
                }
                if (columna is "fecha_registro" or "fecha_consumo")
                {
                    grid.Columns[columna].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
            }
            grid.ClearSelection();
        }
    }
}
