using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Win11SmartDiskManager.Models;
using Win11SmartDiskManager.Services;
namespace Win11SmartDiskManager;
public partial class MainWindow : Window
{
    readonly ObservableCollection<FileRecord> _visible=new(); readonly List<FileRecord> _all=new(); readonly ScanService _scanner=new(); readonly DatabaseService _db=new(); CancellationTokenSource? _cts;
    public MainWindow(){InitializeComponent();ResultsGrid.ItemsSource=_visible;LoadDrives();}
    void LoadDrives(){foreach(var d in DriveInfo.GetDrives().Where(d=>d.DriveType==DriveType.Fixed)){var cb=new CheckBox{Content=$"{d.Name}  ({(d.IsReady?FileRecord.FormatSize(d.TotalSize):"未就绪")})",IsChecked=d.IsReady,Margin=new Thickness(8,3,14,3),Tag=d.Name};DrivePanel.Children.Add(cb);}}
    List<string> SelectedRoots()=>DrivePanel.Children.OfType<CheckBox>().Where(c=>c.IsChecked==true).Select(c=>(string)c.Tag).ToList();
    async void Scan_Click(object sender,RoutedEventArgs e){var roots=SelectedRoots();if(roots.Count==0){MessageBox.Show("请至少选择一个磁盘。","提示");return;} _cts=new();ScanButton.IsEnabled=false;CancelButton.IsEnabled=true;ScanProgress.IsIndeterminate=true;_all.Clear();_visible.Clear();StatusText.Text="正在扫描…";var prog=new Progress<(string path,long count,long bytes)>(p=>{StatusText.Text=$"{p.count:N0} 个文件 · {FileRecord.FormatSize(p.bytes)} · {p.path}";});try{var list=await _scanner.ScanAsync(roots,prog,_cts.Token);_all.AddRange(list);await _db.SaveAsync(_all);ApplyFilter();var bytes=_all.Sum(x=>x.Size);SummaryText.Text=$"{_all.Count:N0} 个文件 · {FileRecord.FormatSize(bytes)}";StatusText.Text="扫描完成，结果已保存到本地数据库";}catch(OperationCanceledException){StatusText.Text="扫描已取消；已完成部分不会写入结果库";}catch(Exception ex){MessageBox.Show(ex.Message,"扫描错误");StatusText.Text="扫描失败";}finally{ScanProgress.IsIndeterminate=false;ScanButton.IsEnabled=true;CancelButton.IsEnabled=false;}}
    void Cancel_Click(object sender,RoutedEventArgs e)=>_cts?.Cancel();
    async void Duplicates_Click(object sender,RoutedEventArgs e){if(_all.Count==0){MessageBox.Show("请先完成扫描。","提示");return;}ScanButton.IsEnabled=false;StatusText.Text="正在计算重复文件哈希…";try{var dup=await _scanner.FindDuplicatesAsync(_all,new Progress<string>(s=>StatusText.Text=s),CancellationToken.None);_visible.Clear();foreach(var f in dup)_visible.Add(f);SummaryText.Text=$"发现 {dup.Count:N0} 个重复文件记录；仅列出，不会删除";StatusText.Text="重复分析完成";}finally{ScanButton.IsEnabled=true;}}
    void Filter_Changed(object sender,SelectionChangedEventArgs e){if(IsLoaded)ApplyFilter();}
    void ApplyFilter(){var selected=(CategoryFilter.SelectedItem as ComboBoxItem)?.Content?.ToString();_visible.Clear();foreach(var f in _all.Where(f=>selected=="全部分类"||string.IsNullOrEmpty(selected)||f.Category==selected).OrderByDescending(f=>f.Size))_visible.Add(f);}
    void Export_Click(object sender,RoutedEventArgs e){if(_all.Count==0){MessageBox.Show("没有可导出的扫描数据。","提示");return;}var dlg=new SaveFileDialog{Filter="CSV 文件 (*.csv)|*.csv",FileName=$"Win11磁盘扫描报告_{DateTime.Now:yyyyMMdd_HHmm}.csv"};if(dlg.ShowDialog()!=true)return;var sb=new StringBuilder();sb.AppendLine("文件名,分类,大小(Byte),修改时间,风险,建议,完整路径");foreach(var f in _all)sb.AppendLine(string.Join(",",new[]{f.Name,f.Category,f.Size.ToString(),f.Modified.ToString("O"),f.Risk,f.Recommendation,f.Path}.Select(EscapeCsv)));File.WriteAllText(dlg.FileName,"\uFEFF"+sb,Encoding.UTF8);MessageBox.Show("报告导出成功。","完成");}
    static string EscapeCsv(string s)=>"\""+s.Replace("\"","\"\"")+"\"";
}
