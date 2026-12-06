using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Linq;
namespace MediaCatalogStudio;
public static class EpisodeCoverage {
 public static HashSet<(int Season,int Episode)> Numbers(Media m){
 var result=new HashSet<(int Season,int Episode)>();
 // Matching locked metadata preserves combined coverage; conflicting corrections win.
 
 var stem=Path.GetFileNameWithoutExtension(m.Path);
 var matches=Regex.Matches(stem,@"(?i)(?<![A-Za-z0-9])S(?<s>\d{1,2})[ ._-]*E(?<e>\d{1,3})(?!\d)(?<tail>(?:[ ._]*E\d{1,3}(?!\d))*)(?:\s*[-–—]\s*[Ee]\s*(?<end>\d{1,3})(?!\d|[A-Za-z])|-(?<end>\d{1,3})(?!\d|[A-Za-z]))?");
 foreach(Match x in matches){int s=int.Parse(x.Groups["s"].Value),e=int.Parse(x.Groups["e"].Value);result.Add((s,e));foreach(Match t in Regex.Matches(x.Groups["tail"].Value,@"\d+"))result.Add((s,int.Parse(t.Value)));if(x.Groups["end"].Success&&int.TryParse(x.Groups["end"].Value,out var end)&&end>=e&&end-e<=30)for(int i=e;i<=end;i++)result.Add((s,i));}
 foreach(Match x in Regex.Matches(stem,@"(?i)(?<![A-Za-z0-9])(?<s>\d{1,2})x(?<e>\d{1,3})(?!\d|[A-Za-z])"))result.Add((int.Parse(x.Groups["s"].Value),int.Parse(x.Groups["e"].Value)));
 if(m.Locked&&m.Season>=0&&m.Episode>0){if(!result.Contains((m.Season,m.Episode))){result.Clear();result.Add((m.Season,m.Episode));}return result;}
 try{var path=Path.ChangeExtension(m.Path,".nfo");if(File.Exists(path)){var root=XDocument.Load(path).Root;if(root?.Name.LocalName=="episodedetails"&&int.TryParse(root.Element("season")?.Value,out var s)&&int.TryParse(root.Element("episode")?.Value,out var e)&&s>=0&&e>0){if(result.Count==0||result.Contains((s,e)))result.Add((s,e));else if(m.Season>=0&&m.Episode>0&&result.Contains((m.Season,m.Episode))){/* Stored numbering and filename agree; ignore conflicting sidecar. */}else return [];}}}catch{}
 if(result.Count==0&&m.Season>=0&&m.Episode>0)result.Add((m.Season,m.Episode));
 return result;
 }
 public static bool SameSeries(Media m,int id,string title,int year,IReadOnlySet<int> knownIds){
 if(m.TmdbId>0)return m.TmdbId==id;
 return knownIds.Count==1&&knownIds.Contains(id)&&Metadata.Norm(m.Title)==Metadata.Norm(title)&&(m.Year==0||year==0||m.Year==year);
 }
 public static bool Released(string date,DateTime today)=>DateTime.TryParseExact(date,"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out var parsed)&&parsed.Date<=today.Date;
 public static List<MissingRow> Compare(string title,IEnumerable<(int Season,int Episode,string Name,string AirDate)> expected,IEnumerable<Media> local,DateTime today){
 var coverage=new HashSet<(int,int)>();int uncertain=0;
 foreach(var m in local.Where(x=>x.Available)){var numbers=Numbers(m);if(numbers.Count==0)uncertain++;coverage.UnionWith(numbers);}
 var missing=new List<MissingRow>();
 if(uncertain>0){missing.Add(new(title,$"{uncertain} local file(s) have unresolved episode numbers — check metadata before comparing",0,"TV review required"));return missing;}
 foreach(var ep in expected.Where(e=>e.Season>0&&e.Episode>0&&Released(e.AirDate,today)).DistinctBy(e=>(e.Season,e.Episode))){
 if(!coverage.Contains((ep.Season,ep.Episode)))missing.Add(new(title,$"S{ep.Season:00}E{ep.Episode:00} — {ep.Name}",Metadata.Year(ep.AirDate),"Not cataloged"));
 }
 return missing;
 }
}
