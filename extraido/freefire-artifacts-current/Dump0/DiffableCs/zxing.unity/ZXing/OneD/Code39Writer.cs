// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class Code39Writer : OneDimensionalCodeWriter // TypeDefIndex: 42967
{

	// Fields
	private static readonly IList<BarcodeFormat> supportedWriteFormats; // 0x0

	// Properties
	protected override IList<BarcodeFormat> SupportedWriteFormats { get; }

	// Methods

	// RVA: 0x8E93854 Offset: 0x8E93854 VA: 0x8E93854 Slot: 5
	protected override IList<BarcodeFormat> get_SupportedWriteFormats() { }

	// RVA: 0x8E938D0 Offset: 0x8E938D0 VA: 0x8E938D0 Slot: 6
	public override bool[] encode(string contents) { }

	// RVA: 0x8E94168 Offset: 0x8E94168 VA: 0x8E94168
	private static void toIntArray(int a, int[] toReturn) { }

	// RVA: 0x8E93DBC Offset: 0x8E93DBC VA: 0x8E93DBC
	private static string tryToConvertToExtendedMode(string contents) { }

	// RVA: 0x8E9424C Offset: 0x8E9424C VA: 0x8E9424C
	public void .ctor() { }

	// RVA: 0x8E942D4 Offset: 0x8E942D4 VA: 0x8E942D4
	private static void .cctor() { }
}
