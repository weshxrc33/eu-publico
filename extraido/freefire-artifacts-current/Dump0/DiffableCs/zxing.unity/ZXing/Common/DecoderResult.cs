// Dll : zxing.unity.dll
// Namespace: ZXing.Common
public sealed class DecoderResult // TypeDefIndex: 43065
{

	// Fields
	[CompilerGenerated]
	private byte[] <RawBytes>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <NumBits>k__BackingField; // 0x18
	[CompilerGenerated]
	private string <Text>k__BackingField; // 0x20
	[CompilerGenerated]
	private IList<byte[]> <ByteSegments>k__BackingField; // 0x28
	[CompilerGenerated]
	private string <ECLevel>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <ErrorsCorrected>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <StructuredAppendSequenceNumber>k__BackingField; // 0x3C
	[CompilerGenerated]
	private int <Erasures>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <StructuredAppendParity>k__BackingField; // 0x44
	[CompilerGenerated]
	private object <Other>k__BackingField; // 0x48
	[CompilerGenerated]
	private int <SymbologyModifier>k__BackingField; // 0x50

	// Properties
	public byte[] RawBytes { get; set; }
	public int NumBits { get; set; }
	public string Text { get; set; }
	public IList<byte[]> ByteSegments { get; set; }
	public string ECLevel { get; set; }
	public bool StructuredAppend { get; }
	public int ErrorsCorrected { get; set; }
	public int StructuredAppendSequenceNumber { get; set; }
	public int Erasures { get; set; }
	public int StructuredAppendParity { get; set; }
	public object Other { get; set; }
	public int SymbologyModifier { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8EE1548 Offset: 0x8EE1548 VA: 0x8EE1548
	public byte[] get_RawBytes() { }

	[CompilerGenerated]
	// RVA: 0x8EE1550 Offset: 0x8EE1550 VA: 0x8EE1550
	private void set_RawBytes(byte[] value) { }

	[CompilerGenerated]
	// RVA: 0x8EE1558 Offset: 0x8EE1558 VA: 0x8EE1558
	public int get_NumBits() { }

	[CompilerGenerated]
	// RVA: 0x8EE1560 Offset: 0x8EE1560 VA: 0x8EE1560
	private void set_NumBits(int value) { }

	[CompilerGenerated]
	// RVA: 0x8EE1568 Offset: 0x8EE1568 VA: 0x8EE1568
	public string get_Text() { }

	[CompilerGenerated]
	// RVA: 0x8EE1570 Offset: 0x8EE1570 VA: 0x8EE1570
	private void set_Text(string value) { }

	[CompilerGenerated]
	// RVA: 0x8EE1578 Offset: 0x8EE1578 VA: 0x8EE1578
	public IList<byte[]> get_ByteSegments() { }

	[CompilerGenerated]
	// RVA: 0x8EE1580 Offset: 0x8EE1580 VA: 0x8EE1580
	private void set_ByteSegments(IList<byte[]> value) { }

	[CompilerGenerated]
	// RVA: 0x8EE1588 Offset: 0x8EE1588 VA: 0x8EE1588
	public string get_ECLevel() { }

	[CompilerGenerated]
	// RVA: 0x8EE1590 Offset: 0x8EE1590 VA: 0x8EE1590
	private void set_ECLevel(string value) { }

	// RVA: 0x8EE1598 Offset: 0x8EE1598 VA: 0x8EE1598
	public bool get_StructuredAppend() { }

	[CompilerGenerated]
	// RVA: 0x8EE15B8 Offset: 0x8EE15B8 VA: 0x8EE15B8
	public int get_ErrorsCorrected() { }

	[CompilerGenerated]
	// RVA: 0x8EE15C0 Offset: 0x8EE15C0 VA: 0x8EE15C0
	public void set_ErrorsCorrected(int value) { }

	[CompilerGenerated]
	// RVA: 0x8EE15C8 Offset: 0x8EE15C8 VA: 0x8EE15C8
	public int get_StructuredAppendSequenceNumber() { }

	[CompilerGenerated]
	// RVA: 0x8EE15D0 Offset: 0x8EE15D0 VA: 0x8EE15D0
	private void set_StructuredAppendSequenceNumber(int value) { }

	[CompilerGenerated]
	// RVA: 0x8EE15D8 Offset: 0x8EE15D8 VA: 0x8EE15D8
	public int get_Erasures() { }

	[CompilerGenerated]
	// RVA: 0x8EE15E0 Offset: 0x8EE15E0 VA: 0x8EE15E0
	public void set_Erasures(int value) { }

	[CompilerGenerated]
	// RVA: 0x8EE15E8 Offset: 0x8EE15E8 VA: 0x8EE15E8
	public int get_StructuredAppendParity() { }

	[CompilerGenerated]
	// RVA: 0x8EE15F0 Offset: 0x8EE15F0 VA: 0x8EE15F0
	private void set_StructuredAppendParity(int value) { }

	[CompilerGenerated]
	// RVA: 0x8EE15F8 Offset: 0x8EE15F8 VA: 0x8EE15F8
	public object get_Other() { }

	[CompilerGenerated]
	// RVA: 0x8EE1600 Offset: 0x8EE1600 VA: 0x8EE1600
	public void set_Other(object value) { }

	[CompilerGenerated]
	// RVA: 0x8EE1608 Offset: 0x8EE1608 VA: 0x8EE1608
	public int get_SymbologyModifier() { }

	[CompilerGenerated]
	// RVA: 0x8EE1610 Offset: 0x8EE1610 VA: 0x8EE1610
	public void set_SymbologyModifier(int value) { }

	// RVA: 0x8EE1618 Offset: 0x8EE1618 VA: 0x8EE1618
	public void .ctor(byte[] rawBytes, string text, List<byte[]> byteSegments, string ecLevel) { }

	// RVA: 0x8ED7DDC Offset: 0x8ED7DDC VA: 0x8ED7DDC
	public void .ctor(byte[] rawBytes, string text, IList<byte[]> byteSegments, string ecLevel, int symbologyModifier) { }

	// RVA: 0x8EE17CC Offset: 0x8EE17CC VA: 0x8EE17CC
	public void .ctor(byte[] rawBytes, string text, IList<byte[]> byteSegments, string ecLevel, int saSequence, int saParity, int symbologyModifier) { }

	// RVA: 0x8EE1650 Offset: 0x8EE1650 VA: 0x8EE1650
	public void .ctor(byte[] rawBytes, Nullable<int> numBits, string text, IList<byte[]> byteSegments, string ecLevel, Nullable<int> saSequence, Nullable<int> saParity, Nullable<int> symbologyModifier, Nullable<int> errorsCorrected) { }
}
