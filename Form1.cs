using ClosedXML.Excel;
using System.Text;
namespace TransformarTxT
{
    public partial class Convertidor : Form
    {
        public Convertidor()
        {
            InitializeComponent();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Archivos de excel(*.xlsx)|*.xlsx|Todos los archivos (*.*)|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Ruta del archivo
                var workbook = new XLWorkbook(openFileDialog1.FileName);
                var worksheet = workbook.Worksheet(1); // Primer hoja
                var sb = new StringBuilder();
                foreach (var row in worksheet.RowsUsed().Skip(1)) // Saltar encabezados
                {
                    string codigo = row.Cell(1).GetValue<string>();  // Columna A
                    //string descripcion = row.Cell(2).GetValue<string>();  // Columna B
                    string cantidad = row.Cell(3).GetValue<string>();  // Columna C
                    string zonaCompleta = row.Cell(4).GetValue<string>();  // Columna D
                    string zona = zonaCompleta.Length >= 3 ? zonaCompleta.Substring(0, 3) : zonaCompleta; // Primeros 3 caracteres de la Columna D
                    string responsableCompleto = row.Cell(5).GetValue<string>();  // Columna E
                    string responsable = responsableCompleto.Length >= 3 ? responsableCompleto.Substring(0, 3) : responsableCompleto; // Primeros 3 caracteres de la Columna D
                    string conteo = "1";
                    string fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");


                    sb.AppendLine($"{codigo},{cantidad},{conteo},{zona},{responsable},{fecha}");
                }
                // Configurar diálogo
                saveFileDialog1.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
                saveFileDialog1.FileName = "LayoutImportacion.txt";

                // Mostrar el diálogo
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // Guardar el archivo TXT
                    File.WriteAllText(saveFileDialog1.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show("Archivo guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Guardado cancelado.", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
