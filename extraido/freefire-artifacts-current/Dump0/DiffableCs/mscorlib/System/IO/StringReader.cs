// Dll : mscorlib.dll
// Namespace: System.IO
[ComVisible(true)]
[Serializable]
public class StringReader : TextReader // TypeDefIndex: 41177
{

	// Fields
	private string _s; // 0x18
	private int _pos; // 0x20
	private int _length; // 0x24

	// Methods

	// RVA: 0x8AB5F2C Offset: 0x8AB5F2C VA: 0x8AB5F2C
	public void .ctor(string s) { }

	// RVA: 0x8AB6018 Offset: 0x8AB6018 VA: 0x8AB6018 Slot: 7
	public override void Close() { }

	// RVA: 0x8AB604C Offset: 0x8AB604C VA: 0x8AB604C Slot: 8
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8AB6088 Offset: 0x8AB6088 VA: 0x8AB6088 Slot: 9
	public override int Peek() { }

	// RVA: 0x8AB6124 Offset: 0x8AB6124 VA: 0x8AB6124 Slot: 10
	public override int Read() { }

	// RVA: 0x8AB61C8 Offset: 0x8AB61C8 VA: 0x8AB61C8 Slot: 11
	public override int Read([In] [Out] char[] buffer, int index, int count) { }

	// RVA: 0x8AB63EC Offset: 0x8AB63EC VA: 0x8AB63EC Slot: 12
	public override string ReadToEnd() { }

	// RVA: 0x8AB6484 Offset: 0x8AB6484 VA: 0x8AB6484 Slot: 13
	public override string ReadLine() { }
}
