// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public class Code93Writer : OneDimensionalCodeWriter // TypeDefIndex: 42969
{

	// Fields
	private static readonly IList<BarcodeFormat> supportedWriteFormats; // 0x0

	// Properties
	protected override IList<BarcodeFormat> SupportedWriteFormats { get; }

	// Methods

	// RVA: 0x8E95534 Offset: 0x8E95534 VA: 0x8E95534 Slot: 5
	protected override IList<BarcodeFormat> get_SupportedWriteFormats() { }

	// RVA: 0x8E955B0 Offset: 0x8E955B0 VA: 0x8E955B0 Slot: 6
	public override bool[] encode(string contents) { }

	// RVA: 0x8E95E44 Offset: 0x8E95E44 VA: 0x8E95E44
	private static int appendPattern(bool[] target, int pos, int a) { }

	// RVA: 0x8E95F20 Offset: 0x8E95F20 VA: 0x8E95F20
	private static int computeChecksumIndex(string contents, int maxWeight) { }

	// RVA: 0x8E95AC8 Offset: 0x8E95AC8 VA: 0x8E95AC8
	internal static string convertToExtended(string contents) { }

	// RVA: 0x8E96020 Offset: 0x8E96020 VA: 0x8E96020
	public void .ctor() { }

	// RVA: 0x8E9609C Offset: 0x8E9609C VA: 0x8E9609C
	private static void .cctor() { }
}
