using System.IO;

namespace DecentSilvia.Core.Tests
{
    public record FileData
    {
        public string? Name { get; set; }
        public string? FileName { get; set; }
        public string? Path { get; set; }
        public Stream? Stream { get; set; }
    }
}