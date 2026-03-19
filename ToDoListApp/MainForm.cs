using System;
using System.Drawing;
using System.Windows.Forms;
using TodoListApp.Logic;

namespace TodoListApp
{
    public partial class MainForm : Form
    {
        private GestorTareas _gestor;
        private TextBox txtNuevaTarea;
        private FlowLayoutPanel panelTareas;
        private Label lblEstadisticas;

        public MainForm()
        {
            _gestor = new GestorTareas();
            InicializarInterfaz();
            ActualizarLista();
        }

        private void InicializarInterfaz()
        {
            this.Text = "SISTEMA DE GESTIÓN DE TAREAS";
            this.Size = new Size(620, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            Panel header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(20, 100, 200) };
            Label titulo = new Label { Text = "MI LISTA DE TAREAS", ForeColor = Color.White, Font = new Font("Segoe UI", 16, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            header.Controls.Add(titulo);

            txtNuevaTarea = new TextBox { Location = new Point(25, 80), Width = 420, Font = new Font("Segoe UI", 12) };
            Button btnAdd = new Button { Text = "Agregar", Location = new Point(460, 78), Width = 110, Height = 32, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnAdd.Click += (s, e) => {
                try
                {
                    _gestor.AgregarTarea(txtNuevaTarea.Text);
                    txtNuevaTarea.Clear();
                    ActualizarLista();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Validación"); }
            };

            panelTareas = new FlowLayoutPanel { Location = new Point(20, 130), Size = new Size(570, 400), AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Color.White };
            lblEstadisticas = new Label { Dock = DockStyle.Bottom, Height = 50, Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };

            this.Controls.AddRange(new Control[] { header, txtNuevaTarea, btnAdd, panelTareas, lblEstadisticas });
        }

        private void ActualizarLista()
        {
            panelTareas.Controls.Clear();
            foreach (var tarea in _gestor.ObtenerTodas())
            {
                Panel fila = new Panel { Width = 540, Height = 60, Margin = new Padding(5), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };

                CheckBox chk = new CheckBox { Checked = tarea.EstaCompletada, Location = new Point(15, 20), Width = 25 };
                chk.CheckedChanged += (s, e) => { _gestor.AlternarEstado(tarea.Id); ActualizarLista(); };

                Label lbl = new Label { Text = tarea.Descripcion, Location = new Point(45, 20), Width = 310, Font = new Font("Segoe UI", 10, tarea.EstaCompletada ? FontStyle.Strikeout : FontStyle.Regular) };

                Button btnDel = new Button { Text = "Eliminar Tarea", Location = new Point(375, 15), Width = 140, Height = 30, BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
                btnDel.Click += (s, e) => { _gestor.EliminarTarea(tarea.Id); ActualizarLista(); };

                fila.Controls.AddRange(new Control[] { chk, lbl, btnDel });
                panelTareas.Controls.Add(fila);
            }
            lblEstadisticas.Text = $"Total: {_gestor.TotalTareas} | Completadas: {_gestor.TotalCompletadas}";
        }
    }
}