namespace CircuitSim.Tests;

public static class Test
{
    private static int _totalTests = 0;
    private static int _passed = 0;
    private static int _failed = 0;

    // Esegue un singolo caso di test assegnandogli un numero progressivo automatico
    public static void Run(string testName, Action test)
    {
        int currentTest = ++_totalTests;

        try
        {
            test();
            _passed++;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[{currentTest:D2}] [PASS] {testName}");
        }
        catch (Exception ex)
        {
            _failed++;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{currentTest:D2}] [FAIL] {testName} -> {ex.Message}");
        }
        finally
        {
            Console.ResetColor();
        }
    }

    // Verifica che due double coincidano entro una soglia di tolleranza
    public static void AssertEqual(double expected, double actual, double tolerance = 1e-6)
    {
        if (double.IsNaN(actual) || Math.Abs(expected - actual) > tolerance)
            throw new Exception($"Expected {expected}, but got {actual}.");
    }

    // Verifica che il blocco di codice lanci esattamente l'eccezione di tipo T
    public static void AssertThrows<T>(Action action) where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            // Eccezione attesa catturata: il test è superato
            return;
        }
        catch (Exception ex)
        {
            // È stata lanciata un'eccezione di tipo diverso da quello atteso
            throw new Exception($"Expected {typeof(T).Name}, but threw {ex.GetType().Name}.");
        }

        // Se l'esecuzione arriva qui, non è stato lanciato nessun errore
        throw new Exception($"Expected {typeof(T).Name}, but no exception was thrown.");
    }

    // Stampa il bilancio finale di tutti i test eseguiti
    public static void PrintSummary()
    {
        Console.WriteLine($"\nSummary: {_totalTests} total, {_passed} passed, {_failed} failed.");
    }
}