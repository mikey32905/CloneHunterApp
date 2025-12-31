using System.Collections.ObjectModel;

namespace CloneHunter.Models
{
    public class DuplicateGroup
    {
        public string? Header { get; set; }
        public ObservableCollection<FileItem> Files { get; set; } = new ObservableCollection<FileItem>();
    }
}
