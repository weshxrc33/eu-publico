// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class EAN13Writer : UPCEANWriter // TypeDefIndex: 42971
{

	// Fields
	private static readonly IList<BarcodeFormat> supportedWriteFormats; // 0x0

	// Properties
	protected override IList<BarcodeFormat> SupportedWriteFormats { get; }

	// Methods

	// RVA: 0x8E96F34 Offset: 0x8E96F34 VA: 0x8E96F34 Slot: 5
	protected override IList<BarcodeFormat> get_SupportedWriteFormats() { }

	// RVA: 0x8E96FB0 Offset: 0x8E96FB0 VA: 0x8E96FB0 Slot: 6
	public override bool[] encode(string contents) { }

	// RVA: 0x8E97F94 Offset: 0x8E97F94 VA: 0x8E97F94
	public void .ctor() { }

	// RVA: 0x8E98084 Offset: 0x8E98084 VA: 0x8E98084
	private static void .cctor() { }
}
