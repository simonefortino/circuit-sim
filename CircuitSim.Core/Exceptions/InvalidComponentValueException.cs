namespace CircuitSim.Core.Exceptions;

public class InvalidComponentValueException : Exception
{
    public InvalidComponentValueException()
    {
        Console.WriteLine("Invalid component value.");
    }

    public InvalidComponentValueException(string message)
    {
        Console.WriteLine(message);
    }
}