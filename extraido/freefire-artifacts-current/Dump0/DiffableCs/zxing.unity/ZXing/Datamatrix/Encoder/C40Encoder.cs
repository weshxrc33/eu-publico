// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix.Encoder
internal class C40Encoder : Encoder // TypeDefIndex: 43035
{

	// Properties
	public virtual int EncodingMode { get; }

	// Methods

	// RVA: 0x8EC8C64 Offset: 0x8EC8C64 VA: 0x8EC8C64 Slot: 5
	public virtual int get_EncodingMode() { }

	// RVA: 0x8EC8C6C Offset: 0x8EC8C6C VA: 0x8EC8C6C
	public void encodeMaximal(EncoderContext context) { }

	// RVA: 0x8EC8FA4 Offset: 0x8EC8FA4 VA: 0x8EC8FA4 Slot: 6
	public virtual void encode(EncoderContext context) { }

	// RVA: 0x8EC93E8 Offset: 0x8EC93E8 VA: 0x8EC93E8
	private int backtrackOneCharacter(EncoderContext context, StringBuilder buffer, StringBuilder removed, int lastCharSize) { }

	// RVA: 0x8EC94B4 Offset: 0x8EC94B4 VA: 0x8EC94B4
	internal static void writeNextTriplet(EncoderContext context, StringBuilder buffer) { }

	// RVA: 0x8EC9610 Offset: 0x8EC9610 VA: 0x8EC9610 Slot: 7
	protected virtual void handleEOD(EncoderContext context, StringBuilder buffer) { }

	// RVA: 0x8EC9960 Offset: 0x8EC9960 VA: 0x8EC9960 Slot: 8
	protected virtual int encodeChar(char c, StringBuilder sb) { }

	// RVA: 0x8EC950C Offset: 0x8EC950C VA: 0x8EC950C
	private static string encodeToCodewords(StringBuilder sb) { }

	// RVA: 0x8EC9B3C Offset: 0x8EC9B3C VA: 0x8EC9B3C
	public void .ctor() { }
}
