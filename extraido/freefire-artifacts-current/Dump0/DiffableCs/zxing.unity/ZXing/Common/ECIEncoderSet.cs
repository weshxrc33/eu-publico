// Dll : zxing.unity.dll
// Namespace: ZXing.Common
public class ECIEncoderSet // TypeDefIndex: 43071
{

	// Fields
	private static List<Encoding> ENCODERS; // 0x0
	private Encoding[] encoders; // 0x10
	private int priorityEncoderIndex; // 0x18

	// Properties
	public int Length { get; }

	// Methods

	// RVA: 0x8EE3218 Offset: 0x8EE3218 VA: 0x8EE3218
	private static void .cctor() { }

	// RVA: 0x8EE39BC Offset: 0x8EE39BC VA: 0x8EE39BC
	public void .ctor(string stringToEncode, Encoding priorityCharset, int fnc1) { }

	// RVA: 0x8EE43E4 Offset: 0x8EE43E4 VA: 0x8EE43E4
	public static bool canEncode(Encoding encoding, char c) { }

	// RVA: 0x8EE4558 Offset: 0x8EE4558 VA: 0x8EE4558
	public int get_Length() { }

	// RVA: 0x8EE4574 Offset: 0x8EE4574 VA: 0x8EE4574
	public string getCharsetName(int index) { }

	// RVA: 0x8EE460C Offset: 0x8EE460C VA: 0x8EE460C
	public Encoding getCharset(int index) { }

	// RVA: 0x8EE4680 Offset: 0x8EE4680 VA: 0x8EE4680
	public int getECIValue(int encoderIndex) { }

	// RVA: 0x8EE472C Offset: 0x8EE472C VA: 0x8EE472C
	public int getPriorityEncoderIndex() { }

	// RVA: 0x8EE4734 Offset: 0x8EE4734 VA: 0x8EE4734
	public bool canEncode(char c, int encoderIndex) { }

	// RVA: 0x8EE4818 Offset: 0x8EE4818 VA: 0x8EE4818
	public byte[] encode(char c, int encoderIndex) { }

	// RVA: 0x8EE4930 Offset: 0x8EE4930 VA: 0x8EE4930
	public byte[] encode(string s, int encoderIndex) { }

	// RVA: 0x8EE3918 Offset: 0x8EE3918 VA: 0x8EE3918
	public static Encoding Clone(Encoding encoding) { }
}
