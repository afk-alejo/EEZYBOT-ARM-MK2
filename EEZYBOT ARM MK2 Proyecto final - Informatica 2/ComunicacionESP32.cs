using System;
using System.IO.Ports;
using System.Collections.Generic;
using System.Text;

namespace EEZYBOT_ARM_MK2_Proyecto_final___Informatica_2
{
    public class ComunicacionESP32
    {
        private SerialPort puertoSerie;

        // Propiedades públicas para que el Form1 pueda consultar el estado
        public bool EstaConectado => puertoSerie != null && puertoSerie.IsOpen;
        public int BaudRate => puertoSerie != null ? puertoSerie.BaudRate : 0;

        public ComunicacionESP32()
        {
            puertoSerie = new SerialPort();
            puertoSerie.BaudRate = 115200; // Mismo BaudRate configurado en el ESP32
            puertoSerie.ReadTimeout = 500;
            puertoSerie.WriteTimeout = 500;
        }

        // Devuelve la lista de puertos COM disponibles en la PC (COM3, COM4, etc.)
        public string[] ObtenerPuertosDisponibles()
        {
            return SerialPort.GetPortNames();
        }

        public bool Conectar(string nombrePuerto)
        {
            try
            {
                if (!puertoSerie.IsOpen)
                {
                    puertoSerie.PortName = nombrePuerto;
                    puertoSerie.Open();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void Desconectar()
        {
            if (puertoSerie != null && puertoSerie.IsOpen)
            {
                puertoSerie.Close();
            }
        }

        // Arma y envía la trama con el formato exacto: <base,hombro,codo,pinza>
        public void EnviarTrama(int angBase, int angHombro, int angCodo, int estadoPinza)
        {
            if (EstaConectado)
            {
                try
                {
                    string trama = $"<{angBase},{angHombro},{angCodo},{estadoPinza}>";
                    puertoSerie.WriteLine(trama);
                }
                catch (Exception)
                {
                    // Evita que el programa colapse si se desconecta el cable USB de golpe
                }
            }
        }
    }
}
