// Dll : mscorlib.dll
// Namespace: System.IO
internal class CStreamReader : StreamReader // TypeDefIndex: 41191
{

	// Fields
	private TermInfoDriver driver; // 0x60

	// Methods

	// RVA: 0x8AC0970 Offset: 0x8AC0970 VA: 0x8AC0970
	public void .ctor(Stream stream, Encoding encoding) { }

	// RVA: 0x8AC0AC4 Offset: 0x8AC0AC4 VA: 0x8AC0AC4 Slot: 9
	public override int Peek() { }

	// RVA: 0x8AC0B64 Offset: 0x8AC0B64 VA: 0x8AC0B64 Slot: 10
	public override int Read() { }

	// RVA: 0x8AC0C44 Offset: 0x8AC0C44 VA: 0x8AC0C44 Slot: 11
	public override int Read([In] [Out] char[] dest, int index, int count) { }

	// RVA: 0x8AC0E20 Offset: 0x8AC0E20 VA: 0x8AC0E20 Slot: 13
	public override string ReadLine() { }

	// RVA: 0x8AC0ED4 Offset: 0x8AC0ED4 VA: 0x8AC0ED4 Slot: 12
	public override string ReadToEnd() { }
}
