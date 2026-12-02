using System.Text;
namespace MediaCatalogStudio;
public static class TextCatalog {
    static string Clean(string value)=>string.Join(" ",value.Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries));
    static string Year(Media m)=>m.Year>0?$" ({m.Year})":"";
    static string Key(Media m)=>m.Type=="Unknown"||(m.Type=="TV"&&(m.Season<0||m.Episode<0))?"path:"+m.Path:m.TmdbId>0?$"{m.Type}:{m.TmdbId}:{m.Season}:{m.Episode}":$"{m.Type}:{Metadata.Norm(m.Title)}:{m.Year}:{m.Season}:{m.Episode}";
    public static string Render(IEnumerable<Media> input){
        var all=input.ToList();var files=all.Where(m=>m.Available).ToList();
        var unique=files.GroupBy(Key).Select(g=>g.OrderByDescending(m=>m.Locked).ThenByDescending(m=>!string.IsNullOrWhiteSpace(m.Collection)).First()).ToList();
        var franchises=unique.Where(m=>m.Type=="Movie"&&!string.IsNullOrWhiteSpace(m.Collection)).GroupBy(m=>Clean(m.Collection),StringComparer.OrdinalIgnoreCase).OrderBy(g=>g.Key,StringComparer.OrdinalIgnoreCase).ToList();
        var standalone=unique.Where(m=>m.Type=="Movie"&&string.IsNullOrWhiteSpace(m.Collection)).OrderBy(m=>m.Title,StringComparer.OrdinalIgnoreCase).ThenBy(m=>m.Year).ToList();
        var tv=unique.Where(m=>m.Type=="TV").GroupBy(m=>m.TmdbId>0?"id:"+m.TmdbId:Metadata.Norm(m.Title)+":"+m.Year).OrderBy(g=>g.First().Title,StringComparer.OrdinalIgnoreCase).ToList();
        var other=unique.Where(m=>m.Type!="Movie"&&m.Type!="TV").OrderBy(m=>m.Title,StringComparer.OrdinalIgnoreCase).ToList();
        var b=new StringBuilder();string line=new('=',72);string thin=new('-',72);
        void Section(string title){b.AppendLine().AppendLine(line).AppendLine(title).AppendLine(line).AppendLine();}
        void Movie(Media m)=>b.AppendLine("    • "+Clean(m.Title)+Year(m));
        b.AppendLine(line).AppendLine("                         MEDIA CATALOG").AppendLine("                    ORGANIZED LIBRARY INVENTORY").AppendLine(line).AppendLine($"Generated: {DateTime.Now:MMMM d, yyyy}").AppendLine($"Movie titles: {unique.Count(m=>m.Type=="Movie"):N0}  |  TV series: {tv.Count:N0}  |  Franchises: {franchises.Count:N0}").AppendLine($"Available files: {files.Count:N0}  |  Unavailable files excluded: {all.Count-files.Count:N0}").AppendLine("Duplicate identified titles/episodes are consolidated.");
        Section("01  |  MOVIE FRANCHISES");if(franchises.Count==0)b.AppendLine("    (No assigned franchises)");foreach(var g in franchises){b.AppendLine(Clean(g.Key).ToUpperInvariant()+$"  [{g.Count()} titles]").AppendLine(thin);foreach(var m in g.OrderBy(m=>m.Year==0?int.MaxValue:m.Year).ThenBy(m=>m.Title))Movie(m);b.AppendLine();}
        Section("02  |  STANDALONE MOVIES");if(standalone.Count==0)b.AppendLine("    (None)");foreach(var m in standalone)Movie(m);
        Section("03  |  TELEVISION SERIES");if(tv.Count==0)b.AppendLine("    (None)");foreach(var g in tv){b.AppendLine(Clean(g.First().Title).ToUpperInvariant()+Year(g.First())).AppendLine(thin);foreach(var season in g.GroupBy(m=>m.Season).OrderBy(s=>s.Key)){b.AppendLine(season.Key<0?"  Unassigned season":season.Key==0?"  Specials":$"  Season {season.Key:00}");foreach(var m in season.OrderBy(m=>m.Episode))b.AppendLine(m.Episode<0?"    • "+Clean(m.Filename):$"    • S{m.Season:00}E{m.Episode:00}");}b.AppendLine();}
        Section("04  |  UNIDENTIFIED / OTHER MEDIA");if(other.Count==0)b.AppendLine("    (None)");foreach(var m in other)Movie(m);
        b.AppendLine().AppendLine(line).AppendLine("                           END OF CATALOG").AppendLine(line);return b.ToString();
    }
}
