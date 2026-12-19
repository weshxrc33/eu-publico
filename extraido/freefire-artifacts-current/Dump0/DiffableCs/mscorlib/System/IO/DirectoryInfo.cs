// Dll : mscorlib.dll
// Namespace: System.IO
[Serializable]
public sealed class DirectoryInfo : FileSystemInfo // TypeDefIndex: 41153
{

	// Methods

	// RVA: 0x8AA591C Offset: 0x8AA591C VA: 0x8AA591C
	public void .ctor(string path) { }

	// RVA: 0x8AA34C8 Offset: 0x8AA34C8 VA: 0x8AA34C8
	internal void .ctor(string originalPath, string fullPath, string fileName, bool isNormalized = false) { }

	// RVA: 0x8AA5B08 Offset: 0x8AA5B08 VA: 0x8AA5B08
	private void Init(string originalPath, string fullPath, string fileName, bool isNormalized = false) { }

	// RVA: 0x8AA6058 Offset: 0x8AA6058 VA: 0x8AA6058
	public FileInfo[] GetFiles() { }

	// RVA: 0x8AA61E0 Offset: 0x8AA61E0 VA: 0x8AA61E0
	public FileInfo[] GetFiles(string searchPattern, EnumerationOptions enumerationOptions) { }

	// RVA: 0x8AA6474 Offset: 0x8AA6474 VA: 0x8AA6474
	public DirectoryInfo[] GetDirectories() { }

	// RVA: 0x8AA65FC Offset: 0x8AA65FC VA: 0x8AA65FC
	public DirectoryInfo[] GetDirectories(string searchPattern, EnumerationOptions enumerationOptions) { }

	// RVA: 0x8AA6284 Offset: 0x8AA6284 VA: 0x8AA6284
	internal static IEnumerable<FileSystemInfo> InternalEnumerateInfos(string path, string searchPattern, SearchTarget searchTarget, EnumerationOptions options) { }

	// RVA: 0x8AA66A0 Offset: 0x8AA66A0 VA: 0x8AA66A0 Slot: 11
	public override void Delete() { }

	// RVA: 0x8AA66AC Offset: 0x8AA66AC VA: 0x8AA66AC
	public void Delete(bool recursive) { }

	// RVA: 0x8AA66B4 Offset: 0x8AA66B4 VA: 0x8AA66B4
	private void .ctor(SerializationInfo info, StreamingContext context) { }
}
