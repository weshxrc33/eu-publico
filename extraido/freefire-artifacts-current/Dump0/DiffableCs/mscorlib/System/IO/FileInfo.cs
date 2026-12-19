// Dll : mscorlib.dll
// Namespace: System.IO
[Serializable]
public sealed class FileInfo : FileSystemInfo // TypeDefIndex: 41156
{

	// Properties
	public long Length { get; }
	public string DirectoryName { get; }
	public DirectoryInfo Directory { get; }
	public override string Name { get; }

	// Methods

	// RVA: 0x8AA9B24 Offset: 0x8AA9B24 VA: 0x8AA9B24
	private void .ctor() { }

	// RVA: 0x8AA9BB0 Offset: 0x8AA9BB0 VA: 0x8AA9BB0
	public void .ctor(string fileName) { }

	// RVA: 0x8AA9BC0 Offset: 0x8AA9BC0 VA: 0x8AA9BC0
	internal void .ctor(string originalPath, string fullPath, string fileName, bool isNormalized = false) { }

	// RVA: 0x8AA9EEC Offset: 0x8AA9EEC VA: 0x8AA9EEC
	public long get_Length() { }

	// RVA: 0x8AAA1E0 Offset: 0x8AAA1E0 VA: 0x8AAA1E0
	public string get_DirectoryName() { }

	// RVA: 0x8AAA654 Offset: 0x8AAA654 VA: 0x8AAA654
	public DirectoryInfo get_Directory() { }

	// RVA: 0x8AAA74C Offset: 0x8AAA74C VA: 0x8AAA74C Slot: 11
	public override void Delete() { }

	// RVA: 0x8AAA754 Offset: 0x8AAA754 VA: 0x8AAA754
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AAA758 Offset: 0x8AAA758 VA: 0x8AAA758 Slot: 9
	public override string get_Name() { }
}
