using CircuitSim.Core;
using CircuitSim.Core.Exceptions;
using CircuitSim.Tests;

// ============================================================================
// 1. TEST MATEMATICI DC (Verifica correttezza fisica del motore MNA)
// ============================================================================

Test.Run("DC: Voltage divider returns expected voltages and current", () =>
{
    var circuit = new Circuit();
    circuit.AddVoltageSource("V1", nodeA: 1, nodeB: 0, voltage: 10.0);
    circuit.AddResistor("R1", nodeA: 1, nodeB: 2, resistance: 10.0);
    circuit.AddResistor("R2", nodeA: 2, nodeB: 0, resistance: 10.0);

    double[] results = circuit.SolveDC();

    Test.AssertEqual(10.0, results[0]); // v1 = 10 V
    Test.AssertEqual(5.0, results[1]);  // v2 = 5 V
    Test.AssertEqual(-0.5, results[2]); // i(V1) = -0.5 A (erogata)
});

Test.Run("DC: Zero-volt source acts as ideal ammeter", () =>
{
    // Circuito: V1 (12V) alimenta due rami in parallelo da 6 Ohm ciascuno.
    // Sul primo ramo mettiamo un generatore da 0V tra nodo 2 e GND per misurare la corrente.
    var circuit = new Circuit();
    circuit.AddVoltageSource("V1", nodeA: 1, nodeB: 0, voltage: 12.0);
    circuit.AddResistor("R1", nodeA: 1, nodeB: 2, resistance: 6.0);
    circuit.AddVoltageSource("V_amp", nodeA: 2, nodeB: 0, voltage: 0.0);
    circuit.AddResistor("R2", nodeA: 1, nodeB: 0, resistance: 6.0);

    double[] results = circuit.SolveDC();

    Test.AssertEqual(12.0, results[0]); // v1 = 12 V
    Test.AssertEqual(0.0, results[1]);  // v2 = 0 V (cortocircuito virtuale verso GND)
    Test.AssertEqual(-4.0, results[2]); // i(V1) = -4 A totali erogati
    Test.AssertEqual(2.0, results[3]);  // i(V_amp) = +2 A entranti nel terminale positivo
});

// ============================================================================
// 2. LIVELLO 1: Validazione nei costruttori dei singoli componenti
// ============================================================================

Test.Run("Level 1: Empty or whitespace component name throws ArgumentNullException", () =>
{
    Test.AssertThrows<ArgumentNullException>(() => new Resistor("", 1, 0, 10.0));
    Test.AssertThrows<ArgumentNullException>(() => new Resistor("   ", 1, 0, 10.0));
});

Test.Run("Level 1: Negative node index throws ArgumentOutOfRangeException", () =>
{
    Test.AssertThrows<ArgumentOutOfRangeException>(() => new Resistor("R1", -1, 0, 10.0));
    Test.AssertThrows<ArgumentOutOfRangeException>(() => new VoltageSource("V1", 1, -2, 5.0, 0));
});

Test.Run("Level 1: Component connected to same node throws ArgumentException", () =>
{
    Test.AssertThrows<ArgumentException>(() => new Resistor("R1", 2, 2, 10.0));
    Test.AssertThrows<ArgumentException>(() => new VoltageSource("V1", 1, 1, 5.0, 0));
});

Test.Run("Level 1: Zero or negative resistance throws ArgumentOutOfRangeException", () =>
{
    Test.AssertThrows<ArgumentOutOfRangeException>(() => new Resistor("R1", 1, 0, 0.0));
    Test.AssertThrows<ArgumentOutOfRangeException>(() => new Resistor("R1", 1, 0, -100.0));
});

Test.Run("Level 1: Non-finite component values throw ArgumentException", () =>
{
    Test.AssertThrows<ArgumentException>(() => new Resistor("R1", 1, 0, double.NaN));
    Test.AssertThrows<ArgumentException>(() => new Resistor("R1", 1, 0, double.PositiveInfinity));
    Test.AssertThrows<ArgumentException>(() => new VoltageSource("V1", 1, 0, double.NaN, 0));
});

// ============================================================================
// 3. LIVELLO 2: Validazione topologica in Circuit
// ============================================================================

Test.Run("Level 2: Empty circuit throws InvalidOperationException", () =>
{
    var circuit = new Circuit();

    Test.AssertThrows<InvalidOperationException>(() => circuit.SolveDC());
});

Test.Run("Level 2: Duplicate component name throws ArgumentException", () =>
{
    var circuit = new Circuit();
    circuit.AddResistor("R1", 1, 0, 10.0);

    // Verifica anche il controllo case-insensitive ("r1" == "R1")
    Test.AssertThrows<ArgumentException>(() => circuit.AddResistor("r1", 1, 0, 20.0));
});

Test.Run("Level 2: Circuit without GND reference throws InvalidOperationException", () =>
{
    var circuit = new Circuit();
    circuit.AddVoltageSource("V1", 1, 2, 10.0);
    circuit.AddResistor("R1", 1, 2, 10.0);

    Test.AssertThrows<InvalidOperationException>(() => circuit.SolveDC());
});

Test.Run("Level 2: Non-contiguous node numbering throws InvalidOperationException", () =>
{
    var circuit = new Circuit();
    // Usiamo i nodi 0, 1 e 3 saltando il nodo 2
    circuit.AddVoltageSource("V1", 1, 0, 10.0);
    circuit.AddResistor("R1", 1, 3, 10.0);

    Test.AssertThrows<InvalidOperationException>(() => circuit.SolveDC());
});

// ============================================================================
// 4. LIVELLO 3: Errori matematici e di sistema in LinearSolver
// ============================================================================

Test.Run("Level 3: Parallel ideal voltage sources throw CircuitSimulationException", () =>
{
    var circuit = new Circuit();
    circuit.AddVoltageSource("V1", 1, 0, 10.0);
    circuit.AddVoltageSource("V2", 1, 0, 5.0);

    Test.AssertThrows<CircuitSimulationException>(() => circuit.SolveDC());
});

Test.Run("Level 3: Subcircuit isolated from GND throws CircuitSimulationException", () =>
{
    var circuit = new Circuit();
    // Primo blocco collegato regolarmente a GND
    circuit.AddVoltageSource("V1", 1, 0, 10.0);
    circuit.AddResistor("R1", 1, 0, 10.0);

    // Secondo blocco valido come numerazione (nodi 2 e 3) ma completamente isolato da massa
    circuit.AddResistor("R2", 2, 3, 10.0);
    circuit.AddResistor("R3", 2, 3, 20.0);

    Test.AssertThrows<CircuitSimulationException>(() => circuit.SolveDC());
});

Test.Run("Level 3: Non-square matrix passed to LinearSolver throws ArgumentException", () =>
{
    double[,] invalidMatrix = new double[2, 3];
    double[] vector = new double[2];

    Test.AssertThrows<ArgumentException>(() => LinearSolver.Solve(invalidMatrix, vector));
});

// Stampa il riepilogo finale
Test.PrintSummary();