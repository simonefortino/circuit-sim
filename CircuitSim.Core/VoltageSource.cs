namespace CircuitSim.Core;

public class VoltageSource : Component
{
    public double Voltage { get; }
    
    // Indice progressivo del generatore (0 per il primo, 1 per il secondo, ecc.)
    public int SourceIndex { get; }

    public VoltageSource(string name, int nodeA, int nodeB, double voltage, int sourceIndex)
        : base(name, nodeA, nodeB)
    {
        if (double.IsNaN(voltage) || !double.IsFinite(voltage)) throw  new ArgumentOutOfRangeException(nameof(voltage));
        Voltage = voltage;
        
        if (sourceIndex < 0) throw new ArgumentOutOfRangeException(nameof(sourceIndex));
        SourceIndex = sourceIndex;
    }

    public override void Stamp(double[,] matrixA, double[] vectorZ, int nodeCount)
    {
        // Le prime 'nodeCount' righe/colonne sono occupate dalle tensioni dei nodi;
        // le incognite di corrente dei generatori partono subito dopo.
        int k = nodeCount + SourceIndex;

        // Morsetto positivo (+): la corrente incognita entra nel bilancio del nodo
        if (NodeA > 0)
        {
            matrixA[NodeA - 1, k] += 1.0; 
            matrixA[k, NodeA - 1] += 1.0;
        }

        // Morsetto negativo (-)
        if (NodeB > 0)
        {
            matrixA[NodeB - 1, k] -= 1.0;
            matrixA[k, NodeB - 1] -= 1.0;
        }

        // Impone la differenza di potenziale ai capi del generatore nel vettore noto
        vectorZ[k] = Voltage;
    }
}