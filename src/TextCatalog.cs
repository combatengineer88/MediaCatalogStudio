using System.Text;
namespace MediaCatalogStudio;
public static class TextCatalog {
    static string Clean(string value)=>string.Join(" ",value.Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries));
    static string Year(Media m)=>m.Year>0?$" ({m.Year})":"";
    static string Key(Media m)=>m.Type=="Unknown"||(m.Type=="TV"&&(m.Season<0||m.Episode<0))?"path:"+m.Path:m.TmdbId>0?$"{m.Type}:{m.TmdbId}:{m.Season}:{m.Episode}":$"{m.Type}:{Metadata.Norm(m.Title)}:{m.Year}:{m.Season}:{m.Episode}";
    public static string Render(IEnumerable<Media> input,IEnumerable<FranchiseDefinition>? online=null){
        var all=input.ToList();var files=all.Where(m=>m.Available).ToList();
        var unique=files.GroupBy(Key).Select(g=>g.OrderByDescending(m=>m.Locked).ThenByDescending(m=>!string.IsNullOrWhiteSpace(m.Collection)).First()).ToList();
        var defs=FranchiseCatalog.Definitions(unique,online??[]);
        var visible=FranchiseCatalog.Visible(unique,defs);
        var memberships=unique.Where(m=>m.Type=="Movie").SelectMany(m=>FranchiseCatalog.Groups(m,defs,visible).Where(g=>g.StartsWith("Franchise: ")).Select(g=>(Name:g[11..],Movie:m))).ToList();
        var franchises=memberships.GroupBy(x=>x.Name,StringComparer.OrdinalIgnoreCase).OrderBy(g=>g.Key,StringComparer.OrdinalIgnoreCase).Select(g=>new {Key=g.Key,Movies=g.Select(x=>x.Movie).ToList()}).ToList();
        var standalone=unique.Where(m=>m.Type=="Movie"&&!memberships.Any(x=>x.Movie==m)&&!FranchiseCatalog.Groups(m,defs,visible).Any(g=>g.StartsWith("Universe: "))).OrderBy(m=>m.Title,StringComparer.OrdinalIgnoreCase).ThenBy(m=>m.Year).ToList();
        var tv=SeriesGrouping.Build(files).OrderBy(g=>g.First().Title,StringComparer.OrdinalIgnoreCase).ToList();
        var other=unique.Where(m=>m.Type!="Movie"&&m.Type!="TV").OrderBy(m=>m.Title,StringComparer.OrdinalIgnoreCase).ToList();
        var b=new StringBuilder();string line=new('=',72);string thin=new('-',72);
        void Section(string title){b.AppendLine().AppendLine(line).AppendLine(title).AppendLine(line).AppendLine();}
        void Movie(Media m)=>b.AppendLine("    • "+Clean(m.Title)+Year(m));
        b.AppendLine(line).AppendLine("                         MEDIA CATALOG").AppendLine("                    ORGANIZED LIBRARY INVENTORY").AppendLine(line).AppendLine($"Generated: {DateTime.Now:MMMM d, yyyy}").AppendLine($"Movie titles: {unique.Count(m=>m.Type=="Movie"):N0}  |  TV series: {tv.Count:N0}  |  Franchises: {franchises.Count:N0}").AppendLine($"Available files: {files.Count:N0}  |  Unavailable files excluded: {all.Count-files.Count:N0}").AppendLine("Duplicate identified titles/episodes are consolidated.");
        Section("01  |  MOVIE FRANCHISES");if(franchises.Count==0)b.AppendLine("    (No assigned franchises)");foreach(var g in franchises){b.AppendLine(Clean(g.Key).ToUpperInvariant()+$"  [{g.Movies.Count} titles]").AppendLine(thin);foreach(var m in g.Movies.OrderBy(m=>m.Year==0?int.MaxValue:m.Year).ThenBy(m=>m.Title))Movie(m);b.AppendLine();}
        Section("02  |  CINEMATIC UNIVERSES");foreach(var d in defs.Where(d=>d.Kind=="Universe")){var owned=d.Titles.Select(t=>unique.FirstOrDefault(m=>FranchiseCatalog.Matches(m,t))).OfType<Media>().Distinct().ToList();b.AppendLine(d.Name.ToUpperInvariant()+$"  [{owned.Count}/{d.Titles.Count}]").AppendLine(thin).AppendLine(d.Scope);foreach(var m in owned.OrderBy(m=>m.Year).ThenBy(m=>m.Title))Movie(m);b.AppendLine();}
        Section("03  |  STANDALONE MOVIES");if(standalone.Count==0)b.AppendLine("    (None)");foreach(var m in standalone)Movie(m);
        Section("04  |  TELEVISION SERIES");if(tv.Count==0)b.AppendLine("    (None)");foreach(var g in tv){b.AppendLine(Clean(g.First().Title).ToUpperInvariant()+Year(g.First())).AppendLine(thin);foreach(var season in g.SelectMany(EpisodeCoverage.Numbers).Distinct().GroupBy(e=>e.Season).OrderBy(s=>s.Key)){b.AppendLine(season.Key==0?"  Specials":$"  Season {season.Key:00}");foreach(var ep in season.OrderBy(e=>e.Episode))b.AppendLine($"    • S{ep.Season:00}E{ep.Episode:00}");}var unresolved=g.Where(m=>EpisodeCoverage.Numbers(m).Count==0).ToList();if(unresolved.Count>0){b.AppendLine("  Unresolved episode numbering");foreach(var m in unresolved)b.AppendLine("    • "+Clean(m.Filename));}b.AppendLine();}
        Section("05  |  UNIDENTIFIED / OTHER MEDIA");if(other.Count==0)b.AppendLine("    (None)");foreach(var m in other)Movie(m);
        b.AppendLine().AppendLine(line).AppendLine("                           END OF CATALOG").AppendLine(line);return b.ToString();
    }
}
