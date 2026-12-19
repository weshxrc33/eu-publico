// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class MSIWriter : OneDimensionalCodeWriter // TypeDefIndex: 42978
{

	// Fields
	private static readonly int[] startWidths; // 0x0
	private static readonly int[] endWidths; // 0x8
	private static readonly int[][] numberWidths; // 0x10
	private static readonly IList<BarcodeFormat> supportedWriteFormats; // 0x18

	// Properties
	protected override IList<BarcodeFormat> SupportedWriteFormats { get; }

	// Methods

	// RVA: 0x8EA05C4 Offset: 0x8EA05C4 VA: 0x8EA05C4 Slot: 5
	protected override IList<BarcodeFormat> get_SupportedWriteFormats() { }

	// RVA: 0x8EA0640 Offset: 0x8EA0640 VA: 0x8EA0640 Slot: 6
	public override bool[] encode(string contents) { }

	// RVA: 0x8EA0C68 Offset: 0x8EA0C68 VA: 0x8EA0C68
	public void .ctor() { }

	// RVA: 0x8EA0CD4 Offset: 0x8EA0CD4 VA: 0x8EA0CD4
	private static void .cctor() { }
}
