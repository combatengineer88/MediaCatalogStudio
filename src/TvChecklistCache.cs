using System.IO;
using System.Text.Json;
namespace MediaCatalogStudio;
public record CachedEpisode(int Season,int Episode,string Name,string AirDate);
public record CachedTvChecklist(string Scope,string Order,string Mode,bool Specials,DateTimeOffset CheckedAt,List<CachedEpisode> Episodes,string Identity){
 public static string Signature(IEnumerable<Media> local)=>string.Join("|",local.Where(m=>m.Available).SelectMany(m=>new[]{m.TvdbId>0?"tvdb:"+m.TvdbId:"",m.TmdbId>0?"tmdb:"+m.TmdbId:""}).Where(x=>x!="").Distinct().OrderBy(x=>x,StringComparer.Ordinal));
 public static CachedTvChecklist From(TvSnapshot s,IEnumerable<Media> local)=>new(s.Scope,s.Order,s.Mode,s.Specials,DateTimeOffset.Now,s.Expected.Select(e=>new CachedEpisode(e.Season,e.Episode,e.Name,e.AirDate)).ToList(),Signature(local));
 public bool Compatible(IEnumerable<Media> local,string mode,bool specials)=>Episodes is {Count:>0}&&Mode==mode&&Specials==specials&&local.All(m=>m.TvOrder==Order)&&Identity==Signature(local);
 public TvSnapshot Snapshot()=>new(Scope+" • checked "+CheckedAt.LocalDateTime.ToString("yyyy-MM-dd"),Order,Mode,Specials,Episodes.Select(e=>(e.Season,e.Episode,e.Name,e.AirDate)).ToList());
}
public static class TvChecklistCache {
 public static Dictionary<string,CachedTvChecklist> Load(string path){
  if(!File.Exists(path))return new();
  try{return JsonSerializer.Deserialize<Dictionary<string,CachedTvChecklist>>(File.ReadAllText(path))??new();}
  catch(JsonException){return new();}
  catch(IOException){return new();}
 }
 public static void Save(string path,Dictionary<string,CachedTvChecklist> data){
  Directory.CreateDirectory(Path.GetDirectoryName(path)!);var temp=path+".tmp";
  File.WriteAllText(temp,JsonSerializer.Serialize(data));File.Move(temp,path,true);
 }
}
