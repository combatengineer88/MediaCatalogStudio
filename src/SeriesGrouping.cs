namespace MediaCatalogStudio;
// A provider ID is identity; title is only a fallback for unidentified files.
public static class SeriesGrouping {
 public static List<IGrouping<string,Media>> Build(IEnumerable<Media> source){
 var all=source.Where(m=>m.Type=="TV"&&m.Available).ToList();
 var byTm=all.Where(m=>m.TmdbId>0&&m.TvdbId>0).GroupBy(m=>m.TmdbId).ToDictionary(g=>g.Key,g=>g.Select(m=>m.TvdbId).Distinct().ToArray());
 string Key(Media m){if(m.TvdbId>0)return "tvdb:"+m.TvdbId;
 if(m.TmdbId>0){if(byTm.TryGetValue(m.TmdbId,out var ids)&&ids.Length==1)return "tvdb:"+ids[0];return "tmdb:"+m.TmdbId;}
 var candidates=all.Where(x=>Metadata.Norm(x.Title)==Metadata.Norm(m.Title)&&(m.Year==0||x.Year==0||m.Year==x.Year)).Select(x=>x.TvdbId>0?"tvdb:"+x.TvdbId:x.TmdbId>0?(byTm.TryGetValue(x.TmdbId,out var mapped)&&mapped.Length==1?"tvdb:"+mapped[0]:"tmdb:"+x.TmdbId):"").Where(x=>x!="").Distinct().ToList();
 return candidates.Count==1?candidates[0]:"title:"+Metadata.Norm(m.Title)+":"+m.Year;
 }
 return all.GroupBy(Key).ToList();
 }
 public static string Label(IGrouping<string,Media> g)=>g.GroupBy(m=>m.Title,StringComparer.OrdinalIgnoreCase).OrderByDescending(x=>x.Count()).ThenBy(x=>x.Key,StringComparer.OrdinalIgnoreCase).First().Key;
 public static Dictionary<string,string> Labels(IEnumerable<IGrouping<string,Media>> groups){var a=groups.ToList();var names=a.ToDictionary(g=>g.Key,Label);var duplicates=names.GroupBy(x=>x.Value,StringComparer.OrdinalIgnoreCase).Where(g=>g.Count()>1).SelectMany(g=>g.Select(x=>x.Key)).ToHashSet();foreach(var key in duplicates)names[key]+=" ["+key+"]";return names;}
}
