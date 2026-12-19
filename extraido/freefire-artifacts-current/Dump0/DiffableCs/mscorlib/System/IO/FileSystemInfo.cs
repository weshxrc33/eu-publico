// Dll : mscorlib.dll
// Namespace: System.IO
[Serializable]
public abstract class FileSystemInfo : MarshalByRefObject, ISerializable // TypeDefIndex: 41159
{

	// Fields
	private FileStatus _fileStatus; // 0x18
	protected string FullPath; // 0x90
	protected string OriginalPath; // 0x98
	internal string _name; // 0xA0

	// Properties
	public FileAttributes Attributes { get; }
	internal bool ExistsCore { get; }
	internal DateTimeOffset CreationTimeCore { get; }
	internal DateTimeOffset LastWriteTimeCore { get; }
	internal long LengthCore { get; }
	public virtual string FullName { get; }
	public string Extension { get; }
	public virtual string Name { get; }
	public virtual bool Exists { get; }
	public DateTime CreationTime { get; }
	public DateTime CreationTimeUtc { get; }
	public DateTime LastWriteTime { get; }
	public DateTime LastWriteTimeUtc { get; }

	// Methods

	// RVA: 0x8AA5A7C Offset: 0x8AA5A7C VA: 0x8AA5A7C
	protected void .ctor() { }

	// RVA: 0x8AAC474 Offset: 0x8AAC474 VA: 0x8AAC474
	internal static FileSystemInfo Create(string fullPath, string fileName, ref FileStatus fileStatus) { }

	// RVA: 0x8AAC5F8 Offset: 0x8AAC5F8 VA: 0x8AAC5F8
	internal void Init(ref FileStatus fileStatus) { }

	// RVA: 0x8AA9FCC Offset: 0x8AA9FCC VA: 0x8AA9FCC
	public FileAttributes get_Attributes() { }

	// RVA: 0x8AAC68C Offset: 0x8AAC68C VA: 0x8AAC68C
	internal bool get_ExistsCore() { }

	// RVA: 0x8AAC750 Offset: 0x8AAC750 VA: 0x8AAC750
	internal DateTimeOffset get_CreationTimeCore() { }

	// RVA: 0x8AAC7D8 Offset: 0x8AAC7D8 VA: 0x8AAC7D8
	internal DateTimeOffset get_LastWriteTimeCore() { }

	// RVA: 0x8AAA164 Offset: 0x8AAA164 VA: 0x8AAA164
	internal long get_LengthCore() { }

	// RVA: 0x8AA66B8 Offset: 0x8AA66B8 VA: 0x8AA66B8
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	[ComVisible(false)]
	// RVA: 0x8AAC8E0 Offset: 0x8AAC8E0 VA: 0x8AAC8E0 Slot: 7
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AACA54 Offset: 0x8AACA54 VA: 0x8AACA54 Slot: 8
	public virtual string get_FullName() { }

	// RVA: 0x8AACA5C Offset: 0x8AACA5C VA: 0x8AACA5C
	public string get_Extension() { }

	// RVA: 0x8AACBA8 Offset: 0x8AACBA8 VA: 0x8AACBA8 Slot: 9
	public virtual string get_Name() { }

	// RVA: 0x8AACBB0 Offset: 0x8AACBB0 VA: 0x8AACBB0 Slot: 10
	public virtual bool get_Exists() { }

	//  Slot: 11
	public abstract void Delete();

	// RVA: 0x8AAC374 Offset: 0x8AAC374 VA: 0x8AAC374
	public DateTime get_CreationTime() { }

	// RVA: 0x8AACCF0 Offset: 0x8AACCF0 VA: 0x8AACCF0
	public DateTime get_CreationTimeUtc() { }

	// RVA: 0x8AAC3F4 Offset: 0x8AAC3F4 VA: 0x8AAC3F4
	public DateTime get_LastWriteTime() { }

	// RVA: 0x8AACDD4 Offset: 0x8AACDD4 VA: 0x8AACDD4
	public DateTime get_LastWriteTimeUtc() { }

	// RVA: 0x8AACEB8 Offset: 0x8AACEB8 VA: 0x8AACEB8 Slot: 3
	public override string ToString() { }
}
