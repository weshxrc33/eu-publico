// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class ITFWriter : OneDimensionalCodeWriter // TypeDefIndex: 42976
{

	// Fields
	private static readonly int[] START_PATTERN; // 0x0
	private static readonly int[] END_PATTERN; // 0x8
	internal static int[][] PATTERNS; // 0x10
	private static readonly IList<BarcodeFormat> supportedWriteFormats; // 0x18

	// Properties
	protected override IList<BarcodeFormat> SupportedWriteFormats { get; }

	// Methods

	// RVA: 0x8E9E210 Offset: 0x8E9E210 VA: 0x8E9E210 Slot: 5
	protected override IList<BarcodeFormat> get_SupportedWriteFormats() { }

	// RVA: 0x8E9E28C Offset: 0x8E9E28C VA: 0x8E9E28C Slot: 6
	public override bool[] encode(string contents) { }

	// RVA: 0x8E9ECA0 Offset: 0x8E9ECA0 VA: 0x8E9ECA0
	public void .ctor() { }

	// RVA: 0x8E9ED0C Offset: 0x8E9ED0C VA: 0x8E9ED0C
	private static void .cctor() { }
}
