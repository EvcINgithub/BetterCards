using System.Text;

namespace BetterCards.Modular;

internal static class WorkshopSearch
{
    private static readonly Lazy<Dictionary<char,string>> Readings=new(() => {
        using var stream=typeof(WorkshopSearch).Assembly.GetManifestResourceStream("BetterCards.Pinyin.txt")!;
        using var reader=new StreamReader(stream);
        var readings=new Dictionary<char,string>();
        while(reader.ReadLine() is { Length: >1 } line)readings[line[0]]=line[1..];
        return readings;
    });

    internal static string Index(string text)
    {
        var compact=new StringBuilder();
        var full=new StringBuilder();
        var initials=new StringBuilder();
        foreach(char ch in text.Normalize(NormalizationForm.FormKC)){
            if(char.IsWhiteSpace(ch))continue;
            compact.Append(ch);
            if(Readings.Value.TryGetValue(ch,out var syllable)){
                full.Append(syllable);initials.Append(syllable[0]);
            }else{full.Append(ch);initials.Append(ch);}
        }
        return $"{text} {compact} {full} {initials}";
    }
}
