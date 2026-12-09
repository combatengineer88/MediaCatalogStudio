using System.IO;
namespace MediaCatalogStudio;
public static class CatalogMaintenance {
 // Require positive directory-listing evidence of absence, never just File.Exists(false).
 public static bool ConfirmMissing(string root,string file){
  try{
   root=Path.GetFullPath(root);file=Path.GetFullPath(file);
   var rel=Path.GetRelativePath(root,file);
   if(Path.IsPathRooted(rel)||rel==".."||rel.StartsWith(".."+Path.DirectorySeparatorChar,StringComparison.Ordinal)||rel==".")return false;
   if(!Directory.Exists(root)||(File.GetAttributes(root)&FileAttributes.ReparsePoint)!=0)return false;
   var parts=rel.Split(Path.DirectorySeparatorChar,StringSplitOptions.RemoveEmptyEntries);
   var current=root;
   for(int i=0;i<parts.Length;i++){
    var entries=Directory.EnumerateFileSystemEntries(current).ToArray();
    var match=entries.FirstOrDefault(e=>string.Equals(Path.GetFileName(e),parts[i],StringComparison.OrdinalIgnoreCase));
    if(match==null)return Directory.Exists(root)&&Directory.Exists(current);
    if(i==parts.Length-1)return false;
    var attributes=File.GetAttributes(match);
    if((attributes&FileAttributes.ReparsePoint)!=0||(attributes&FileAttributes.Directory)==0)return false;
    current=match;
   }
  }catch(IOException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}catch(System.Security.SecurityException){}
  return false;
 }
 public static bool ConfirmMissing(IEnumerable<string> roots,string file)=>roots.Any(root=>ConfirmMissing(root,file));
 public static void Unlock(Media m){m.Locked=false;m.Status="Review required";}
}
