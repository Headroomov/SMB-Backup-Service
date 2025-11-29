using YamlDotNet.Serialization;

namespace SMBBackupService.InfrastructureLayer;

public static class Serialization
{
    public static string Serialize<TObject>(TObject obj)
    {
        ISerializer serializer = new SerializerBuilder().Build();

        return serializer.Serialize(obj);
    }

    public static bool TryDeserialize<TObject>(string serializedObject, out TObject? result, out Exception? exception)
    {
        result = default;
        exception = null;

        IDeserializer deserializer = new DeserializerBuilder().Build();

        try
        {
            result = deserializer.Deserialize<TObject>(serializedObject);
            return true;
        }
        catch (Exception ex)
        {
            exception = ex;
            return false;
        }
    }
}
