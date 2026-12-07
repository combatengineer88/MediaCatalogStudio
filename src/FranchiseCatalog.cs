using System.Text.Json;
namespace MediaCatalogStudio;

public record FranchiseTitle(string Title,int Year,int Id=0);
public record FranchiseDefinition(string Name,string Kind,List<FranchiseTitle> Titles,string Scope,int CollectionId=0);
public record FranchiseSummary(string Collection,string Kind,int Owned,int? Total,int? Missing,string Completeness,string Scope){public double Percent=>Total is >0?100.0*Owned/Total.Value:0;public string OwnershipLabel=>Total.HasValue?$"{Owned} / {Total} owned":$"{Owned} owned • total unknown";public string MissingLabel=>Missing is null?"Checklist unavailable":Missing==0?"Collection complete":$"{Missing} titles missing";}
public static class FranchiseCatalog {
    // Curated theatrical-film checklists. These are deliberately dated, not a claim
    // to include every spin-off, television series or future release.
    static List<FranchiseTitle> Titles(string text) => text.Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(line=>{
        var p=line.Trim().Split('|');return new FranchiseTitle(p[0],int.Parse(p[1]),p.Length>2?int.Parse(p[2]):0);
    }).ToList();
    static FranchiseDefinition D(string name,string kind,string list)=>new(name,kind,Titles(list),"Curated theatrical checklist (selected releases through Dec 2026)");
    public static readonly List<FranchiseDefinition> Curated=[
        D("Star Wars Collection","Franchise", """
Star Wars|1977|11
The Empire Strikes Back|1980|1891
Return of the Jedi|1983|1892
Star Wars: Episode I - The Phantom Menace|1999|1893
Star Wars: Episode II - Attack of the Clones|2002|1894
Star Wars: Episode III - Revenge of the Sith|2005|1895
Star Wars: The Clone Wars|2008|12180
Star Wars: The Force Awakens|2015|140607
Rogue One: A Star Wars Story|2016|330459
Star Wars: The Last Jedi|2017|181808
Solo: A Star Wars Story|2018|348350
Star Wars: The Rise of Skywalker|2019|181812
Star Wars: The Mandalorian and Grogu|2026
"""),
        D("Jurassic Park Collection","Franchise", """
Jurassic Park|1993|329
The Lost World: Jurassic Park|1997|330
Jurassic Park III|2001|331
Jurassic World|2015|135397
Jurassic World: Fallen Kingdom|2018|351286
Jurassic World Dominion|2022|507086
Jurassic World Rebirth|2025
"""),
        D("Marvel Cinematic Universe","Universe", """
Iron Man|2008|1726
The Incredible Hulk|2008|1724
Iron Man 2|2010|10138
Thor|2011|10195
Captain America: The First Avenger|2011|1771
The Avengers|2012|24428
Iron Man 3|2013|68721
Thor: The Dark World|2013|76338
Captain America: The Winter Soldier|2014|100402
Guardians of the Galaxy|2014|118340
Avengers: Age of Ultron|2015|99861
Ant-Man|2015|102899
Captain America: Civil War|2016|271110
Doctor Strange|2016|284052
Guardians of the Galaxy Vol. 2|2017|283995
Spider-Man: Homecoming|2017|315635
Thor: Ragnarok|2017|284053
Black Panther|2018|284054
Avengers: Infinity War|2018|299536
Ant-Man and the Wasp|2018|363088
Captain Marvel|2019|299537
Avengers: Endgame|2019|299534
Spider-Man: Far From Home|2019|429617
Black Widow|2021|497698
Shang-Chi and the Legend of the Ten Rings|2021|566525
Eternals|2021|524434
Spider-Man: No Way Home|2021|634649
Doctor Strange in the Multiverse of Madness|2022|453395
Thor: Love and Thunder|2022|616037
Black Panther: Wakanda Forever|2022|505642
Ant-Man and the Wasp: Quantumania|2023|640146
Guardians of the Galaxy Vol. 3|2023|447365
The Marvels|2023|609681
Deadpool & Wolverine|2024|533535
Captain America: Brave New World|2025|822119
Thunderbolts*|2025|986056
The Fantastic Four: First Steps|2025|617126
Spider-Man: Brand New Day|2026
"""),
        D("DC Extended Universe","Universe", """
Man of Steel|2013|49521
Batman v Superman: Dawn of Justice|2016|209112
Suicide Squad|2016|297761
Wonder Woman|2017|297762
Justice League|2017|141052
Aquaman|2018|297802
Shazam!|2019|287947
Birds of Prey (and the Fantabulous Emancipation of One Harley Quinn)|2020|495764
Wonder Woman 1984|2020|464052
The Suicide Squad|2021|436969
Black Adam|2022|436270
Shazam! Fury of the Gods|2023|594767
The Flash|2023|298618
Blue Beetle|2023|565770
Aquaman and the Lost Kingdom|2023|572802
"""),
        D("DC Universe (DCU)","Universe", """
Superman|2025|1061474
Supergirl|2026
"""),
        D("MonsterVerse","Universe", """
Godzilla|2014|124905
Kong: Skull Island|2017|293167
Godzilla: King of the Monsters|2019|373571
Godzilla vs. Kong|2021|399566
Godzilla x Kong: The New Empire|2024|823464
"""),
        D("The Conjuring Universe","Universe", """
The Conjuring|2013|138843
Annabelle|2014|250546
The Conjuring 2|2016|259693
Annabelle: Creation|2017|396422
The Nun|2018|439079
Annabelle Comes Home|2019|521029
The Conjuring: The Devil Made Me Do It|2021|423108
The Nun II|2023|968051
The Conjuring: Last Rites|2025|1038392
"""),
        D("X-Men Film Universe","Universe", """
X-Men|2000|36657
X2|2003|36658
X-Men: The Last Stand|2006|36668
X-Men Origins: Wolverine|2009|2080
X-Men: First Class|2011|49538
The Wolverine|2013|76170
X-Men: Days of Future Past|2014|127585
Deadpool|2016|293660
X-Men: Apocalypse|2016|246655
Logan|2017|263115
Deadpool 2|2018|383498
Dark Phoenix|2019|320288
The New Mutants|2020|340102
""")
    ];
    static string TitleKey(string s)=>Metadata.Norm(s) switch {"themandalorianandgrogu"=>"starwarsthemandalorianandgrogu","mandalorianandgrogu"=>"starwarsthemandalorianandgrogu","jurassicpark2"=>"thelostworldjurassicpark","jurassicpark3"=>"jurassicparkiii","godzilla2kingofthemonsters"=>"godzillakingofthemonsters","godzillaandkongthenewempire"=>"godzillaxkongthenewempire","theconjuring4lastrites"=>"theconjuringlastrites","theconjuring3thedevilmademedoit"=>"theconjuringthedevilmademedoit","thenun2"=>"thenunii","conjuring"=>"theconjuring","conjuring2"=>"theconjuring2",var n=>n};
public static bool Matches(Media m,FranchiseTitle t)=>m.Type=="Movie"&&((m.TmdbId>0&&t.Id>0)?m.TmdbId==t.Id:(m.Year>0&&m.Year==t.Year&&TitleKey(m.Title)==TitleKey(t.Title)));
    public static string Key(Media m)=>m.TmdbId>0?"id:"+m.TmdbId:"title:"+Metadata.Norm(m.Title)+":"+m.Year;
    public static string Canonical(string s){
        var n=Metadata.Norm(s);
        if(n is "jurassicparkcollection" or "jurassicworldcollection" or "jurassicpark" or "jurassicworld")return "Jurassic Park Collection";
        return n is "starwarscollection" or "starwarsanthology" or "starwarsanthologycollection" or "starwarssagacollection" or "starwars"?"Star Wars Collection":s.Trim();
    }
    public static string Name(Media m){
        if(m.Type!="Movie")return "";
        var curated=Curated.FirstOrDefault(d=>d.Kind=="Franchise"&&d.Titles.Any(t=>Matches(m,t)));if(curated!=null)return curated.Name;
        return Canonical(m.Collection);
    }
    static List<FranchiseTitle> MergeTitles(IEnumerable<FranchiseTitle> input){
        List<FranchiseTitle> result=[];
        foreach(var t in input.OrderByDescending(t=>t.Id>0)){
            if(!result.Any(r=>(r.Id>0&&t.Id>0?r.Id==t.Id:r.Year==t.Year&&TitleKey(r.Title)==TitleKey(t.Title))))result.Add(t);
        }
        return result;
    }
    public static List<FranchiseDefinition> Definitions(IEnumerable<Media> input,IEnumerable<FranchiseDefinition> online){
        var rows=input.Where(m=>m.Type=="Movie"&&m.Available).ToList();
        var defs=online.Concat(Curated).GroupBy(d=>(d.Kind,Canonical(d.Name))).Select(g=>new FranchiseDefinition(g.Key.Item2,g.Key.Kind,MergeTitles(g.SelectMany(x=>x.Titles)),string.Join("; ",g.Select(x=>x.Scope).Distinct()),g.Select(x=>x.CollectionId).FirstOrDefault(id=>id>0))).ToList();
        return defs.Where(d=>d.Kind=="Universe"||rows.Any(m=>d.Titles.Any(t=>Matches(m,t))||(d.Kind=="Franchise"&&Name(m).Equals(d.Name,StringComparison.OrdinalIgnoreCase)))).ToList();
    }
    public static IEnumerable<string> Groups(Media m,IReadOnlyList<FranchiseDefinition> defs,IReadOnlySet<string> visible){
        if(m.Type!="Movie")yield break;
        var name=Name(m);
        if(name!=""&&visible.Contains(name))yield return "Franchise: "+name;
        foreach(var d in defs){
            if(d.Kind=="Franchise"&&!visible.Contains(d.Name))continue;
            if(d.Titles.Any(t=>Matches(m,t))&&!(d.Kind=="Franchise"&&d.Name.Equals(name,StringComparison.OrdinalIgnoreCase)))yield return d.Kind+": "+d.Name;
        }
    }
    public static HashSet<string> Visible(IEnumerable<Media> input,IReadOnlyList<FranchiseDefinition> defs){
        var rows=input.Where(m=>m.Available&&m.Type=="Movie").ToList();
        var names=rows.Where(m=>Name(m)!="").GroupBy(Name,StringComparer.OrdinalIgnoreCase).Where(g=>g.Select(Key).Distinct().Count()>1).Select(g=>g.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach(var d in defs.Where(d=>d.Kind=="Franchise"&&d.Titles.Count>1))names.Add(d.Name);
        return names;
    }
    public static List<FranchiseSummary> Summaries(IEnumerable<Media> input,IReadOnlyList<FranchiseDefinition> defs,IReadOnlySet<string> visible){
        var rows=input.Where(m=>m.Available&&m.Type=="Movie").ToList();
        var result=new List<FranchiseSummary>();
        foreach(var d in defs.Where(d=>d.Kind=="Universe"||visible.Contains(d.Name))){
            int owned=d.Titles.Count(t=>rows.Any(m=>Matches(m,t)));
            // Unmatched manual assignments cannot prove ownership of a specific title.
            result.Add(new(d.Name,d.Kind,owned,d.Titles.Count,d.Titles.Count-owned,d.Titles.Count==0?"Unknown":$"{100.0*owned/d.Titles.Count:0.0}%",d.Scope));
        }
        foreach(var name in visible.Where(n=>!result.Any(r=>r.Kind=="Franchise"&&r.Collection.Equals(n,StringComparison.OrdinalIgnoreCase)))){
            int owned=rows.Where(m=>Name(m).Equals(name,StringComparison.OrdinalIgnoreCase)).Select(Key).Distinct().Count();
            result.Add(new(name,"Franchise",owned,null,null,"Unknown","No verified checklist; refresh online"));
        }
        return result.OrderBy(r=>r.Kind).ThenBy(r=>r.Collection).ToList();
    }
    public static List<MissingRow> Missing(IEnumerable<Media> input,IReadOnlyList<FranchiseDefinition> defs,IReadOnlySet<string> visible){
        var rows=input.Where(m=>m.Available&&m.Type=="Movie").ToList();
        return defs.Where(d=>d.Kind=="Universe"||visible.Contains(d.Name)).SelectMany(d=>d.Titles.Where(t=>!rows.Any(m=>Matches(m,t))).Select(t=>new MissingRow(d.Name,t.Title,t.Year,"Missing — "+d.Kind))).OrderBy(r=>r.Collection).ThenBy(r=>r.Year).ThenBy(r=>r.Title).ToList();
    }
    public static async Task<int> RecoverCollectionIds(IEnumerable<Media> input,Metadata api,CancellationToken ct,Action<Media>? saved=null){
 var rows=input.Where(m=>m.Available&&m.Type=="Movie").ToList();int changed=0;
 foreach(var group in rows.Where(m=>m.CollectionId==0&&!string.IsNullOrWhiteSpace(Name(m))).GroupBy(Name,StringComparer.OrdinalIgnoreCase)){
 ct.ThrowIfCancellationRequested();var known=rows.Where(m=>Name(m).Equals(group.Key,StringComparison.OrdinalIgnoreCase)&&m.CollectionId>0).Select(m=>m.CollectionId).Distinct().ToList();
 foreach(var query in group.Key=="Jurassic Park Collection"?new[]{"Jurassic Park","Jurassic World"}:new[]{group.Key}){
 var j=await api.Get("search/collection?query="+Uri.EscapeDataString(query),ct);known.AddRange(j.GetProperty("results").EnumerateArray().Where(x=>Canonical(Metadata.S(x,"name")).Equals(group.Key,StringComparison.OrdinalIgnoreCase)).Select(x=>Metadata.I(x,"id")).Where(id=>id>0));}
 var candidates=new List<(int CollectionId,FranchiseTitle Title)>();
 foreach(var id in known.Distinct()){var detail=await api.Get($"collection/{id}",ct);if(!Canonical(Metadata.S(detail,"name")).Equals(group.Key,StringComparison.OrdinalIgnoreCase))continue;foreach(var t in detail.GetProperty("parts").EnumerateArray())candidates.Add((id,new(Metadata.S(t,"title"),Metadata.Year(Metadata.S(t,"release_date")),Metadata.I(t,"id"))));}
 foreach(var m in group){var matches=candidates.Where(t=>Matches(m,t.Title)).Distinct().ToList();if(matches.Count!=1)continue;m.CollectionId=matches[0].CollectionId;if(m.Collection=="")m.Collection=group.Key;if(m.TmdbId==0)m.TmdbId=matches[0].Title.Id;changed++;saved?.Invoke(m);}
 }return changed;}
    public static async Task<List<FranchiseDefinition>> RefreshOnline(IEnumerable<Media> input,Metadata api,CancellationToken ct){
        var rows=input.Where(m=>m.Available&&m.Type=="Movie"&&m.CollectionId>0).ToList();
        var ids=rows.Select(m=>m.CollectionId).Distinct().ToList();
        var result=new List<FranchiseDefinition>();
        foreach(var id in ids){
            ct.ThrowIfCancellationRequested();
            var j=await api.Get($"collection/{id}",ct);
            var name=Canonical(Metadata.S(j,"name"));if(name=="")name=Name(rows.First(m=>m.CollectionId==id));
            var titles=new List<FranchiseTitle>();
            foreach(var t in j.GetProperty("parts").EnumerateArray()){
                var date=Metadata.S(t,"release_date");
                if(!DateTime.TryParseExact(date,"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out var released)||released.Date>DateTime.Today)continue;
                int key=Metadata.I(t,"id");if(key>0)titles.Add(new(Metadata.S(t,"title"),released.Year,key));
            }
            if(name!=""&&titles.Count>0)result.Add(new(name,"Franchise",titles,"TMDB released films — "+DateTime.Today.ToString("yyyy-MM-dd"),id));
        }
        return result;
    }
}
