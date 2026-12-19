// Dll : zxing.unity.dll
// Namespace: ZXing
public class BarcodeWriterGeneric // TypeDefIndex: 42865
{

	// Fields
	private EncodingOptions options; // 0x10
	[CompilerGenerated]
	private BarcodeFormat <Format>k__BackingField; // 0x18
	[CompilerGenerated]
	private Writer <Encoder>k__BackingField; // 0x20

	// Properties
	public BarcodeFormat Format { get; set; }
	public EncodingOptions Options { get; }
	public Writer Encoder { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8E4D8C4 Offset: 0x8E4D8C4 VA: 0x8E4D8C4 Slot: 4
	public BarcodeFormat get_Format() { }

	[CompilerGenerated]
	// RVA: 0x8E4D8CC Offset: 0x8E4D8CC VA: 0x8E4D8CC Slot: 5
	public void set_Format(BarcodeFormat value) { }

	// RVA: 0x8E4D8D4 Offset: 0x8E4D8D4 VA: 0x8E4D8D4 Slot: 6
	public EncodingOptions get_Options() { }

	[CompilerGenerated]
	// RVA: 0x8E4D980 Offset: 0x8E4D980 VA: 0x8E4D980 Slot: 7
	public Writer get_Encoder() { }

	// RVA: 0x8E4D988 Offset: 0x8E4D988 VA: 0x8E4D988
	public void .ctor() { }

	// RVA: 0x8E4D990 Offset: 0x8E4D990 VA: 0x8E4D990 Slot: 8
	public BitMatrix Encode(string contents) { }
}
