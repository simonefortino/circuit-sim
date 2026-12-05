using CircuitSim.Core.Exceptions;

namespace CircuitSim.Core;

public static class LinearSolver
{
    // Soglia sotto la quale un numero in virgola mobile viene arrotondato a 0
    private const double PivotEpsilon = 1e-12;
    
    public static double[] Solve(double[,] matrixA, double[] vectorZ)
    {
        ArgumentNullException.ThrowIfNull(matrixA);
        ArgumentNullException.ThrowIfNull(vectorZ);
        
        int n = vectorZ.Length;
        
        // Verifica che la matrice sia quadrata e compatibile con il vettore dei termini noti
        if (matrixA.GetLength(0) != n || matrixA.GetLength(1) != n)
            throw new ArgumentException("Matrix A must be square and have the same dimension as vector z.");

        // Cloniamo matrice e vettore per non alterare i dati originali passati dal circuito
        double[,] a = (double[,])matrixA.Clone();
        double[] b = (double[])vectorZ.Clone();

        // FASE 1: Eliminazione in avanti (trasforma la matrice 'a' in triangolare superiore)
        for (int i = 0; i < n; i++)
        {
            // Partial Pivoting: cerchiamo nella colonna 'i' (dalla riga 'i' in giù)
            // la riga con il valore assoluto più grande da portare sulla diagonale.
            // È fondamentale nell'MNA perché i generatori di tensione mettono degli 0 sulla diagonale
            int maxRow = i;
            for (int k = i + 1; k < n; k++)
            {
                if (Math.Abs(a[k, i]) > Math.Abs(a[maxRow, i]))
                    maxRow = k;
            }

            // Scambiamo la riga corrente 'i' con 'maxRow' sia nella matrice che nel vettore 'b'
            if (maxRow != i)
            {
                for (int k = i; k < n; k++)
                    (a[i, k], a[maxRow, k]) = (a[maxRow, k], a[i, k]);

                (b[i], b[maxRow]) = (b[maxRow], b[i]);
            }

            // Se anche dopo lo scambio il pivot è praticamente zero, il sistema non ha soluzione unica
            // (es. circuito scollegato da GND oppure due generatori di tensione in parallelo).
            if (Math.Abs(a[i, i]) < PivotEpsilon)
                throw new CircuitSimulationException("Circuit cannot be resolved. Check for parallel voltage sources.");

            // Azzeriamo tutti gli elementi sotto il pivot a[i, i] sottraendo multipli della riga 'i'
            for (int k = i + 1; k < n; k++)
            {
                double factor = a[k, i] / a[i, i];

                for (int j = i; j < n; j++)
                    a[k, j] -= factor * a[i, j];

                b[k] -= factor * b[i];
            }
        }

        // FASE 2: Sostituzione all'indietro (ricaviamo le incognite partendo dall'ultima riga)
        double[] x = new double[n];
        for (int i = n - 1; i >= 0; i--)
        {
            double sum = 0.0;
            for (int j = i + 1; j < n; j++)
                sum += a[i, j] * x[j];

            x[i] = (b[i] - sum) / a[i, i];

            if (!double.IsFinite(x[i]))
                throw new CircuitSimulationException(
                    "Numeric error during simulation. Some components may have disproportionate values.");
        }

        return x;
    }
}