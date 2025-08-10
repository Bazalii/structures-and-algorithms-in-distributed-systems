namespace BTree.Extensions;

public static class ComparisonExtensions
{
    public static bool IsGreater<T>(this T element, T comparableElement) where T : IComparable<T> =>
        element.CompareTo(comparableElement) > 0;

    public static bool IsEqual<T>(this T element, T comparableElement) where T : IComparable<T> =>
        element.CompareTo(comparableElement) == 0;

    public static bool IsGreaterOrEqual<T>(this T element, T comparableElement) where T : IComparable<T> =>
        IsGreater(element, comparableElement) ||
        IsEqual(element, comparableElement);
}