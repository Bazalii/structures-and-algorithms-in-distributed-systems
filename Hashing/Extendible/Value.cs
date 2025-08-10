namespace Hashing.Extendible;

public readonly record struct Value(string Content) : IBinarySerializable<Value>
{
    public void Serialize(BinaryWriter writer)
    {
        writer.Write(Content);
    }

    public static Value Deserialize(BinaryReader reader)
    {
        return new Value(reader.ReadString());
    }
}