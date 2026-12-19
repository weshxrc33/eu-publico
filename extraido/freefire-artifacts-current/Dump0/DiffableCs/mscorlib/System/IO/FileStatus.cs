// Dll : mscorlib.dll
// Namespace: System.IO
internal struct FileStatus // TypeDefIndex: 41157
{

	// Fields
	private const int NanosecondsPerTick = 100;
	private const int TicksPerMicrosecond = 10;
	private const long TicksPerSecond = 10000000;
	private Interop.Sys.FileStatus _fileStatus; // 0x0
	private int _fileStatusInitialized; // 0x70
	[CompilerGenerated]
	private bool <InitiallyDirectory>k__BackingField; // 0x74
	internal bool _isDirectory; // 0x75
	private bool _exists; // 0x76

	// Properties
	internal bool InitiallyDirectory { get; set; }

	// Methods

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x8AAA800 Offset: 0x8AAA800 VA: 0x8AAA800
	internal bool get_InitiallyDirectory() { }

	[CompilerGenerated]
	// RVA: 0x8AAA810 Offset: 0x8AAA810 VA: 0x8AAA810
	private void set_InitiallyDirectory(bool value) { }

	// RVA: 0x8AAA820 Offset: 0x8AAA820 VA: 0x8AAA820
	internal static void Initialize(ref FileStatus status, bool isDirectory) { }

	// RVA: 0x8AAA830 Offset: 0x8AAA830 VA: 0x8AAA830
	internal bool IsReadOnly(ReadOnlySpan<char> path, bool continueOnError = false) { }

	// RVA: 0x8AAAA14 Offset: 0x8AAAA14 VA: 0x8AAAA14
	public FileAttributes GetAttributes(ReadOnlySpan<char> path, ReadOnlySpan<char> fileName) { }

	// RVA: 0x8AAAC04 Offset: 0x8AAAC04 VA: 0x8AAAC04
	internal bool GetExists(ReadOnlySpan<char> path) { }

	// RVA: 0x8AAAECC Offset: 0x8AAAECC VA: 0x8AAAECC
	internal DateTimeOffset GetCreationTime(ReadOnlySpan<char> path, bool continueOnError = false) { }

	// RVA: 0x8AAB1AC Offset: 0x8AAB1AC VA: 0x8AAB1AC
	internal DateTimeOffset GetLastWriteTime(ReadOnlySpan<char> path, bool continueOnError = false) { }

	// RVA: 0x8AAB0F0 Offset: 0x8AAB0F0 VA: 0x8AAB0F0
	private DateTimeOffset UnixTimeToDateTimeOffset(long seconds, long nanoseconds) { }

	// RVA: 0x8AAB39C Offset: 0x8AAB39C VA: 0x8AAB39C
	internal long GetLength(ReadOnlySpan<char> path, bool continueOnError = false) { }

	// RVA: 0x8AAAC6C Offset: 0x8AAAC6C VA: 0x8AAAC6C
	public void Refresh(ReadOnlySpan<char> path) { }

	// RVA: 0x8AAA948 Offset: 0x8AAA948 VA: 0x8AAA948
	internal void EnsureStatInitialized(ReadOnlySpan<char> path, bool continueOnError = false) { }
}
