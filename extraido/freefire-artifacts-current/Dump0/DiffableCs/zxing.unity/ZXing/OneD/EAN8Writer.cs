// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class EAN8Writer : UPCEANWriter // TypeDefIndex: 42973
{

	// Fields
	private static readonly IList<BarcodeFormat> supportedWriteFormats; // 0x0

	// Properties
	protected override IList<BarcodeFormat> SupportedWriteFormats { get; }

	// Methods

	// RVA: 0x8E98B18 Offset: 0x8E98B18 VA: 0x8E98B18 Slot: 5
	protected override IList<BarcodeFormat> get_SupportedWriteFormats() { }

	// RVA: 0x8E98B94 Offset: 0x8E98B94 VA: 0x8E98B94 Slot: 6
	public override bool[] encode(string contents) { }

	// RVA: 0x8E99EEC Offset: 0x8E99EEC VA: 0x8E99EEC
	public void .ctor() { }

	// RVA: 0x8E99F64 Offset: 0x8E99F64 VA: 0x8E99F64
	private static void .cctor() { }
}
