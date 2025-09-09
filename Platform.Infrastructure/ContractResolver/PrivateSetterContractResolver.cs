using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Platform.Infrastructure.ContractResolver;

public sealed class PrivateSetterContractResolver : DefaultContractResolver
{
    protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
    {
        var prop = base.CreateProperty(member, memberSerialization);

        if (prop.Writable || member is not PropertyInfo pi) return prop;
        // If there is a non-public setter, allow writing
        var setter = pi.GetSetMethod(true);
        if (setter != null) prop.Writable = true;

        return prop;
    }
}