using System.Text.Json.Serialization;

namespace RobloxCloudApi.APITypes.TypeBases;

public class OldWrappedResponseBase<T> 
{

    [JsonPropertyName("data")] public virtual T[] List { get; set; } = Array.Empty<T>();

    public static implicit operator T?(OldWrappedResponseBase<T> old)
    {
        return old.List[0];
    }
    
    public virtual T? Value => List[0];
}