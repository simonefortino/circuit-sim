namespace CircuitSim.Core;

public class Circuit
{
    private readonly List<Component> _components = new();
    
    // Tiene il conto dei generatori di tensione aggiunti finora,
    // così possiamo assegnare a ciascuno il suo SourceIndex (0, 1, 2...) in automatico.
    private int _voltageSourceCount = 0;

    public void AddResistor(string name, int nodeA, int nodeB, double resistance)
    {
        _components.Add(new Resistor(name, nodeA, nodeB, resistance));
    }

    public void AddVoltageSource(string name, int nodeA, int nodeB, double voltage)
    {
        _components.Add(new VoltageSource(name, nodeA, nodeB, voltage, _voltageSourceCount));
        _voltageSourceCount++;
    }
    
    // Assembla la matrice A e il vettore z pronti per essere risolti
    public (double[,] MatrixA, double[] VectorZ) BuildSystem()
    {
        // 1. Troviamo il numero di nodi attivi cercando l'indice più alto usato
        int nodeCount = 0;
        foreach (var component in _components)
        {
            nodeCount = Math.Max(nodeCount, Math.Max(component.NodeA, component.NodeB));
        }

        // 2. La dimensione totale della matrice quadrata è: nodi attivi + generatori di tensione
        int size = nodeCount + _voltageSourceCount;
        double[,] matrixA = new double[size, size];
        double[] vectorZ = new double[size];

        // 3. Ogni componente scrive i propri coefficienti dentro matrixA e vectorZ
        foreach (var component in _components)
        {
            component.Stamp(matrixA, vectorZ, nodeCount);
        }

        return (matrixA, vectorZ);
    }
    
    // Risolve il circuito in corrente continua (DC) e restituisce il vettore risultato x
    public double[] SolveDC()
    {
        var (matrixA, vectorZ) = BuildSystem();
        return LinearSolver.Solve(matrixA, vectorZ);
    }
}