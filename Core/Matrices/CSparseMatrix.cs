using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Matrices;

/// <summary>
/// Симметричная разреженная матрица для решателя CSparse.
/// Хранится только нижний треугольник в формате CSR (по строкам: j &lt;= i, диагональ последняя в строке).
/// Те же массивы, прочитанные как CSC (по столбцам), дают верхний треугольник,
/// который ожидает SparseCholesky, поэтому конвертация формата не нужна.
/// </summary>
public class CSparseMatrix : IMatrix
{
    public int N => ia.Length - 1;

    private double[] a = [];
    private int[] ia = [];
    private int[] ja = [];

    // Массивы для решателя: как CSC верхний треугольник.
    internal double[] Values => a;
    internal int[] RowIndices => ja;
    internal int[] ColumnPointers => ia;

    public CSparseMatrix(SortedSet<int>[] profile)
    {
        SetProfile(profile);
    }

    public void AddLocal(int[] dofs, double[,] matrix, double coeff = 1.0)
    {
        for (int i = 0; i < dofs.Length; i++)
        {
            for (int j = i; j < dofs.Length; j++)
            {
                var dofI = dofs[i];
                var dofJ = dofs[j];

                // элемент (row, col) лежит в нижнем треугольнике: col <= row
                var row = Math.Max(dofI, dofJ);
                var col = Math.Min(dofI, dofJ);

                var targetIndex = BinarySearch(ja, col, ia[row], ia[row + 1] - 1);

                if (targetIndex != -1)
                    a.ThreadSafeAdd(targetIndex, coeff * matrix[i, j]);
            }
        }
    }

    public void Clear()
    {
        Array.Clear(a);
    }

    public void MultVect(ReadOnlySpan<double> to, double[] result)
    {
        Array.Fill(result, 0.0);

        // нижний треугольник вместе с диагональю
        for (int i = 0; i < N; i++)
        {
            var k1 = ia[i];
            var k2 = ia[i + 1];

            result[i] += AlgorithmsLA.SparseMult(a.AsSpan(k1, k2 - k1), ja.AsSpan(k1, k2 - k1), to);
        }

        // зеркальный верхний треугольник без диагонали (диагональ - последний элемент строки)
        for (int i = 0; i < N; i++)
        {
            var k1 = ia[i];
            var k2 = ia[i + 1] - 1;

            AlgorithmsLA.SparseAdd(result, ja.AsSpan(k1, k2 - k1), a.AsSpan(k1, k2 - k1), to[i]);
        }
    }

    public void SetProfile(SortedSet<int>[] profile)
    {
        BuildLowerTriangleRowSparseMatrixPortrait(profile);

        a = new double[ia[^1]];
    }

    public void Symmetrize(int dof, double value, double[] RightPart)
    {
        // столбец dof ниже диагонали: элементы (i, dof), i > dof, лежат в строках i
        for (int i = dof + 1; i < N; i++)
        {
            var targetIndex = BinarySearch(ja, dof, ia[i], ia[i + 1] - 1);

            if (targetIndex != -1)
            {
                RightPart.ThreadSafeAdd(i, -a[targetIndex] * value);
                a.ThreadSafeSet(targetIndex, 0);
            }
        }

        // строка dof: элементы (dof, j), j < dof, и диагональ (последний элемент строки)
        var ia0 = ia[dof];
        var ia1 = ia[dof + 1];

        a.ThreadSafeSet(ia1 - 1, 1.0);

        for (int ind = ia0; ind < ia1 - 1; ind++)
        {
            var j = ja[ind];

            RightPart.ThreadSafeAdd(j, -a[ind] * value);
            a.ThreadSafeSet(ind, 0);
        }
    }

    private void BuildLowerTriangleRowSparseMatrixPortrait(SortedSet<int>[] profile)
    {
        ia = new int[profile.Length + 1];

        for (int i = 0; i < profile.Length; i++)
            ia[i + 1] = ia[i] + profile[i].Count(j => j <= i);

        ja = new int[ia[^1]];

        for (int i = 0; i < profile.Length; i++)
            profile[i]
                .Where(j => j <= i)
                .ToArray()
                .AsSpan()
                .CopyTo(ja.AsSpan(ia[i]));
    }

    private static int BinarySearch(int[] array, int target, int low, int high)
    {
        while (low <= high)
        {
            var mid = (low + high) / 2;
            var midValue = array[mid];

            if (midValue == target)
                return mid;
            else if (midValue < target)
                low = mid + 1;
            else
                high = mid - 1;
        }

        return -1;
    }
}