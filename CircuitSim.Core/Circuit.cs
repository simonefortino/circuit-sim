namespace CircuitSim.Core;

public class Circuit
{
    private readonly List<Component> _components = new();
    
    // Tiene il conto dei generatori di tensione aggiunti finora,
    // così possiamo assegnare a ciascuno il suo SourceIndex (0, 1, 2...) in automatico.
    private int _voltageSourceCount = 0;

    public void AddResistor(string name, int nodeA, int nodeB, double resistance)
    {
        AddComponent(new Resistor(name, nodeA, nodeB, resistance));
    }

    public void AddVoltageSource(string name, int nodeA, int nodeB, double voltage)
    {
        AddComponent(new VoltageSource(name, nodeA, nodeB, voltage, _voltageSourceCount));
        _voltageSourceCount++;
    }

    private void AddComponent(Component component)
    {
        // se il nome esiste già lancia un eccezione
        bool nameExists = _components.Any(c =>
            c.Name.Equals(component.Name, StringComparison.OrdinalIgnoreCase));
        if (nameExists) throw new ArgumentException($"Component with name {component.Name} already exists");
        
        _components.Add(component);
    }
    
    // Controlla se il circuito è risolvibile
    private void Validate()
    {
        if (_components.Count == 0) 
            throw new InvalidOperationException("There are no components defined");
        
        bool hasGround = false;
        var activeNodes = new HashSet<int>();
        int maxNode = 0;

        foreach (Component c in _components)
        {
            if (c.NodeA == 0 || c.NodeB == 0) 
                hasGround = true;

            if (c.NodeA > 0)
            {
                activeNodes.Add(c.NodeA);
                maxNode = Math.Max(maxNode, c.NodeA);
            }
            
            if(c.NodeB > 0)
            {
                activeNodes.Add(c.NodeB);
                maxNode = Math.Max(maxNode, c.NodeB);
            }
        }

        if (!hasGround) 
            throw new InvalidOperationException("There are no ground nodes defined");

        if (activeNodes.Count != maxNode) 
            throw new InvalidOperationException("Inconsistent node naming: the highest node number doesn't correspond to the amount of nodes");
    }
    
    // Assembla la matrice A e il vettore z pronti per essere risolti
    private (double[,] MatrixA, double[] VectorZ) BuildSystem()
    {
        // Validazione del circuito
        Validate();
        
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