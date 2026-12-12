using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using SharpDX.DirectInput;
using System.Data;
using Microsoft.Data.SqlClient;

namespace EEZYBOT_ARM_MK2_Proyecto_final___Informatica_2
{


    public partial class Form1 : Form
    {

        // Instancia de nuestra clase de comunicación
        private ComunicacionESP32 esp32 = new ComunicacionESP32();

        // Variables de estado de los 4 servomotores
        private int anguloBase = 90;
        private int anguloHombro = 90;
        private int anguloCodo = 180;
        private int estadoPinza = 150;

        private int pasoGrados = 2; // 1 = Lento, 2 = Medio, 4 = Rápido

        // Diccionario que asocia: "Nombre de Secuencia" -> Lista de pasos ["90,90,90,0", ...]
        private Dictionary<string, List<string>> dicSecuencias = new Dictionary<string, List<string>>();

        // Variables para el reloj de tiempo de conexión y el mando
        private System.Windows.Forms.Timer timerConexion = new System.Windows.Forms.Timer();
        private DateTime inicioConexion;
        private System.Windows.Forms.Timer timerJoystick = new System.Windows.Forms.Timer();
        private bool joystickActivo = false;
        private bool modoAprendizaje = false;

        private bool reproduciendo = false;
        private DirectInput directInput = new DirectInput();
        private Joystick mandoPS4;

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int darkMode = 1;
            if (DwmSetWindowAttribute(this.Handle, 20, ref darkMode, sizeof(int)) != 0)
            {
                DwmSetWindowAttribute(this.Handle, 19, ref darkMode, sizeof(int));
            }
        }
        private string cadenaConexion = "Server=localhost;Database=BrazoRobotDB;Trusted_Connection=True;TrustServerCertificate=True;";

        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private void RegistrarOperacion(string categoria, string operacion)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    conexion.Open();
                    string query = "INSERT INTO controlOperaciones (hora, categoria, operacion) VALUES (@hora, @categoria, @operacion)";
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@hora", DateTime.Now);
                        cmd.Parameters.AddWithValue("@categoria", categoria);
                        cmd.Parameters.AddWithValue("@operacion", operacion);
                        cmd.ExecuteNonQuery();
                    }
                }

                lblSQL.Text = $"SQL histórico: {operacion}";
                CargarHistorialSQL();
            }
            catch (Exception ex)
            {
                lblSQL.Text = $"Error SQL: {ex.Message}";
            }
        }

        private void CargarHistorialSQL()
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    string query = "SELECT TOP 50 id AS [ID], FORMAT(hora, 'dd/MM/yyyy HH:mm:ss') AS [Fecha y Hora], categoria AS [Categoría], operacion AS [Operación] FROM controlOperaciones ORDER BY id DESC";
                    SqlDataAdapter adaptador = new SqlDataAdapter(query, conexion);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    dgvHistorial.DataSource = tabla;

                    if (dgvHistorial.Columns["ID"] != null)
                        dgvHistorial.Columns["ID"].FillWeight = 15;
                    if (dgvHistorial.Columns["Fecha y Hora"] != null)
                        dgvHistorial.Columns["Fecha y Hora"].FillWeight = 32;
                    if (dgvHistorial.Columns["Categoría"] != null)
                        dgvHistorial.Columns["Categoría"].FillWeight = 25;
                    if (dgvHistorial.Columns["Operación"] != null)
                        dgvHistorial.Columns["Operación"].FillWeight = 60;
                }
            }
            catch (Exception ex)
            {
                lblSQL.Text = $"Error al leer historial: {ex.Message}";
            }
        }

        private void EstilizarTablaOscura()
        {
            dgvHistorial.BackgroundColor = Color.FromArgb(30, 30, 35);
            dgvHistorial.BorderStyle = BorderStyle.None;
            dgvHistorial.EnableHeadersVisualStyles = false;
            dgvHistorial.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 25, 60);
            dgvHistorial.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHistorial.DefaultCellStyle.BackColor = Color.FromArgb(40, 40, 45);
            dgvHistorial.DefaultCellStyle.ForeColor = Color.White;
            dgvHistorial.DefaultCellStyle.SelectionBackColor = Color.FromArgb(65, 65, 110);
            dgvHistorial.GridColor = Color.FromArgb(65, 65, 75);
        }
        public Form1()
        {
            InitializeComponent();

            // 1. Cargar los puertos COM disponibles en cmbBoxConexion al abrir el programa
            cmbBoxConexion.Items.AddRange(esp32.ObtenerPuertosDisponibles());
            if (cmbBoxConexion.Items.Count > 0)
                cmbBoxConexion.SelectedIndex = 0;

            // 2. Configurar el Timer para el "Tiempo de conexión:" (se ejecuta cada 1 segundo)
            timerConexion.Interval = 1000;
            timerConexion.Tick += TimerConexion_Tick;

            // 3. Configurar el Timer para el Joystick
            timerJoystick.Interval = 15;
            timerJoystick.Tick += TimerJoystick_Tick;

            // 4. Mostrar los valores iniciales en los Labels de Estado
            ActualizarLabelsEstado();
            EstilizarTablaOscura();
            CargarHistorialSQL();
        }

        // Método auxiliar que actualiza los textos de los 4 Labels del grupo "Estado" y envía al ESP32
        private void ActualizarLabelsEstado()
        {
            lblBase.Text = $"Base: {anguloBase}°";
            lblHombro.Text = $"Hombro: {anguloHombro}°";
            lblCodo.Text = $"Codo: {anguloCodo}°";
            lblPinza.Text = $"Pinza: {estadoPinza}°";

            // Si el ESP32 está conectado, le manda la trama inmediatamente
            esp32.EnviarTrama(anguloBase, anguloHombro, anguloCodo, estadoPinza);
        }

        // Evento que actualiza el cronómetro de conexión cada segundo
        private void TimerConexion_Tick(object sender, EventArgs e)
        {
            TimeSpan transcurrido = DateTime.Now - inicioConexion;
            lblTiempoCon.Text = $"Tiempo de conexión: {transcurrido:hh\\:mm\\:ss}";
        }

        private bool trianguloAnterior = false;
        private void TimerJoystick_Tick(object sender, EventArgs e)
        {
            if (mandoPS4 == null) return;

            try
            {
                mandoPS4.Poll();
                var estado = mandoPS4.GetCurrentState();
                bool[] botones = estado.Buttons;

                // PROTECCIÓN CRÍTICA: Si Windows aún no leyó el reposo del mando (32767) 
                // y devuelve todo en 0, salimos sin mover nada.
                if (estado.X == 0 && estado.Y == 0 && estado.Z == 0)
                    return;

                bool huboCambio = false;

                // 0. VELOCIDAD: Triángulo (Botón 3)
                if (botones.Length > 3)
                {
                    bool trianguloActual = botones[3];
                    if (trianguloActual && !trianguloAnterior)
                    {
                        btnVelocidad.PerformClick();
                    }
                    trianguloAnterior = trianguloActual;
                }

                // 1. BASE: L1 (Botón 4) y R1 (Botón 5)
                if (botones.Length > 5)
                {
                    if (botones[4]) { anguloBase -= pasoGrados; huboCambio = true; }
                    if (botones[5]) { anguloBase += pasoGrados; huboCambio = true; }
                }

                // 2. HOMBRO: Stick Izquierdo adelante/atrás
                if (estado.Y < 18000) { anguloHombro += pasoGrados; huboCambio = true; }
                else if (estado.Y > 47000) { anguloHombro -= pasoGrados; huboCambio = true; }

                // 3. CODO: Stick Derecho izquierda/derecha
                if (estado.Z < 18000) { anguloCodo += pasoGrados; huboCambio = true; }
                else if (estado.Z > 47000) { anguloCodo -= pasoGrados; huboCambio = true; }

                // 4. PINZA: X (Botón 1) para Cerrar | Círculo (Botón 2) para Abrir
                if (botones.Length > 2)
                {
                    if (botones[1]) { estadoPinza += pasoGrados; huboCambio = true; }
                    if (botones[2]) { estadoPinza -= pasoGrados; huboCambio = true; }
                }

                if (huboCambio)
                {
                    // LÍMITES
                    anguloBase = Math.Max(0, Math.Min(180, anguloBase));   // Rango de 0° a 180°
                    anguloHombro = Math.Max(60, Math.Min(120, anguloHombro)); // Rango de 60° a 120°
                    anguloCodo = Math.Max(120, Math.Min(180, anguloCodo));   // Rango de 120° a 180° (Arranca en 180°)
                    estadoPinza = Math.Max(20, Math.Min(150, estadoPinza));

                    ActualizarLabelsEstado();

                    if (modoAprendizaje)
                    {
                        listPasos.Items.Add($"{anguloBase},{anguloHombro},{anguloCodo},{estadoPinza}");
                        listPasos.TopIndex = listPasos.Items.Count - 1;
                    }
                }
            }
            catch (Exception)
            {
                btnJoy.PerformClick();
                MessageBox.Show("Se perdió la conexión Bluetooth con el mando.", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task VolverAPosicionInicialLento()
        {
            int objBase = 90;
            int objHombro = 90;
            int objCodo = 180;
            int objPinza = 150;


            // Mientras algún motor no esté en su posición objetivo, se acercan de a 1 grado
            while (anguloBase != objBase || anguloHombro != objHombro || anguloCodo != objCodo || estadoPinza != objPinza)
            {
                if (anguloBase < objBase) anguloBase++;
                else if (anguloBase > objBase) anguloBase--;

                if (anguloHombro < objHombro) anguloHombro++;
                else if (anguloHombro > objHombro) anguloHombro--;

                if (anguloCodo < objCodo) anguloCodo++;
                else if (anguloCodo > objCodo) anguloCodo--;

                if (estadoPinza < objPinza) estadoPinza++;
                else if (estadoPinza > objPinza) estadoPinza--;

                ActualizarLabelsEstado();

                // Pausa de 15 milisegundos para que sea un movimiento suave y fluido
                await Task.Delay(15);
            }
        }
        private async void btnIniciar_Click(object sender, EventArgs e)
        {
            if (!esp32.EstaConectado)
            {
                if (cmbBoxConexion.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione un puerto COM primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string puertoElegido = cmbBoxConexion.SelectedItem.ToString();


                if (esp32.Conectar(puertoElegido))
                {
                    btnIniciar.Text = "Desconectar";
                    btnIniciar.BackColor = Color.LightCoral;
                    lblBaud.Text = $"Baudrate: {esp32.BaudRate}";

                    inicioConexion = DateTime.Now;
                    timerConexion.Start();
                    RegistrarOperacion("CONEXION", $"Conectado a {puertoElegido}");

                    await VolverAPosicionInicialLento();
                }
                else
                {
                    MessageBox.Show("No se pudo abrir el puerto COM.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                if (joystickActivo) btnJoy.PerformClick();

                await VolverAPosicionInicialLento();

                // Recién cuando llegó a la posición inicial y se detuvo, cerramos el puerto COM
                esp32.Desconectar();
                timerConexion.Stop();

                btnIniciar.Text = "Conectar";
                btnIniciar.BackColor = SystemColors.Control;
                btnIniciar.Enabled = true;
                lblBaud.Text = "Baudrate: 0";
                lblTiempoCon.Text = "Tiempo de conexión: 00:00:00";
                RegistrarOperacion("CONEXION", "Desconectado");
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (cmbSecuencias.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una secuencia del desplegable para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string nombreSecuencia = cmbSecuencias.SelectedItem.ToString();

            SaveFileDialog guardarArchivo = new SaveFileDialog();
            guardarArchivo.Filter = "Archivo de texto (*.txt)|*.txt";
            guardarArchivo.FileName = $"{nombreSecuencia}.txt";
            guardarArchivo.Title = "Exportar secuencia de movimientos";

            if (guardarArchivo.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllLines(guardarArchivo.FileName, dicSecuencias[nombreSecuencia]);
                RegistrarOperacion("ARCHIVO", $"Secuencia '{nombreSecuencia}' exportada a TXT");
                MessageBox.Show("Archivo exportado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnJoy_Click(object sender, EventArgs e)
        {
            if (!joystickActivo)
            {
                // Buscamos entre los dispositivos conectados a Windows
                Guid guidMando = Guid.Empty;

                foreach (var device in directInput.GetDevices(DeviceClass.GameControl, DeviceEnumerationFlags.AttachedOnly))
                {
                    guidMando = device.InstanceGuid;
                    break; // Toma el primer mando conectado (Wireless Controller)
                }

                if (guidMando == Guid.Empty)
                {
                    MessageBox.Show("No se detecta el Wireless Controller. Verifica que esté conectado en el Bluetooth de Windows.", "Mando no detectado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Inicializamos la conexión directa con el mando PS4
                mandoPS4 = new Joystick(directInput, guidMando);
                mandoPS4.Acquire();

                joystickActivo = true;
                btnJoy.Text = "Desactivar joystick";
                lblEstadoJoy.Text = "Estado: Conectado";
                lblEstadoJoy.ForeColor = Color.Green;
                timerJoystick.Start();
                RegistrarOperacion("CONTROL_MANUAL", "Control por mando PS4 activado");
            }
            else
            {
                joystickActivo = false;
                timerJoystick.Stop();
                if (mandoPS4 != null)
                {
                    mandoPS4.Unacquire();
                    mandoPS4.Dispose();
                    mandoPS4 = null;
                }
                btnJoy.Text = "Activar joystick";
                lblEstadoJoy.Text = "Estado: esperando joystick...";
                lblEstadoJoy.ForeColor = Color.White;
                RegistrarOperacion("CONTROL_MANUAL", "Control por mando desactivado");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Guardamos con el formato limpio separado por comas: Base,Hombro,Codo,Pinza
            string nuevoPaso = $"{anguloBase},{anguloHombro},{anguloCodo},{estadoPinza}";
            listPasos.Items.Add(nuevoPaso);
            RegistrarOperacion("TRAYECTORIA", $"Posición guardada <{nuevoPaso}>");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (listPasos.SelectedIndex != -1)
            {
                listPasos.Items.RemoveAt(listPasos.SelectedIndex);
                RegistrarOperacion("TRAYECTORIA", "Paso eliminado de la lista");
            }
            else
            {
                MessageBox.Show("Selecciona un paso de la lista para eliminarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnReemplazar_Click(object sender, EventArgs e)
        {
            int indice = listPasos.SelectedIndex;
            if (indice != -1)
            {
                string pasoModificado = $"{anguloBase},{anguloHombro},{anguloCodo},{estadoPinza}";
                listPasos.Items[indice] = pasoModificado;
                RegistrarOperacion("TRAYECTORIA", $"Paso #{indice + 1} reemplazado por <{pasoModificado}>");
            }
            else
            {
                MessageBox.Show("Selecciona el paso de la lista que deseas reemplazar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnGuardarSec_Click(object sender, EventArgs e)
        {
            if (listPasos.Items.Count == 0)
            {
                MessageBox.Show("Primero debes guardar al menos una posición en la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Si escribiste algo en el desplegable lo usa; si no, abre una ventanita para pedirte el nombre
            string nombre = cmbSecuencias.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                nombre = Interaction.InputBox("Ingresa un nombre para la secuencia:", "Guardar secuencia", "Secuencia1").Trim();
            }

            if (string.IsNullOrEmpty(nombre)) return;

            // Copiamos todos los pasos de listPasos al diccionario en RAM
            List<string> pasos = new List<string>();
            foreach (var item in listPasos.Items)
            {
                pasos.Add(item.ToString());
            }

            dicSecuencias[nombre] = pasos;

            // Lo agregamos al casillero desplegable y lo dejamos seleccionado
            if (!cmbSecuencias.Items.Contains(nombre))
            {
                cmbSecuencias.Items.Add(nombre);
            }
            cmbSecuencias.SelectedItem = nombre;

            RegistrarOperacion("TRAYECTORIA", $"Secuencia '{nombre}' guardada ({pasos.Count} pasos)");
            MessageBox.Show($"Secuencia '{nombre}' guardada en el listado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private async void btnReproducir_Click(object sender, EventArgs e)
        {
            // 1. Si ya está reproduciendo, este mismo botón frena todo en el acto
            if (reproduciendo)
            {
                reproduciendo = false;
                checkBucle.Checked = false;
                btnReproducir.Text = "Deteniendo...";
                btnReproducir.Enabled = false;
                return;
            }

            if (cmbSecuencias.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una secuencia del listado primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string nombre = cmbSecuencias.SelectedItem.ToString();
            if (!dicSecuencias.ContainsKey(nombre)) return;

            // 2. Por seguridad: si el joystick o el modo aprendizaje estaban activos, los apagamos
            if (modoAprendizaje) btnAprendizaje.PerformClick();
            if (joystickActivo) btnJoy.PerformClick();

            List<string> pasos = dicSecuencias[nombre];

            // Sincronizamos el ListBox con la secuencia elegida para que el resaltado coincida siempre
            listPasos.Items.Clear();
            listPasos.Items.AddRange(pasos.ToArray());

            reproduciendo = true;
            btnReproducir.Text = "Detener reproducción";
            btnReproducir.BackColor = Color.LightCoral;
            RegistrarOperacion("EJECUCION", $"Iniciando secuencia '{nombre}'");

            do
            {
                for (int i = 0; i < pasos.Count; i++)
                {
                    if (!reproduciendo) break;

                    listPasos.SelectedIndex = i;

                    string[] valores = pasos[i].Split(',');
                    if (valores.Length == 4)
                    {
                        int destBase = int.Parse(valores[0]);
                        int destHombro = int.Parse(valores[1]);
                        int destCodo = int.Parse(valores[2]);
                        int destPinza = int.Parse(valores[3]);

                        while (anguloBase != destBase || anguloHombro != destHombro || anguloCodo != destCodo || estadoPinza != destPinza)
                        {
                            if (!reproduciendo) break;

                            if (anguloBase < destBase) anguloBase = Math.Min(destBase, anguloBase + pasoGrados);
                            else if (anguloBase > destBase) anguloBase = Math.Max(destBase, anguloBase - pasoGrados);

                            if (anguloHombro < destHombro) anguloHombro = Math.Min(destHombro, anguloHombro + pasoGrados);
                            else if (anguloHombro > destHombro) anguloHombro = Math.Max(destHombro, anguloHombro - pasoGrados);

                            if (anguloCodo < destCodo) anguloCodo = Math.Min(destCodo, anguloCodo + pasoGrados);
                            else if (anguloCodo > destCodo) anguloCodo = Math.Max(destCodo, anguloCodo - pasoGrados);

                            if (estadoPinza < destPinza) estadoPinza = Math.Min(destPinza, estadoPinza + pasoGrados);
                            else if (estadoPinza > destPinza) estadoPinza = Math.Max(destPinza, estadoPinza - pasoGrados);

                            ActualizarLabelsEstado();
                            await Task.Delay(15);
                        }
                    }

                    // En secuencias manuales por puntos hace pausa; en modo aprendizaje va continuo
                    if (pasos.Count < 25 && reproduciendo)
                        await Task.Delay(300);
                }

                // Pausa antes de volver a empezar el bucle
                if (checkBucle.Checked && reproduciendo)
                {
                    await Task.Delay(500);
                }

            } while (checkBucle.Checked && reproduciendo);

            reproduciendo = false;
            btnReproducir.Text = "Reproducir secuencia";
            btnReproducir.BackColor = Color.FromArgb(25, 25, 60);
            btnReproducir.Enabled = true;
            RegistrarOperacion("EJECUCION", $"Reproducción de '{nombre}' finalizada");
        }


        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrirArchivo = new OpenFileDialog();
            abrirArchivo.Filter = "Archivo de texto (*.txt)|*.txt";
            abrirArchivo.Title = "Cargar secuencia desde archivo";

            if (abrirArchivo.ShowDialog() == DialogResult.OK)
            {
                string[] lineas = File.ReadAllLines(abrirArchivo.FileName);
                List<string> pasosCargados = new List<string>(lineas);

                // Toma el nombre del archivo sin el ".txt" para identificar la secuencia
                string nombreSecuencia = Path.GetFileNameWithoutExtension(abrirArchivo.FileName);

                dicSecuencias[nombreSecuencia] = pasosCargados;

                if (!cmbSecuencias.Items.Contains(nombreSecuencia))
                {
                    cmbSecuencias.Items.Add(nombreSecuencia);
                }

                // Al seleccionarlo, carga los pasos en listPasos
                cmbSecuencias.SelectedItem = nombreSecuencia;
                listPasos.Items.Clear();
                listPasos.Items.AddRange(lineas);

                RegistrarOperacion("ARCHIVO", $"Secuencia '{nombreSecuencia}' importada desde archivo");
            }
        }

        private void btnAprendizaje_Click(object sender, EventArgs e)
        {
            if (!modoAprendizaje)
            {
                // Si el joystick está apagado, lo activamos automáticamente para poder mover y grabar
                if (!joystickActivo)
                {
                    btnJoy.PerformClick();
                    if (!joystickActivo) return; // Si no detectó el mando, cancela
                }

                // Limpiamos la lista y grabamos el punto exacto desde donde arranca el brazo
                listPasos.Items.Clear();
                listPasos.Items.Add($"{anguloBase},{anguloHombro},{anguloCodo},{estadoPinza}");

                modoAprendizaje = true;
                btnAprendizaje.Text = "Detener aprendizaje";
                btnAprendizaje.BackColor = Color.LightCoral;
                RegistrarOperacion("TRAYECTORIA", "Modo aprendizaje ACTIVO");
            }
            else
            {
                modoAprendizaje = false;
                btnAprendizaje.Text = "Modo de aprendizaje";
                btnAprendizaje.BackColor = SystemColors.Control;

                if (listPasos.Items.Count <= 1)
                {
                    RegistrarOperacion("TRAYECTORIA", "Modo aprendizaje cancelado (sin movimientos)");
                    return;
                }

                // Pedimos el nombre igual que al guardar secuencia
                string nombre = Interaction.InputBox("Ingresa un nombre para el recorrido grabado:", "Guardar Aprendizaje", "Recorrido1").Trim();
                if (string.IsNullOrEmpty(nombre))
                {
                    nombre = Interaction.InputBox("Ingresa un nombre para el recorrido grabado:", "Guardar Aprendizaje", "Recorrido1").Trim();
                }

                if (string.IsNullOrEmpty(nombre))
                {
                    RegistrarOperacion("TRAYECTORIA", "Grabación finalizada (quedó en la lista sin nombre)");
                    return;
                }

                // Guardamos todos los pasos capturados en el diccionario y en el desplegable
                List<string> pasos = new List<string>();
                foreach (var item in listPasos.Items)
                {
                    pasos.Add(item.ToString());
                }

                dicSecuencias[nombre] = pasos;

                if (!cmbSecuencias.Items.Contains(nombre))
                {
                    cmbSecuencias.Items.Add(nombre);
                }
                cmbSecuencias.SelectedItem = nombre;

                RegistrarOperacion("TRAYECTORIA", $"Recorrido '{nombre}' guardado ({pasos.Count} pasos)");
                MessageBox.Show($"Recorrido '{nombre}' guardado correctamente con {pasos.Count} movimientos.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnVelocidad_Click(object sender, EventArgs e)
        {
            {
                if (pasoGrados == 1)
                {
                    pasoGrados = 2;
                    btnVelocidad.Text = "Medio";
                }
                else if (pasoGrados == 2)
                {
                    pasoGrados = 4;
                    btnVelocidad.Text = "Rápido";
                }
                else
                {
                    pasoGrados = 1;
                    btnVelocidad.Text = "Lento";
                }

                RegistrarOperacion("SISTEMA", $"Velocidad cambiada a {btnVelocidad.Text} (Paso: {pasoGrados}°)");
            }
        }

    }
}
