namespace CircuitSim.Core;

public abstract class Component
{
    public string Name { get; }
    public int NodeA { get; } // Terminale positivo / primo pin (0 = GND)
    public int NodeB { get; } // Terminale negativo / secondo pin (0 = GND)
    
    protected Component(string name, int nodeA, int nodeB)
    {
        // check se name è null
        if (name is null || name.IsWhiteSpace())
            throw new ArgumentNullException(name);
        
        Name = name;
        
        // check se i nodi sono uguali
        if (nodeA == nodeB) throw new ArgumentException("Node A and Node B cannot be the same");
        if (nodeA < 0 || nodeB < 0) throw new ArgumentOutOfRangeException();
        NodeA = nodeA;
        NodeB = nodeB;
    }
    
    // Ogni componente implementa questo metodo per scrivere i suoi valori nella matrice A e nel vettore z
    public abstract void Stamp(double[,] matrixA, double[] vectorZ, int nodeCount);
}