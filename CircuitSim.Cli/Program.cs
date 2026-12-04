using CircuitSim.Core;

// 1. Creiamo il circuito vuoto
var circuit = new Circuit();

// 2. Aggiungiamo i componenti (ricorda: 0 = GND, 1 = N1, 2 = N2)
circuit.AddVoltageSource("V1", nodeA: 1, nodeB: 0, voltage: 10.0);
circuit.AddResistor("R1", nodeA: 1, nodeB: 2, resistance: 10.0);
circuit.AddResistor("R2", nodeA: 2, nodeB: 0, resistance: 10.0);

// 3. Risolviamo il sistema MNA in corrente continua (DC)
double[] results = circuit.SolveDC();

// 4. Stampiamo i risultati (i primi due sono le tensioni ai nodi, il terzo è la corrente di V1)
Console.WriteLine($"Tensione Nodo 1 (v1): {results[0]:F2} V");
Console.WriteLine($"Tensione Nodo 2 (v2): {results[1]:F2} V");
Console.WriteLine($"Corrente Gen. V1:     {results[2]:F3} A");