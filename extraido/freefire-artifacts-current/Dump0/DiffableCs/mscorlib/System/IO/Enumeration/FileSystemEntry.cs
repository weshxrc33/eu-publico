// Dll : mscorlib.dll
// Namespace: System.IO.Enumeration
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
public struct FileSystemEntry // TypeDefIndex: 41195
{

	// Fields
	internal Interop.Sys.DirectoryEntry _directoryEntry; // 0x0
	private FileStatus _status; // 0x10
	private Span<char> _pathBuffer; // 0x88
	private ReadOnlySpan<char> _fullPath; // 0x98
	private ReadOnlySpan<char> _fileName; // 0xA8
	[FixedBuffer]
	private FileSystemEntry.<_fileNameBuffer>e__FixedBuffer _fileNameBuffer; // 0xB8
	private FileAttributes _initialAttributes; // 0x2B8
	[CompilerGenerated]
	private ReadOnlySpan<char> <Directory>k__BackingField; // 0x2C0
	[CompilerGenerated]
	private ReadOnlySpan<char> <RootDirectory>k__BackingField; // 0x2D0
	[CompilerGenerated]
	private ReadOnlySpan<char> <OriginalRootDirectory>k__BackingField; // 0x2E0

	// Properties
	private ReadOnlySpan<char> FullPath { get; }
	public ReadOnlySpan<char> FileName { get; }
	public ReadOnlySpan<char> Directory { get; set; }
	public ReadOnlySpan<char> RootDirectory { get; set; }
	public ReadOnlySpan<char> OriginalRootDirectory { get; set; }
	public FileAttributes Attributes { get; }
	public bool IsDirectory { get; }

	// Methods

	// RVA: 0x8AC1BFC Offset: 0x8AC1BFC VA: 0x8AC1BFC
	internal static FileAttributes Initialize(ref FileSystemEntry entry, Interop.Sys.DirectoryEntry directoryEntry, ReadOnlySpan<char> directory, ReadOnlySpan<char> rootDirectory, ReadOnlySpan<char> originalRootDirectory, Span<char> pathBuffer) { }

	// RVA: 0x8AC1F1C Offset: 0x8AC1F1C VA: 0x8AC1F1C
	private ReadOnlySpan<char> get_FullPath() { }

	// RVA: 0x8AC20DC Offset: 0x8AC20DC VA: 0x8AC20DC
	public ReadOnlySpan<char> get_FileName() { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x8AC2160 Offset: 0x8AC2160 VA: 0x8AC2160
	public ReadOnlySpan<char> get_Directory() { }

	[CompilerGenerated]
	// RVA: 0x8AC2170 Offset: 0x8AC2170 VA: 0x8AC2170
	private void set_Directory(ReadOnlySpan<char> value) { }

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x8AC217C Offset: 0x8AC217C VA: 0x8AC217C
	public ReadOnlySpan<char> get_RootDirectory() { }

	[CompilerGenerated]
	// RVA: 0x8AC218C Offset: 0x8AC218C VA: 0x8AC218C
	private void set_RootDirectory(ReadOnlySpan<char> value) { }

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x8AC2198 Offset: 0x8AC2198 VA: 0x8AC2198
	public ReadOnlySpan<char> get_OriginalRootDirectory() { }

	[CompilerGenerated]
	// RVA: 0x8AC21A8 Offset: 0x8AC21A8 VA: 0x8AC21A8
	private void set_OriginalRootDirectory(ReadOnlySpan<char> value) { }

	// RVA: 0x8AC21B4 Offset: 0x8AC21B4 VA: 0x8AC21B4
	public FileAttributes get_Attributes() { }

	// RVA: 0x8AC21F8 Offset: 0x8AC21F8 VA: 0x8AC21F8
	public bool get_IsDirectory() { }

	// RVA: 0x8AC2200 Offset: 0x8AC2200 VA: 0x8AC2200
	public FileSystemInfo ToFileSystemInfo() { }

	// RVA: 0x8AC22B8 Offset: 0x8AC22B8 VA: 0x8AC22B8
	public string ToFullPath() { }

	// RVA: 0x8AC22E4 Offset: 0x8AC22E4 VA: 0x8AC22E4
	public string ToSpecifiedFullPath() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[UnsafeValueType]
public struct <_fileNameBuffer>e__FixedBuffer // TypeDefIndex: 41194
{

	// Fields
	public char FixedElementField; // 0x0
}
