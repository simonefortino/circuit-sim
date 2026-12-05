namespace CircuitSim.Core.Exceptions;

public class CircuitSimulationException : Exception
{
    public CircuitSimulationException(string message)
        : base(message) { }
    
    public CircuitSimulationException(string message, Exception innerException)
        : base(message, innerException) { }
}