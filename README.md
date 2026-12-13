# EEZYBOT-ARM-MK2 — Sistema de Control Articulado 3-DOF

Aplicación de escritorio desarrollada en **C# (.NET Windows Forms)** para el control manual y automático de un brazo robótico articulado de 3 grados de libertad más pinza (**EEZYbotARM MK2**). El sistema integra comunicación serie en tiempo real con un microcontrolador **ESP32**, lectura de periféricos mediante un mando de **PlayStation 4**, programación de trayectorias con modo aprendizaje y registro histórico de operaciones en **SQL Server**.

> *Proyecto desarrollado originalmente para la cátedra de Informática II (UTN FRVM) y ampliado con arquitectura cliente-servidor sobre SQL Server para trazabilidad en tiempo real.*

---

## Demostración

### Funcionamiento General
![Demostración del brazo robótico EEZYbotARM MK2 en funcionamiento](Media/demostracion.gif)

### Interfaz de Control y Monitoreo SQL en Tiempo Real
![Interfaz gráfica de control en C# con registro SQL en tiempo real](Media/interfaz-grafica.png)

### Montaje Físico y Periféricos
![Brazo robótico EEZYbotARM MK2 y mando DualShock 4](Media/brazo-mando-ps4.jpeg)

![Vista lateral del mecanismo articulado de 3 grados de libertad](Media/brazo-perfil-lateral.jpeg)

---

### Modo Aprendizaje y Reproducción Continua (*Teach & Playback*)
El núcleo operativo del sistema permite programar rutinas de movimiento sin necesidad de calcular ni escribir coordenadas manualmente:
* **Grabación en tiempo real (*Modo Aprendizaje*):** Al activarlo, el software registra automáticamente cada cambio de posición ejecutado con el joystick de PS4 mientras se guía el brazo hacia los puntos de trabajo.
* **Edición paso a paso:** Permite refinar la trayectoria grabada agregando, reemplazando o eliminando posiciones puntuales desde la lista de pasos.
* **Ejecución cíclica indefinida (`Bucle`):** Reproduce toda la secuencia almacenada con tiempos de espera controlados entre movimientos y repetición continua hasta detener la rutina.
* **Exportación e importación:** Guarda y recupera trayectorias completas en archivos `.txt` (`StreamWriter` / `StreamReader`) para reutilizar secuencias sin volver a programarlas.

---

## Arquitectura y Hardware

El sistema físico está compuesto por los siguientes módulos:

* **Estructura y actuadores:** Brazo robótico **EEZYbotARM MK2** impreso en 3D y fijado sobre una base rígida de madera para evitar vibraciones o vuelcos durante desplazamientos rápidos. Cuenta con **3 servomotores MG996R** (base, hombro y codo) y **1 servomotor SG90** (pinza).
* **Microcontrolador y driver PWM:** Un **ESP32** recibe las tramas de ángulos desde la PC por puerto serie (**UART a 115200 baudios**) y comanda los servomotores a través de un módulo **PCA9685** conectado mediante **bus I2C**.
* **Alimentación dedicada:** Los servomotores se alimentan de forma independiente mediante la línea de **5 V de una fuente ATX de PC**, evitando caídas de tensión o reinicios del ESP32 al mover múltiples ejes en simultáneo.
* **Control manual:** Joystick **DualShock 4 (PS4)** vinculado por Bluetooth a la computadora.

![Etapa de control: ESP32 conectado por I2C al driver PWM PCA9685](Media/circuito-esp32-pca9685.jpeg)

![Detalle del efector final (pinza) accionado por servomotor SG90](Media/detalle-pinza-sg90.jpeg)

---

## Software y Funcionalidades Principales

La aplicación de escritorio opera bajo una arquitectura orientada a eventos y temporizadores (`Timers`):

### 1. Comunicación Serie (`System.IO.Ports`)
* Escaneo automático de puertos `COM` disponibles y temporizador de sesión activa (`HH:MM:SS`).
* Envío de trama inicial de reposo al conectar (`Base: 90°`, `Hombro: 90°`, `Codo: 180°`, `Pinza: 150°`) para sincronizar la posición física con el software.
* Protocolo de tramas ASCII delimitadas por comas y salto de línea (`"base,hombro,codo,pinza\n"`).

### 2. Lectura de Joystick en Tiempo Real (`SharpDX.DirectInput`)
* **Calibración y zona muerta:** Descarta lecturas nulas de arranque (`X=0, Y=0, Z=0`) y aplica umbrales de zona muerta (`< 18000` y `> 47000` respecto al centro analógico `32767`) para filtrar vibraciones mecánicas de los sticks.
* **Selector de velocidad por flanco:** Detección por flanco ascendente en el botón **Triángulo** para alternar entre tres resoluciones de paso (**Lento: 1°**, **Medio: 2°**, **Rápido: 4°**) sin disparos múltiples.
* **Límites de seguridad por software:** Restricción angular (`Math.Max` / `Math.Min`) calibrada a la mecánica del brazo para evitar colisiones o sobreesfuerzo en los servos:
  * **Base:** `0° – 180°`
  * **Hombro:** `60° – 120°`
  * **Codo:** `120° – 180°`
  * **Pinza:** `20° – 150°`

   ### Mapeo de Controles (DualShock 4)

| Acción / Articulación | Control en Mando PS4 | Comportamiento / Rango |
| :--- | :--- | :--- |
| **Base** | **L1 (Izquierda) - R1 (Derecha)** | Giro horizontal (`0°` a `180°`) |
| **Hombro** | **Stick Izquierdo (Eje Y)** | Elevación con zona muerta filtrada (`60°` a `120°`) |
| **Codo** | **Stick Derecho (Eje Y)** | Extensión con zona muerta filtrada (`120°` a `180°`) |
| **Pinza** | **X (Izquierda) - Círculo (Cerrar)** | Apertura y cierre (`20°` a `150°`) |
| **Velocidad de paso** | **Botón Triángulo** | Alterna por flanco entre **Lento (1°)**, **Medio (2°)** y **Rápido (4°)** |

### 3. Automatización y Programación de Trayectorias
* **Edición paso a paso y Modo Aprendizaje:** Permite capturar, reemplazar o eliminar coordenadas manualmente, o activar el *Modo Aprendizaje* para grabar de forma continua cada cambio de posición realizado con el joystick.
* **Reproducción en bucle:** Ejecución secuencial con retardo controlado entre pasos y opción de repetición cíclica (`Bucle`).
* **Portabilidad:** Exportación e importación de rutinas en archivos `.txt` mediante `StreamWriter` y `StreamReader`.

### 4. Persistencia y Trazabilidad en SQL Server
* Migrado desde SQLite a **SQL Server** utilizando `Microsoft.Data.SqlClient`.
* Cada evento relevante (conexión `COM`, activación del mando, cambio de velocidad, ejecución de rutinas y exportación de archivos) se registra mediante consultas parametrizadas en la base de datos **`BrazoRobotDB`** (tabla **`controlOperaciones`**) y se visualiza en tiempo real dentro de la interfaz mediante un `DataGridView`.

---

## Estructura del Repositorio

```text
EEZYBOT-ARM-MK2/
├── EEZYBOT ARM MK2 Proyecto final - Informatica 2/   # Código fuente de la aplicación C# Windows Forms
├── Firmware/
│   └── EEZYBOT_ARM_MK2/
│       └── EEZYBOT_ARM_MK2.ino                       # Firmware para ESP32 (UART + PCA9685 I2C)
├── SQL/
│   └── CrearBaseDatos.sql                            # Script de creación de BrazoRobotDB y controlOperaciones
├── Media/                                            # Capturas de pantalla, fotos del armado y GIF de demostración
└── README.md
