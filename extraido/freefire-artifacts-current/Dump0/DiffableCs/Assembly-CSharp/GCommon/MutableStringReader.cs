// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class MutableStringReader : TextReaderExt // TypeDefIndex: 39012
{

	// Fields
	private MutableString m_Str; // 0x18
	private string m_Src; // 0x20
	private byte[] m_SrcBytes; // 0x28
	private byte* p_begin; // 0x30
	private byte* p_end; // 0x38
	private byte* p_next; // 0x40
	private int p_step; // 0x48

	// Properties
	public long Position { get; set; }

	// Methods

	// RVA: 0x71AE440 Offset: 0x71AE440 VA: 0x71AE440
	public void .ctor(string text) { }

	// RVA: 0x71AE60C Offset: 0x71AE60C VA: 0x71AE60C
	public void .ctor(byte[] asciiBytes) { }

	// RVA: 0x71AE864 Offset: 0x71AE864 VA: 0x71AE864
	public void .ctor(MemoryStream ansiStream) { }

	// RVA: 0x71AE8B0 Offset: 0x71AE8B0 VA: 0x71AE8B0
	public void .ctor(NativeArray<byte> nativeArray) { }

	// RVA: 0x71AEA5C Offset: 0x71AEA5C VA: 0x71AEA5C
	public void .ctor(NativeReadStream nativeStream) { }

	// RVA: 0x71AEC0C Offset: 0x71AEC0C VA: 0x71AEC0C
	public long get_Position() { }

	// RVA: 0x71AEC24 Offset: 0x71AEC24 VA: 0x71AEC24
	public void set_Position(long value) { }

	// RVA: 0x71AEC38 Offset: 0x71AEC38 VA: 0x71AEC38
	internal int NextLineLength() { }

	// RVA: 0x71AED24 Offset: 0x71AED24 VA: 0x71AED24 Slot: 14
	public override string ReadLine(bool aquire) { }

	// RVA: 0x71AEFD0 Offset: 0x71AEFD0 VA: 0x71AEFD0 Slot: 13
	public override string ReadLine() { }

	// RVA: 0x71AF008 Offset: 0x71AF008 VA: 0x71AF008 Slot: 15
	public override void SkipLine() { }

	// RVA: 0x71AF0A8 Offset: 0x71AF0A8 VA: 0x71AF0A8 Slot: 16
	public override void ReadLine(MutableString mutableStr) { }
}
