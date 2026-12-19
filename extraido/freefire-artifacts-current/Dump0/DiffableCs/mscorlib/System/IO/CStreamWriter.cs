// Dll : mscorlib.dll
// Namespace: System.IO
internal class CStreamWriter : StreamWriter // TypeDefIndex: 41192
{

	// Fields
	private TermInfoDriver driver; // 0x70

	// Methods

	// RVA: 0x8AC0F88 Offset: 0x8AC0F88 VA: 0x8AC0F88
	public void .ctor(Stream stream, Encoding encoding, bool leaveOpen) { }

	// RVA: 0x8AC10E8 Offset: 0x8AC10E8 VA: 0x8AC10E8 Slot: 14
	public override void Write(char[] buffer, int index, int count) { }

	// RVA: 0x8AC14B0 Offset: 0x8AC14B0 VA: 0x8AC14B0 Slot: 12
	public override void Write(char val) { }

	// RVA: 0x8AC16EC Offset: 0x8AC16EC VA: 0x8AC16EC
	public void InternalWriteString(string val) { }

	// RVA: 0x8AC1654 Offset: 0x8AC1654 VA: 0x8AC1654
	public void InternalWriteChar(char val) { }

	// RVA: 0x8AC1784 Offset: 0x8AC1784 VA: 0x8AC1784
	public void InternalWriteChars(char[] buffer, int n) { }

	// RVA: 0x8AC1824 Offset: 0x8AC1824 VA: 0x8AC1824 Slot: 13
	public override void Write(char[] val) { }

	// RVA: 0x8AC1880 Offset: 0x8AC1880 VA: 0x8AC1880 Slot: 15
	public override void Write(string val) { }

	// RVA: 0x8AC1970 Offset: 0x8AC1970 VA: 0x8AC1970 Slot: 17
	public override void WriteLine(string val) { }
}
