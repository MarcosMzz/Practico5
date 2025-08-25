using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;  // ← Esta línea es la clave

namespace Practico5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += new EventHandler(Form1_Load); // Asociamos el evento Load
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;

            // Columna Nombre
            DataGridViewTextBoxColumn colNombre = new DataGridViewTextBoxColumn();
            colNombre.HeaderText = "Nombre";
            colNombre.Name = "Nombre";
            colNombre.DefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dataGridView1.Columns.Add(colNombre);

            // Columna Apellido
            DataGridViewTextBoxColumn colApellido = new DataGridViewTextBoxColumn();
            colApellido.HeaderText = "Apellido";
            colApellido.Name = "Apellido";
            colApellido.DefaultCellStyle.Font = new Font("Times New Roman", 10, FontStyle.Italic);
            dataGridView1.Columns.Add(colApellido);

            // Columna Fecha de Nacimiento
            DataGridViewTextBoxColumn colFecha = new DataGridViewTextBoxColumn();
            colFecha.HeaderText = "Fecha";
            colFecha.Name = "Fecha";
            dataGridView1.Columns.Add(colFecha);

            // Columna Sexo
            DataGridViewTextBoxColumn colSexo = new DataGridViewTextBoxColumn();
            colSexo.HeaderText = "Sexo";
            colSexo.Name = "Sexo";
            dataGridView1.Columns.Add(colSexo);

            // Columna Saldo
            DataGridViewTextBoxColumn colSaldo = new DataGridViewTextBoxColumn();
            colSaldo.HeaderText = "Saldo";
            colSaldo.Name = "Saldo";
            dataGridView1.Columns.Add(colSaldo);

            // Columna Foto (imagen)
            DataGridViewImageColumn colFotoImg = new DataGridViewImageColumn();
            colFotoImg.HeaderText = "Foto (imagen)";
            colFotoImg.Name = "FotoImg";
            colFotoImg.ImageLayout = DataGridViewImageCellLayout.Stretch;
            dataGridView1.Columns.Add(colFotoImg);

            // Columna Foto (ruta de la imagen)
            DataGridViewTextBoxColumn colFoto = new DataGridViewTextBoxColumn();
            colFoto.HeaderText = "Foto";
            colFoto.Name = "Foto";
            dataGridView1.Columns.Add(colFoto);

            // Columna Botón Eliminar
            DataGridViewButtonColumn colEliminar = new DataGridViewButtonColumn();
            colEliminar.HeaderText = "Acciones";
            colEliminar.Name = "Eliminar";
            colEliminar.Text = "Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;
            dataGridView1.Columns.Add(colEliminar);
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }


        private void BTClickFoto(object sender, EventArgs e)
        {
            // Configuro el filtro para que muestre solo imágenes
            openFileDialog1.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog1.Title = "Seleccione una foto";

            // Abro el diálogo
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Guardo la ruta seleccionada
                string ruta = openFileDialog1.FileName;

                // Muestro la ruta en el TextBox
                TBFoto.Text = ruta;

                // Cargo la imagen en el PictureBox
                pictureBox1.Image = Image.FromFile(ruta);

                // Ajusto la forma de mostrar la imagen
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void TBMayuscMin(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox != null && !string.IsNullOrEmpty(textBox.Text))
            {
                // Guardar la posición actual del cursor
                int selectionStart = textBox.SelectionStart;
                int selectionLength = textBox.SelectionLength;

                // Capitalizar la primera letra y el resto en minúscula
                string capitalizedText = char.ToUpper(textBox.Text[0]) + textBox.Text.Substring(1).ToLower();

                // Actualizar el texto solo si cambió para evitar bucles infinitos
                if (textBox.Text != capitalizedText)
                {
                    textBox.Text = capitalizedText;

                    // Restaurar la posición del cursor
                    textBox.SelectionStart = selectionStart;
                    textBox.SelectionLength = selectionLength;
                }
            }
        }

        private void mensajeAlerta(string tipoDeDato)
        {
            MessageBox.Show(
        "Por favor ingrese un " + tipoDeDato + " valido","Campo obligatorio",MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }

        private void BTGuardarDatosGrid(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TBNombre.Text))
            {
                mensajeAlerta("nombre");
                TBNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(TBApellido.Text))
            {
                mensajeAlerta("apellido");
                TBApellido.Focus();
                return;
            }
            // ---------------------------
            // 1. Normalizar Nombre y Apellido
            string nombre = TBNombre.Text;
            string apellido = TBApellido.Text;

            // ---------------------------
            // 2. Fecha de nacimiento
            string fecha = DTFechaNacimiento.Value.ToShortDateString();

            // ---------------------------
            // 3. Sexo según RadioButton
            string sexo = RBHombre.Checked ? "Hombre" : "Mujer";

            // ---------------------------
            // 4. Saldo (validar que sea un número entero)
            int saldo;
            if (!int.TryParse(TBSaldo.Text, out saldo))
            {
                mensajeAlerta("Saldo");
                TBSaldo.Focus();
                return;
            }

            // ---------------------------
            // 5. Foto (ruta y validación)
            string rutaFoto = TBFoto.Text;
            if (string.IsNullOrEmpty(rutaFoto) || !File.Exists(rutaFoto))
            {
                mensajeAlerta("Foto");
                TBFoto.Focus();
                return;
            }

            // ---------------------------
            // 6. Crear un nombre único para la foto para evitar sobrescribir
            string nombreArchivo = Path.GetFileNameWithoutExtension(rutaFoto); // nombre original sin extensión
            string extension = Path.GetExtension(rutaFoto);                     // extensión (.jpg, .png, etc.)
            string nombreUnico = $"{nombreArchivo}_{DateTime.Now.Ticks}{extension}"; // agregar timestamp
            string destino = Path.Combine(Application.StartupPath, "Fotos", nombreUnico);

            // Copiar la imagen a la carpeta Fotos
            File.Copy(rutaFoto, destino);

            // Ruta final que se va a guardar en la columna del grid
            string rutaFotoProyecto = destino;

            // ---------------------------
            // 7. Crear objeto Image desde la ruta dentro del proyecto
            Image img = Image.FromFile(rutaFotoProyecto);

            // ---------------------------
            // 8. Agregar fila al DataGridView
            int rowIndex = dataGridView1.Rows.Add(nombre, apellido, fecha, sexo, saldo, img, rutaFotoProyecto);

            // ---------------------------
            // 9. Pintar fila de rojo si el saldo es menor a 50
            if (saldo < 50)
            {
                dataGridView1.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
            }

            // ---------------------------
            // 10. Mostrar la imagen en el PictureBox
            pictureBox1.Image = img;
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

            // ---------------------------
            // 11. Seleccionar automáticamente la fila recién agregada
            dataGridView1.ClearSelection();                   // limpiar selección anterior
            dataGridView1.Rows[rowIndex].Selected = true;    // seleccionar la fila nueva
            dataGridView1.FirstDisplayedScrollingRowIndex = rowIndex; // opcional: hacer scroll a la fila
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Revisamos si se hizo click en la columna "Eliminar"
            if (e.ColumnIndex == dataGridView1.Columns["Eliminar"].Index && e.RowIndex >= 0)
            {
                DialogResult resultado = MessageBox.Show(
                    "¿Está seguro que desea eliminar este registro?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resultado == DialogResult.Yes)
                {
                    // Opcional: eliminar la foto de la carpeta Fotos
                    string rutaFoto = dataGridView1.Rows[e.RowIndex].Cells["Foto"].Value.ToString();
                    if (File.Exists(rutaFoto))
                    {
                        //File.Delete(rutaFoto); // descomentá si querés borrar la foto física
                    }

                    // Borrar la fila del grid
                    dataGridView1.Rows.RemoveAt(e.RowIndex);
                }
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dataGridView1.SelectedRows[0];

                // Actualizamos los TextBox
                TBNombre.Text = fila.Cells["Nombre"].Value.ToString();
                TBApellido.Text = fila.Cells["Apellido"].Value.ToString();
                TBSaldo.Text = fila.Cells["Saldo"].Value.ToString();

                // Actualizamos el DateTimePicker
                DateTime fecha;
                if (DateTime.TryParse(fila.Cells["Fecha"].Value.ToString(), out fecha))
                {
                    DTFechaNacimiento.Value = fecha;
                }

                // Actualizamos los RadioButtons
                string sexo = fila.Cells["Sexo"].Value.ToString();
                if (sexo == "Masculino")
                {
                    RBHombre.Checked = true;
                }
                else
                {
                    RBMujer.Checked = true;
                }

                // Actualizamos el PictureBox
                string rutaFoto = fila.Cells["Foto"].Value.ToString();
                if (File.Exists(rutaFoto))
                {
                    pictureBox1.Image = Image.FromFile(rutaFoto);
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }

        private void TBSaldoSoloNumeros(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                // If the pressed key is not a control character or a digit,
                // set e.Handled to true to suppress the key press.
                e.Handled = true;
            }
        }

        private void TBNYASoloLetras(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // If the character is not a letter and not a control character,
                // set e.Handled to true to suppress the character input.
                e.Handled = true;
            }
        }
    }
}
