namespace Hashing.Extendible;

public interface IBinarySerializable<out T>
{
    void Serialize(BinaryWriter writer);
    static abstract T Deserialize(BinaryReader reader);
}