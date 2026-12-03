namespace CircuitSim.Core;

public abstract class Component
{
    public string Name { get; }
    public int NodeA { get; } // Terminale positivo / primo pin (0 = GND)
    public int NodeB { get; } // Terminale negativo / secondo pin (0 = GND)
    
    protected Component(string name, int nodeA, int nodeB)
    {
        Name = name;
        NodeA = nodeA;
        NodeB = nodeB;
    }
    
    // Ogni componente implementa questo metodo per scrivere i suoi valori nella matrice A e nel vettore z
    public abstract void Stamp(double[,] matrixA, double[] vectorZ, int nodeCount);
}