// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class CodaBarWriter : OneDimensionalCodeWriter // TypeDefIndex: 42959
{

	// Fields
	private static readonly char[] START_END_CHARS; // 0x0
	private static readonly char[] ALT_START_END_CHARS; // 0x8
	private static readonly char[] CHARS_WHICH_ARE_TEN_LENGTH_EACH_AFTER_DECODED; // 0x10
	private static readonly char DEFAULT_GUARD; // 0x18
	private static readonly IList<BarcodeFormat> supportedWriteFormats; // 0x20

	// Properties
	protected override IList<BarcodeFormat> SupportedWriteFormats { get; }

	// Methods

	// RVA: 0x8E8BDDC Offset: 0x8E8BDDC VA: 0x8E8BDDC Slot: 5
	protected override IList<BarcodeFormat> get_SupportedWriteFormats() { }

	// RVA: 0x8E8BE58 Offset: 0x8E8BE58 VA: 0x8E8BE58 Slot: 6
	public override bool[] encode(string contents) { }

	// RVA: 0x8E8C768 Offset: 0x8E8C768 VA: 0x8E8C768
	public void .ctor() { }

	// RVA: 0x8E8C7F0 Offset: 0x8E8C7F0 VA: 0x8E8C7F0
	private static void .cctor() { }
}
