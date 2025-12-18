namespace backend.Services;

public class UUID
{
    public static string GenerateUUID()
    {
        return Guid.NewGuid().ToString();
    }
}