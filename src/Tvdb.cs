using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.IO;
namespace MediaCatalogStudio;
public record TvIdentity(int Id,string Name,int Year){public override string ToString()=>$"{Name} ({Year}) — TVDB {Id}";}
public sealed class Tvdb(string key,string pin){
 static readonly HttpClient http=new(){Timeout=TimeSpan.FromSeconds(30)};
 string token="";
 const string Base="https://api4.thetvdb.com/v4/";
 async Task Login(CancellationToken ct){var body=new Dictionary<string,string>{{"apikey",key}};if(!string.IsNullOrWhiteSpace(pin))body["pin"]=pin;using var response=await http.PostAsJsonAsync(Base+"login",body,ct);response.EnsureSuccessStatusCode();using var doc=JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));token=Metadata.S(doc.RootElement.GetProperty("data"),"token");if(token=="")throw new IOException("TVDB did not return an authentication token.");}
 public async Task<JsonElement> Get(string route,CancellationToken ct){if(token=="")await Login(ct);for(int attempt=0;attempt<2;attempt++){using var req=new HttpRequestMessage(HttpMethod.Get,Base+route);req.Headers.Authorization=new AuthenticationHeaderValue("Bearer",token);using var response=await http.SendAsync(req,ct);if((int)response.StatusCode==401&&attempt==0){await Login(ct);continue;}response.EnsureSuccessStatusCode();using var doc=JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));return doc.RootElement.Clone();}throw new IOException("TVDB authentication failed.");}
 public async Task<List<TvIdentity>> Search(string name,CancellationToken ct){var j=await Get("search?type=series&query="+Uri.EscapeDataString(name),ct);var list=new List<TvIdentity>();foreach(var x in j.GetProperty("data").EnumerateArray()){var raw=Metadata.S(x,"tvdb_id");if(!int.TryParse(raw,out var id))id=Metadata.I(x,"tvdb_id");if(id<=0)continue;var title=Metadata.S(x,"name");var year=Metadata.Year(Metadata.S(x,"year"));if(year==0)year=Metadata.Year(Metadata.S(x,"first_air_time"));list.Add(new(id,title,year));}return list.DistinctBy(x=>x.Id).ToList();}
 public async Task<TvIdentity> Identity(int id,CancellationToken ct){var j=(await Get("series/"+id,ct)).GetProperty("data");return new(id,Metadata.S(j,"name"),Metadata.Year(Metadata.S(j,"firstAired")));}
 public async Task<List<(int Season,int Episode,string Name,string AirDate)>> Episodes(int id,string order,CancellationToken ct){if(order!="official"&&order!="dvd"&&order!="alternate")throw new IOException("Unsupported episode order.");var result=new List<(int,int,string,string)>();for(int page=0;page<500;page++){var j=await Get($"series/{id}/episodes/{order}?page={page}",ct);var data=j.GetProperty("data");foreach(var e in data.GetProperty("episodes").EnumerateArray())result.Add((Metadata.I(e,"seasonNumber"),Metadata.I(e,"number"),Metadata.S(e,"name"),Metadata.S(e,"aired")));if(!j.TryGetProperty("links",out var links)||!links.TryGetProperty("next",out var next)||next.ValueKind==JsonValueKind.Null||next.ValueKind==JsonValueKind.String&&string.IsNullOrWhiteSpace(next.GetString()))return result;}throw new IOException("TVDB pagination exceeded safe limit; no partial completeness calculated.");}
}
public record TvCheck(FranchiseSummary Summary,List<MissingRow> Missing);
public static class TvMatching{
 
 public static TvCheck Evaluate(string title,string scope,List<(int Season,int Episode,string Name,string AirDate)> expected,List<Media> local,bool specials,DateTime today){
 var released=expected.Where(e=>(specials?e.Season>=0:e.Season>0)&&e.Episode>0&&EpisodeCoverage.Released(e.AirDate,today)).DistinctBy(e=>(e.Season,e.Episode)).ToList();
 var coverage=local.Where(m=>m.Available).SelectMany(EpisodeCoverage.Numbers).ToHashSet();int owned=released.Count(e=>coverage.Contains((e.Season,e.Episode)));
 if(released.Count==0||local.Any(m=>m.Available&&EpisodeCoverage.Numbers(m).Count==0))return Review(title,scope,"No reliable episode checklist or unresolved local numbering.",owned);
 var missing=released.Where(e=>!coverage.Contains((e.Season,e.Episode))).Select(e=>new MissingRow(title,$"S{e.Season:00}E{e.Episode:00} — {e.Name}",Metadata.Year(e.AirDate),"Missing — Series")).ToList();
 return new(new(title,"Series",owned,released.Count,missing.Count,$"{100.0*owned/released.Count:0.0}%",scope),missing);
 }
 public static TvCheck Review(string title,string scope,string reason,int owned=0)=>new(new(title,"Series",owned,null,null,"Review",scope),[new(title,reason,0,"TV review required")]);
}

public record TvSnapshot(string Scope,string Order,string Mode,bool Specials,List<(int Season,int Episode,string Name,string AirDate)> Expected){
 public TvCheck Evaluate(string title,List<Media> local)=>TvMatching.Evaluate(title,Scope,Expected,local,Specials,DateTime.Today);
}
