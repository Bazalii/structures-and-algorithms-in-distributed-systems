namespace Hashing.Extendible;

public readonly record struct Key(int Id) : IBinarySerializable<Key>
{
    public void Serialize(BinaryWriter writer)
    {
        writer.Write(Id);
    }

    public static Key Deserialize(BinaryReader reader)
    {
        return new Key(reader.ReadInt32());
    }
}