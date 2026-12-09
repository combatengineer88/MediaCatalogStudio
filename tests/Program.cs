using MediaCatalogStudio;
static void Assert(bool condition,string message){if(!condition)throw new Exception(message);Console.WriteLine("PASS: "+message);}
Media M(string title,int year,int id,string collection="",bool available=true)=>new(){Title=title,Year=year,TmdbId=id,Collection=collection,Type="Movie",Available=available,Path=Guid.NewGuid().ToString()};
var rows=new List<Media>{M("Star Wars",1977,11,"Star Wars Collection"),M("Rogue One: A Star Wars Story",2016,330459,"Star Wars Anthology"),M("Star Wars",1977,11,"Star Wars Collection"),M("Iron Man",2008,1726),M("Example",2001,999999,"Example Collection"),M("Second Example",2002,999998,"Example Two Collection"),M("Missing sequel",2004,999996,"Example Two Collection",false)};
var online=new List<FranchiseDefinition>{new("Example Collection","Franchise",[new("Example",2001,999999)],"Test"),new("Example Two Collection","Franchise",[new("Second Example",2002,999998),new("Missing sequel",2004,999996)],"Test")};
var defs=FranchiseCatalog.Definitions(rows,online);var visible=FranchiseCatalog.Visible(rows,defs);var summaries=FranchiseCatalog.Summaries(rows,defs,visible);var missing=FranchiseCatalog.Missing(rows,defs,visible);
Assert(!visible.Contains("Example Collection"),"Verified singleton suppressed");
Assert(visible.Contains("Example Two Collection"),"One owned title in real franchise retained");
Assert(!visible.Contains("Star Wars Anthology"),"Anthology alias merged");
Assert(summaries.Single(s=>s.Collection=="Star Wars Collection").Owned==2,"Duplicate copies do not inflate ownership");
Assert(summaries.Single(s=>s.Collection=="Example Two Collection").Missing==1,"Unavailable file is missing");
Assert(missing.Any(m=>m.Title=="Missing sequel"),"Missing title identified");
Assert(FranchiseCatalog.Groups(rows[3],defs,visible).Contains("Universe: Marvel Cinematic Universe"),"Universe membership");
var text=TextCatalog.Render(rows,online);
Assert(text.IndexOf("MOVIE FRANCHISES")<text.IndexOf("STANDALONE MOVIES"),"Export franchises first");
Assert(!text.Contains("STAR WARS ANTHOLOGY"),"Export uses canonical franchise names");
Console.WriteLine("Collection regression checks completed.");
Assert(summaries.Any(s=>s.Collection=="MonsterVerse"&&s.Owned==0),"MonsterVerse visible with zero owned");Assert(summaries.Any(s=>s.Collection=="The Conjuring Universe"&&s.Owned==0),"Conjuring visible with zero owned");Assert(FranchiseCatalog.Matches(M("The Nun 2",2023,0),new("The Nun II",2023,968051)),"Nun title alias");Assert(!FranchiseCatalog.Matches(M("Godzilla",1998,0),new("Godzilla",2014,124905)),"Remake excluded");
var tv=new List<Media>{
 new(){Type="TV",Title="Example TV",TmdbId=99,Path=@"C:\TV\Example TV S01E01.mkv",Season=-1,Episode=-1},
 new(){Type="TV",Title="Example TV",TmdbId=99,Path=@"C:\TV\Example TV S01E02E03.mkv",Season=1,Episode=2},
 new(){Type="TV",Title="Example TV",TmdbId=99,Path=@"C:\TV\Example TV 1x04.mkv",Season=-1,Episode=-1},
 new(){Type="TV",Title="Example TV",TmdbId=99,Path=@"C:\TV\Example TV S01E05.mkv",Available=false}
};
var today=new DateTime(2026,12,5);
var expected=Enumerable.Range(1,6).Select(i=>(1,i,"Episode "+i,i==6?"2027-01-01":"2020-01-01")).Append((0,1,"Special","2020-01-01"));
var missingTv=EpisodeCoverage.Compare("Example TV",expected,tv,today);
Assert(missingTv.Count==1&&missingTv[0].Title.StartsWith("S01E05"),"Filename recovery, combined episodes, unavailable files, future episodes and specials");
tv.Add(new(){Type="TV",Title="Example TV",Path=@"C:\TV\unknown.mkv",Season=-1,Episode=-1});
Assert(EpisodeCoverage.Compare("Example TV",expected,tv,today).Single().Status=="TV review required","Unknown local numbering does not falsely mark episodes missing");
Assert(EpisodeCoverage.Numbers(new Media{Path=@"C:\TV\Show S01E01-E03.mkv"}).Count==3,"Episode range");
Assert(EpisodeCoverage.Numbers(new Media{Path=@"C:\TV\Show S01E01.mkv",Locked=true,Season=2,Episode=4}).SetEquals(new[]{(2,4)}),"Locked correction respected");

Assert(EpisodeCoverage.Numbers(new Media{Path=@"C:\TV\Show S01E01E03.mkv"}).SetEquals(new[]{(1,1),(1,3)}),"Explicit nonconsecutive episodes");
Assert(EpisodeCoverage.Numbers(new Media{Path=@"C:\TV\Show S01E01-03.mkv"}).SetEquals(new[]{(1,1),(1,2),(1,3)}),"Numeric episode range");
Assert(EpisodeCoverage.Numbers(new Media{Path=@"C:\TV\Show S01E01-E03.mkv"}).SetEquals(new[]{(1,1),(1,2),(1,3)}),"Hyphenated E range includes intermediate episode");

var check=TvMatching.Evaluate("Example TV","TVDB",expected.ToList(),tv.Take(4).ToList(),false,today);
Assert(check.Summary.Total==5&&check.Summary.Owned==4&&check.Summary.Missing==1,"TV completeness uses unique released episodes");
Assert(TvMatching.Evaluate("Example TV","TVDB",expected.ToList(),tv,true,today).Summary.Total==null,"Unknown numbering suppresses percentage");

var aliases=new List<Media>{new(){Type="TV",Title="Show",TvdbId=123,Path="a",Season=1,Episode=1},new(){Type="TV",Title="Show (2020)",TvdbId=123,Path="b",Season=1,Episode=2},new(){Type="TV",Title="Show",TvdbId=456,Path="c",Season=1,Episode=1},new(){Type="TV",Title="Show",Path="d",Season=1,Episode=3},new(){Type="TV",Title="Other alias",TvdbId=123,TmdbId=77,Path="e",Season=1,Episode=3},new(){Type="TV",Title="Another alias",TmdbId=77,Path="f",Season=1,Episode=4}};
var combined=SeriesGrouping.Build(aliases);
Assert(combined.Single(g=>g.Key=="tvdb:123").Count()==4,"Same TVDB ID and unambiguous TMDB crosswalk combine aliases");
Assert(combined.Single(g=>g.Key=="tvdb:456").Count()==1,"Different TVDB IDs remain separate");
Assert(combined.Any(g=>g.Key.StartsWith("title:")&&g.Any(m=>m.Path=="d")),"Ambiguous unidentified title stays separate");
Assert(SeriesGrouping.Labels(combined).Values.Distinct(StringComparer.OrdinalIgnoreCase).Count()==combined.Count,"Distinct collection labels");

foreach(var pattern in new[]{"S03E01 - E02","S03E01-E02","S03E01- E02","S03E01 -E02","S03E01 – E02","S03E01 — E02","S03E01E02","S03E01-02"}){
 var file=new Media{Path=@"C:\TV\Show "+pattern+".mkv",Type="TV",Season=3,Episode=1};
 Assert(EpisodeCoverage.Numbers(file).SetEquals(new[]{(3,1),(3,2)}),"Combined filename: "+pattern);
 file.Locked=true;
 Assert(EpisodeCoverage.Numbers(file).SetEquals(new[]{(3,1),(3,2)}),"Locked combined filename: "+pattern);
 var result=TvMatching.Evaluate("Show","TVDB",new(){(3,1,"One","2020-01-01"),(3,2,"Two","2020-01-01")},new(){file},false,today);
 Assert(result.Summary.Owned==2&&result.Summary.Missing==0,"Completeness counts both episodes: "+pattern);
}
Assert(EpisodeCoverage.Numbers(new Media{Path=@"C:\TV\Show S03E01 - 123.mkv"}).SetEquals(new[]{(3,1)}),"Spaced numeric title is not treated as a range");
Assert(EpisodeCoverage.Numbers(new Media{Path=@"C:\TV\Show S03E01-E02.mkv",Locked=true,Season=4,Episode=5}).SetEquals(new[]{(4,5)}),"Conflicting locked correction remains authoritative");

var rose=new List<Media>();
for(int i=1;i<=3;i++)rose.Add(new(){Type="TV",Title="Rose Red",TvdbId=123,Season=1,Episode=i,Path=@"I:\Shows\Rose Red\Rose Red - Stephen King 3-Part Mini-Series\"+$"{i:00} Rose Red - S01E{i:00} Stephen King Mini-Series 2002 Eng Ita Multi-Subs [H264-mp4].mp4"});
var roseExpected=Enumerable.Range(1,3).Select(i=>(1,i,"Part "+i,"2002-01-01")).ToList();
var roseSnapshot=new TvSnapshot("TheTVDB • official","official","Automatic",false,roseExpected);
Assert(roseSnapshot.Evaluate("Rose Red",rose.Take(1).ToList()).Summary.Owned==1,"Initial checklist with one local episode");
var roseCheck=roseSnapshot.Evaluate("Rose Red",rose);
Assert(roseCheck.Summary.Owned==3&&roseCheck.Summary.Missing==0&&roseCheck.Missing.Count==0,"Rose Red screenshot filename regression and refreshed inventory");

var jurassic=new List<Media>{M("Jurassic Park",1993,0,"Jurassic Park Collection"),M("The Lost World: Jurassic Park",1997,0,"Jurassic Park Collection"),M("Jurassic Park III",2001,0,"Jurassic Park Collection"),M("Jurassic World",2015,0,"Jurassic Park Collection"),M("Jurassic World Rebirth",2025,0,"Jurassic Park Collection")};
var jd=FranchiseCatalog.Definitions(jurassic,[]);var jv=FranchiseCatalog.Visible(jurassic,jd);
var js=FranchiseCatalog.Summaries(jurassic,jd,jv).Single(s=>s.Collection=="Jurassic Park Collection");
Assert(js.Owned==5&&js.Total==7&&js.Missing==2,"Jurassic franchise works without stored collection IDs");
Assert(FranchiseCatalog.Matches(M("The Mandalorian and Grogu",2026,0),new("Star Wars: The Mandalorian and Grogu",2026)),"Mandalorian title alias");
Assert(!FranchiseCatalog.Matches(M("Jurassic Park",1993,999),new("Jurassic Park",1993,329)),"Conflicting known movie IDs not matched by title");

var cacheDir=System.IO.Path.Combine(System.IO.Path.GetTempPath(),Guid.NewGuid().ToString("N"));
try{
 var cacheFile=System.IO.Path.Combine(cacheDir,"tv-checklists.json");
 var saved=new Dictionary<string,CachedTvChecklist>{{"tvdb:123",CachedTvChecklist.From(roseSnapshot,rose)}};
 TvChecklistCache.Save(cacheFile,saved);var restored=TvChecklistCache.Load(cacheFile)["tvdb:123"];
 Assert(restored.Episodes.Count==3&&restored.Episodes[2].Episode==3&&restored.Episodes[2].Name=="Part 3","TV checklist round trip preserves episode numbers and names");
 Assert(restored.Compatible(rose,"Automatic",false),"Saved checklist compatible after restart");
 Assert(restored.Snapshot().Evaluate("Rose Red",rose).Summary.Owned==3,"Restart recomputes full series ownership");
 Assert(restored.Snapshot().Evaluate("Rose Red",rose.Take(1).ToList()).Summary.Missing==2,"Restart uses current local inventory");
 Assert(!restored.Compatible(rose,"TMDB",false)&&!restored.Compatible(rose,"Automatic",true),"Provider and specials changes invalidate checklist");
 rose[0].TvOrder="dvd";Assert(!restored.Compatible(rose,"Automatic",false),"Episode order change invalidates checklist");rose[0].TvOrder="official";
 rose[0].TvdbId=999;Assert(!restored.Compatible(rose,"Automatic",false),"Changed series identity invalidates checklist");
}finally{if(System.IO.Directory.Exists(cacheDir))System.IO.Directory.Delete(cacheDir,true);}

foreach(var entry in new[]{"1,2","1-2","2,1,2","1 – 2"})Assert(EpisodeCoverage.TryParseManual(entry,out var list)&&list.SequenceEqual(new[]{1,2}),"Manual episode list: "+entry);
Assert(EpisodeCoverage.TryParseManual("1-3,5",out var mixed)&&mixed.SequenceEqual(new[]{1,2,3,5}),"Mixed range and list");
foreach(var invalid in new[]{"0","2-1","1,,2","1-","-2","1-9999","a"})Assert(!EpisodeCoverage.TryParseManual(invalid,out _),"Invalid episode input: "+invalid);
Assert(EpisodeCoverage.TryParseManual("-1",out var auto)&&auto.Length==0,"Automatic episode detection sentinel");
var joinedA=new Media{Type="TV",Title="Les Misérables",Year=2000,TmdbId=43512,Season=1,Episode=1,EpisodeList="1,2",Locked=true,Path=@"I:\Shows\Les miserables\Les Miserables S01E01.avi"};
var joinedB=new Media{Type="TV",Title="Les Misérables",Year=2000,TmdbId=43512,Season=1,Episode=3,EpisodeList="3,4",Locked=true,Path=@"I:\Shows\Les miserables\Les Miserables S01E03.avi"};
var joinedExpected=Enumerable.Range(1,4).Select(i=>(1,i,"Part "+i,"2000-01-01")).ToList();
var reloaded=System.Text.Json.JsonSerializer.Deserialize<Media>(System.Text.Json.JsonSerializer.Serialize(joinedA))!;
Assert(reloaded.EpisodeList=="1,2"&&EpisodeCoverage.Numbers(reloaded).SetEquals(new[]{(1,1),(1,2)}),"Manual coverage survives persistence");
var joinedCheck=TvMatching.Evaluate("Les Misérables","TV",joinedExpected,new(){reloaded,joinedB},false,today);
Assert(joinedCheck.Summary.Owned==4&&joinedCheck.Summary.Missing==0,"Two joined files count four episodes");
Assert(TvMatching.Evaluate("Les Misérables","TV",joinedExpected,new(){reloaded,joinedB,new Media{Type="TV",Season=1,Episode=2,Path="duplicate.avi"}},false,today).Summary.Owned==4,"Overlap does not double count");
var joinedText=TextCatalog.Render(new[]{reloaded,joinedB});
Assert(joinedText.Contains("S01E01")&&joinedText.Contains("S01E02")&&joinedText.Contains("S01E03")&&joinedText.Contains("S01E04"),"Text export includes all covered episodes");
joinedA.Path=@"I:\Shows\Les miserables\Les Miserables S01E01-E02.avi";joinedA.EpisodeList="1";
Assert(EpisodeCoverage.Numbers(joinedA).SetEquals(new[]{(1,1)}),"Explicit single episode overrides filename range");
joinedA.EpisodeList="";Assert(EpisodeCoverage.Numbers(joinedA).SetEquals(new[]{(1,1),(1,2)}),"Clearing manual coverage restores filename range");

var maintenanceRoot=System.IO.Path.Combine(System.IO.Path.GetTempPath(),Guid.NewGuid().ToString("N"));
try{
 System.IO.Directory.CreateDirectory(maintenanceRoot);
 var present=System.IO.Path.Combine(maintenanceRoot,"present.mkv");System.IO.File.WriteAllText(present,"test");
 Assert(!CatalogMaintenance.ConfirmMissing(maintenanceRoot,present),"Existing file retained");
 Assert(CatalogMaintenance.ConfirmMissing(maintenanceRoot,System.IO.Path.Combine(maintenanceRoot,"deleted.mkv")),"Deleted file confirmed");
 Assert(CatalogMaintenance.ConfirmMissing(maintenanceRoot,System.IO.Path.Combine(maintenanceRoot,"removed folder","episode.mkv")),"Deleted subfolder confirmed");
 Assert(!CatalogMaintenance.ConfirmMissing(System.IO.Path.Combine(maintenanceRoot,"offline"),System.IO.Path.Combine(maintenanceRoot,"offline","file.mkv")),"Offline root retained");
 Assert(!CatalogMaintenance.ConfirmMissing(maintenanceRoot,System.IO.Path.Combine(maintenanceRoot,"..","outside.mkv")),"Outside source retained");
 var unlocked=new Media{Locked=true,Title="Example",EpisodeList="1,2"};CatalogMaintenance.Unlock(unlocked);Assert(!unlocked.Locked&&unlocked.Status=="Review required"&&unlocked.EpisodeList=="1,2","Unlock preserves explicit episode coverage");
 var oldDb=Store.Db;try{Store.Db=System.IO.Path.Combine(maintenanceRoot,"test.sqlite");Store.Save(new[]{new Media{Path=present},new Media{Path="obsolete"}});Store.Delete(new[]{"obsolete"});Assert(Store.Load().Count==1&&Store.Load()[0].Path==present&&System.IO.File.Exists(present),"Catalog delete persists without touching media");}finally{Store.Db=oldDb;}
}finally{System.IO.Directory.Delete(maintenanceRoot,true);}
