const int potPin = A0;
const int piezoPin = A1;
const int buttonPin = 7;
const int ledPin = 4;

int potData = -1;
int piezoData = -1;
int buttonState = -1;

void setup() {
  // initialize serial communication
  Serial.begin(9600);
  pinMode(buttonPin, INPUT);
  pinMode(ledPin, OUTPUT);
}

// data processing wll be done by Unity
// just bus raw values to serial port as soon as possible
void loop() {
  // read data
  potData = analogRead(potPin);
  piezoData = analogRead(piezoPin);
  buttonState = digitalRead(buttonPin);

  Serial.print(potData);
  Serial.print(",");
  Serial.print(piezoData);
  Serial.print(",");
  Serial.print(buttonState);
  Serial.println();

  if(Serial.available()){
    int data = Serial.read();

    // turn on/off LED depending on what Unity says
    if(data == '1') digitalWrite(ledPin, HIGH);
    else digitalWrite(ledPin, LOW);
  }
}
