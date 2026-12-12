using System;
using Core.Matrices;
using Core.SLAE;
using CSparse;
using CSparse.Double;
using CSparse.Double.Factorization;

namespace Core.SLAESolvers;

/// <summary>
/// Прямой решатель на разложении Холецкого (CSparse.NET) для симметричных положительно определённых СЛАУ.
/// Работает с <see cref="CSparseMatrix"/>.
/// </summary>
public class CSparseSLAESolver : ISLAESolver
{
    public ISLAE SLAE { get; }

    private readonly CSparseMatrix _matrix;
    private SparseCholesky? _cholesky;

    public CSparseSLAESolver(ISLAE slae)
    {
        SLAE = slae;
        _matrix = slae.Matrix as CSparseMatrix
                  ?? throw new ArgumentException(
                      $"{nameof(CSparseSLAESolver)} работает только с {nameof(CSparseMatrix)}.", nameof(slae));
    }

    public void Prepare()
    {
        // Нижний треугольник в CSR - это верхний треугольник в CSC: массивы передаются без копирования.
        var upperTriangle = new SparseMatrix(
            _matrix.N, _matrix.N,
            _matrix.Values, _matrix.RowIndices, _matrix.ColumnPointers);

        try
        {
            _cholesky = SparseCholesky.Create(upperTriangle, ColumnOrdering.MinimumDegreeAtPlusA);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Не удалось выполнить разложение Холецкого: матрица СЛАУ не является " +
                "симметричной положительно определённой (проверьте знаки λ и σ и наличие первых краевых условий).",
                ex);
        }
    }

    public double[] Solve()
    {
        if (_cholesky is null)
            throw new InvalidOperationException($"Перед {nameof(Solve)} необходимо вызвать {nameof(Prepare)}.");

        var solution = new double[SLAE.Matrix.N];

        _cholesky.Solve(SLAE.RightPart, solution);

        return solution;
    }

    public void Dispose() { }
}