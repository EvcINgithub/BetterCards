using System.Reflection;
using BetterCards.Core;

namespace BetterCards.Modular;
internal static class BuiltIn099Profiles
{
    internal static IEnumerable<(string Id,ConfigurationProfileDocument Document)> Read(bool splitActions = true)
    {
        var assembly=typeof(BuiltIn099Profiles).Assembly;
        foreach(var role in new[]{"Ironclad","Silent","Defect","Necrobinder","Regent","AllRoles","All","AllGameplay","AllComplete"}){
            using var stream=assembly.GetManifestResourceStream("BetterCards.Profiles099."+role+".json")??throw new InvalidDataException("Missing bundled 0.99 profile: "+role);
            using var reader=new StreamReader(stream);
            var document = ConfigurationJson.Read<ConfigurationProfileDocument>(reader.ReadToEnd());
            yield return (role=="AllComplete"?"builtin-all-complete-0099":role=="AllGameplay"?"builtin-all-colorless-0099-gameplay":role=="All"?"builtin-all-colorless-0099":role=="AllRoles"?"builtin-all-0099":"builtin-"+role.ToLowerInvariant()+"-0099",
                splitActions ? document with { Configuration = SplitCardActions.ForDefaults(document.Configuration) } : document);
        }
    }
    internal static void Install(ConfigurationProfiles profiles)
    {
        foreach(var (id,document) in Read())profiles.EnsureBuiltIn(id,document.Name,document.Configuration,document.Description);
    }
}
