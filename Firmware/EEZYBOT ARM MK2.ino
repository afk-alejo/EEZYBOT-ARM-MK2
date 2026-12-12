#include <Wire.h>
#include <Adafruit_PWMServoDriver.h>

Adafruit_PWMServoDriver pca = Adafruit_PWMServoDriver(0x40);

#define CH_BASE   0
#define CH_HOMBRO 1
#define CH_CODO   2
#define CH_PINZA  3

// Valores seguros para 50Hz
#define SERVOMIN 205 
#define SERVOMAX 512

// Grados de la pinza
#define PINZA_ABIERTA 150
#define PINZA_CERRADA 0

String trama = "";
bool leyendo = false;

// Tu función dedicada original
int moverA(int grados) {
  int gradosSeguros = constrain(grados, 0, 180);
  return map(gradosSeguros, 0, 180, SERVOMIN, SERVOMAX);
}

void setup() {
  Serial.begin(115200);
  Wire.begin(21, 22);
  pca.begin();
  pca.setPWMFreq(50); 
  
  // Posición inicial (Home): Base 90°, Hombro 90°, Codo 180°, Pinza Abierta
  pca.setPWM(CH_BASE,   0, moverA(90));
  pca.setPWM(CH_HOMBRO, 0, moverA(90));
  pca.setPWM(CH_CODO,   0, moverA(180));
  pca.setPWM(CH_PINZA,  0, moverA(PINZA_ABIERTA));
  
  delay(1000); 
}

void loop() {
  while (Serial.available() > 0) {
    char c = Serial.read();
    
    if (c == '<') {
      trama = "";
      leyendo = true;
    } 
    else if (c == '>') {
      if (leyendo) {
        leyendo = false;
        procesarTrama(trama);
      }
    } 
    else if (leyendo) {
      trama += c;
    }
  }
}

void procesarTrama(String datos) {
  int c1 = datos.indexOf(',');
  int c2 = datos.indexOf(',', c1 + 1);
  int c3 = datos.indexOf(',', c2 + 1);

  if (c1 != -1 && c2 != -1 && c3 != -1) {
    int angBase   = datos.substring(0, c1).toInt();
    int angHombro = datos.substring(c1 + 1, c2).toInt();
    int angCodo   = datos.substring(c2 + 1, c3).toInt();
    int angPinza  = datos.substring(c3 + 1).toInt();

    // Límites independientes de seguridad
    angBase   = constrain(angBase,   0,   180);
    angHombro = constrain(angHombro, 60,  120);
    angCodo   = constrain(angCodo,   120, 180);
    angPinza  = constrain(angPinza,  0,  150);

    pca.setPWM(CH_BASE,   0, moverA(angBase));
    pca.setPWM(CH_HOMBRO, 0, moverA(angHombro));
    pca.setPWM(CH_CODO,   0, moverA(angCodo));
    pca.setPWM(CH_PINZA,  0, moverA(angPinza));
  }
}