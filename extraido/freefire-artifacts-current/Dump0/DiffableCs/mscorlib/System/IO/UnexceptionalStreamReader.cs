// Dll : mscorlib.dll
// Namespace: System.IO
internal class UnexceptionalStreamReader : StreamReader // TypeDefIndex: 41189
{

	// Fields
	private static bool[] newline; // 0x0
	private static char newlineChar; // 0x8

	// Methods

	// RVA: 0x8ABFDB0 Offset: 0x8ABFDB0 VA: 0x8ABFDB0
	private static void .cctor() { }

	// RVA: 0x8ABFE64 Offset: 0x8ABFE64 VA: 0x8ABFE64
	public void .ctor(Stream stream, Encoding encoding) { }

	// RVA: 0x8ABFEE0 Offset: 0x8ABFEE0 VA: 0x8ABFEE0 Slot: 9
	public override int Peek() { }

	// RVA: 0x8ABFF80 Offset: 0x8ABFF80 VA: 0x8ABFF80 Slot: 10
	public override int Read() { }

	// RVA: 0x8AC0020 Offset: 0x8AC0020 VA: 0x8AC0020 Slot: 11
	public override int Read([In] [Out] char[] dest_buffer, int index, int count) { }

	// RVA: 0x8AC0304 Offset: 0x8AC0304 VA: 0x8AC0304
	private bool CheckEOL(char current) { }

	// RVA: 0x8AC04B4 Offset: 0x8AC04B4 VA: 0x8AC04B4 Slot: 13
	public override string ReadLine() { }

	// RVA: 0x8AC0554 Offset: 0x8AC0554 VA: 0x8AC0554 Slot: 12
	public override string ReadToEnd() { }
}
