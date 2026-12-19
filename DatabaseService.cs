using Microsoft.Data.Sqlite;
using Win11SmartDiskManager.Models;
namespace Win11SmartDiskManager.Services;
public sealed class DatabaseService
{
    readonly string _connection;
    public DatabaseService(){var dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Win11SmartDiskManager");Directory.CreateDirectory(dir);_connection=$"Data Source={Path.Combine(dir,"catalog.db")}";}
    public async Task SaveAsync(IEnumerable<FileRecord> files){await using var c=new SqliteConnection(_connection);await c.OpenAsync();using var tx=c.BeginTransaction();var cmd=c.CreateCommand();cmd.Transaction=tx;cmd.CommandText="CREATE TABLE IF NOT EXISTS Files(Path TEXT PRIMARY KEY,Name TEXT,Extension TEXT,Size INTEGER,Modified TEXT,Category TEXT,Risk TEXT,Recommendation TEXT); DELETE FROM Files;";await cmd.ExecuteNonQueryAsync();foreach(var f in files){cmd.CommandText="INSERT OR REPLACE INTO Files VALUES($p,$n,$e,$s,$m,$c,$r,$a)";cmd.Parameters.Clear();cmd.Parameters.AddWithValue("$p",f.Path);cmd.Parameters.AddWithValue("$n",f.Name);cmd.Parameters.AddWithValue("$e",f.Extension);cmd.Parameters.AddWithValue("$s",f.Size);cmd.Parameters.AddWithValue("$m",f.Modified.ToString("O"));cmd.Parameters.AddWithValue("$c",f.Category);cmd.Parameters.AddWithValue("$r",f.Risk);cmd.Parameters.AddWithValue("$a",f.Recommendation);await cmd.ExecuteNonQueryAsync();}await tx.CommitAsync();}
}
