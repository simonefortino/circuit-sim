namespace CircuitSim.Core;

public class Resistor : Component
{
    public double Resistance { get; }

    public Resistor(string name, int nodeA, int nodeB, double resistance)
        : base(name, nodeA, nodeB)
    {
        if (resistance <= 0 || double.IsNaN(resistance) || !double.IsFinite(resistance)) throw new ArgumentOutOfRangeException(nameof(resistance));
        
        Resistance = resistance;
    }
    
    public override void Stamp(double[,] matrixA, double[] vectorZ, int nodeCount)
    {
        double g = 1.0 / Resistance; // conduttanza in Siemens

        // se NodeA = 1 avrà la prima colonna -> 1 - 1 = 0 (indice nella matrice)
        if (NodeA > 0)
            matrixA[NodeA - 1, NodeA - 1] += g;

        if (NodeB > 0)
            matrixA[NodeB - 1, NodeB - 1] += g;

        if (NodeA > 0 && NodeB > 0)
        {
            matrixA[NodeA - 1, NodeB - 1] -= g;
            matrixA[NodeB - 1, NodeA - 1] -= g;
        }
    }
}