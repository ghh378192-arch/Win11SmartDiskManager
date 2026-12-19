using System.Collections.Concurrent;
using System.Security.Cryptography;
using Win11SmartDiskManager.Models;
namespace Win11SmartDiskManager.Services;
public sealed class ScanService
{
    public async Task<List<FileRecord>> ScanAsync(IEnumerable<string> roots, IProgress<(string path,long count,long bytes)> progress, CancellationToken token)
    {
        return await Task.Run(() => {
            var results=new List<FileRecord>(); long count=0,bytes=0; var dirs=new Stack<string>(roots);
            while(dirs.Count>0){ token.ThrowIfCancellationRequested(); var dir=dirs.Pop();
                try { var di=new DirectoryInfo(dir); if((di.Attributes & FileAttributes.ReparsePoint)!=0) continue;
                    foreach(var sub in di.EnumerateDirectories()){ token.ThrowIfCancellationRequested(); try { if((sub.Attributes & FileAttributes.ReparsePoint)==0) dirs.Push(sub.FullName); } catch(UnauthorizedAccessException){} catch(IOException){} }
                    foreach(var fi in di.EnumerateFiles()){ token.ThrowIfCancellationRequested(); try { if((fi.Attributes & FileAttributes.ReparsePoint)!=0) continue; var r=new FileRecord{Path=fi.FullName,Name=fi.Name,Extension=fi.Extension,Size=fi.Length,Modified=fi.LastWriteTime}; ClassificationService.Apply(r); results.Add(r); count++; bytes+=fi.Length; if(count%250==0) progress.Report((fi.FullName,count,bytes)); } catch(UnauthorizedAccessException){} catch(IOException){} }
                } catch(UnauthorizedAccessException){} catch(IOException){} catch(System.Security.SecurityException){}
            }
            progress.Report(("扫描完成",count,bytes)); return results;
        },token);
    }
    public async Task<List<FileRecord>> FindDuplicatesAsync(List<FileRecord> files, IProgress<string>? progress, CancellationToken token)
    {
        return await Task.Run(()=>{
            var candidates=files.Where(x=>x.Size>0).GroupBy(x=>x.Size).Where(g=>g.Count()>1).SelectMany(g=>g).ToList();
            var groups=new Dictionary<string,List<FileRecord>>(); int done=0;
            foreach(var f in candidates){token.ThrowIfCancellationRequested(); try { using var s=File.OpenRead(f.Path); var hash=Convert.ToHexString(SHA256.HashData(s)); f.Sha256=hash; if(!groups.ContainsKey(hash))groups[hash]=new(); groups[hash].Add(f); } catch{} done++; if(done%50==0)progress?.Report($"正在校验重复候选文件：{done}/{candidates.Count}"); }
            return groups.Values.Where(g=>g.Count>1).SelectMany(g=>g).ToList();
        },token);
    }
}
