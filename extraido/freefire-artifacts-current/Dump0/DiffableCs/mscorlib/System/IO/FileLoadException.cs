// Dll : mscorlib.dll
// Namespace: System.IO
[Serializable]
public class FileLoadException : IOException // TypeDefIndex: 41130
{

	// Fields
	[CompilerGenerated]
	private readonly string <FileName>k__BackingField; // 0x90
	[CompilerGenerated]
	private readonly string <FusionLog>k__BackingField; // 0x98

	// Properties
	public override string Message { get; }
	public string FileName { get; }
	public string FusionLog { get; }

	// Methods

	// RVA: 0x8A959C8 Offset: 0x8A959C8 VA: 0x8A959C8
	public void .ctor() { }

	// RVA: 0x8A95A30 Offset: 0x8A95A30 VA: 0x8A95A30
	public void .ctor(string message) { }

	// RVA: 0x8A95A60 Offset: 0x8A95A60 VA: 0x8A95A60 Slot: 5
	public override string get_Message() { }

	[CompilerGenerated]
	// RVA: 0x8A95B88 Offset: 0x8A95B88 VA: 0x8A95B88
	public string get_FileName() { }

	[CompilerGenerated]
	// RVA: 0x8A95B90 Offset: 0x8A95B90 VA: 0x8A95B90
	public string get_FusionLog() { }

	// RVA: 0x8A95B98 Offset: 0x8A95B98 VA: 0x8A95B98 Slot: 3
	public override string ToString() { }

	// RVA: 0x8A95DC0 Offset: 0x8A95DC0 VA: 0x8A95DC0
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A95E90 Offset: 0x8A95E90 VA: 0x8A95E90 Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A95B10 Offset: 0x8A95B10 VA: 0x8A95B10
	internal static string FormatFileLoadExceptionMessage(string fileName, int hResult) { }
}
