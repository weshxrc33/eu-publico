// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public sealed class CultureAwareComparer : StringComparer, ISerializable // TypeDefIndex: 40067
{

	// Fields
	private readonly CompareInfo _compareInfo; // 0x10
	private CompareOptions _options; // 0x18

	// Methods

	// RVA: 0x8B80790 Offset: 0x8B80790 VA: 0x8B80790
	internal void .ctor(CultureInfo culture, CompareOptions options) { }

	// RVA: 0x8B808C4 Offset: 0x8B808C4 VA: 0x8B808C4
	internal void .ctor(CompareInfo compareInfo, CompareOptions options) { }

	// RVA: 0x8B809BC Offset: 0x8B809BC VA: 0x8B809BC
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B80CB0 Offset: 0x8B80CB0 VA: 0x8B80CB0 Slot: 10
	public override int Compare(string x, string y) { }

	// RVA: 0x8B80D54 Offset: 0x8B80D54 VA: 0x8B80D54 Slot: 11
	public override bool Equals(string x, string y) { }

	// RVA: 0x8B80DE4 Offset: 0x8B80DE4 VA: 0x8B80DE4 Slot: 12
	public override int GetHashCode(string obj) { }

	// RVA: 0x8B80E60 Offset: 0x8B80E60 VA: 0x8B80E60 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8B80F10 Offset: 0x8B80F10 VA: 0x8B80F10 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B80F5C Offset: 0x8B80F5C VA: 0x8B80F5C Slot: 13
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }
}
