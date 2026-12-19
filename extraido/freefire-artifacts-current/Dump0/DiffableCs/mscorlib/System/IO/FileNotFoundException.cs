// Dll : mscorlib.dll
// Namespace: System.IO
[Serializable]
public class FileNotFoundException : IOException // TypeDefIndex: 41132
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

	// RVA: 0x8A95FB4 Offset: 0x8A95FB4 VA: 0x8A95FB4
	public void .ctor() { }

	// RVA: 0x8A9601C Offset: 0x8A9601C VA: 0x8A9601C
	public void .ctor(string message) { }

	// RVA: 0x8A9604C Offset: 0x8A9604C VA: 0x8A9604C
	public void .ctor(string message, string fileName) { }

	// RVA: 0x8A9608C Offset: 0x8A9608C VA: 0x8A9608C Slot: 5
	public override string get_Message() { }

	// RVA: 0x8A96190 Offset: 0x8A96190 VA: 0x8A96190
	private void SetMessageField() { }

	[CompilerGenerated]
	// RVA: 0x8A96280 Offset: 0x8A96280 VA: 0x8A96280
	public string get_FileName() { }

	[CompilerGenerated]
	// RVA: 0x8A96288 Offset: 0x8A96288 VA: 0x8A96288
	public string get_FusionLog() { }

	// RVA: 0x8A96290 Offset: 0x8A96290 VA: 0x8A96290 Slot: 3
	public override string ToString() { }

	// RVA: 0x8A964B8 Offset: 0x8A964B8 VA: 0x8A964B8
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A96588 Offset: 0x8A96588 VA: 0x8A96588 Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }
}
