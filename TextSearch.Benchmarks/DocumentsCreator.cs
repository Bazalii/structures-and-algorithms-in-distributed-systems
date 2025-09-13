namespace TextSearch.Benchmarks;

public static class DocumentsCreator
{
    private const string Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    public static Dictionary<string, string>[] CreateDocuments(
        int numberOfDocuments,
        int stringLength,
        int numberOfProperties) =>
        Enumerable
            .Range(0, numberOfDocuments)
            .Select(_ =>
            {
                var result = new Dictionary<string, string>(numberOfProperties);

                for (var i = 0; i < numberOfProperties; i++)
                {
                    result.Add(GenerateRandomString(stringLength), GenerateRandomString(stringLength));
                }

                return result;
            })
            .ToArray();

    private static string GenerateRandomString(int length) =>
        new(Enumerable
            .Repeat(Chars, length)
            .Select(chars => chars[Random.Shared.Next(chars.Length)])
            .ToArray());
}