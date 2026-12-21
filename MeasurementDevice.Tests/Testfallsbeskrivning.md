Testfallsbeskrivningar – Inomhustemperatur

Testfall 1 – En giltig temperatur

Syftet är att Kontrollera att en giltig temperaturmätning accepteras, sparas och kan hämtas.

Förutsättningar och testdata:
- Testprojektet använder xUnit.
- DeviceId: sensor01
- Type: temperature
- Location: inside
- Value: 22.5
- Unit: °C
- Timestamp: DateTimeOffset.UtcNow

Genomförandesteg:
1. Skapa ett repository och en service.
2. Skapa en giltig temperaturmätning på 22,5 °C.
3. Registrera mätningen med service.Register() 
4. Hämta senaste mätningen med service.GetLatest()
5. Kontrollera resultatet med Assert.

Förväntat resultat:

Mätningen accepteras utan felmeddelande. Den sparade mätningen kan hämtas med korrekt temperatur, enhet och tidpunkt.

Faktiskt resultat:

Testet genomfördes automatiskt med xUnit och blev godkänt.

Status:Godkänt.

Testfall 2 – Ogiltig temperatur

Syftet är att Kontrollera att en ogiltig temperatur avvisas och inte ändrar den senaste giltiga mätningen.

Förutsättningar och testdata:
- Testprojektet använder xUnit.
- Giltig temperatur: 22,5 °C
- Ogiltig temperatur: −10 °C
- DeviceId: sensor01
- Type: temperature
- Location: inside
- Unit: °C
- Timestamp: DateTimeOffset.UtcNow

Genomförandesteg:
1. Skapa ett repository och en service.
2. Registrera en giltig mätning på 22,5 °C.
3. Försök registrera en ogiltig mätning på −10 °C.
4. Hämta senaste lagrade mätningen.
5. Kontrollera att ett fel returneras och att den tidigare giltiga mätningen finns kvar.

Förväntat resultat:

Den ogiltiga mätningen avvisas och den tidigare giltiga temperaturen på 22,5 °C finns kvar med oförändrad tidpunkt.

Faktiskt resultat:

Testet genomfördes automatiskt med xUnit och blev godkänt.

Status: Godkänt.


