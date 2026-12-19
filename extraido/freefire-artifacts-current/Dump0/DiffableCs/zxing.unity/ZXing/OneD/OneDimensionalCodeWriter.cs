// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public abstract class OneDimensionalCodeWriter : Writer // TypeDefIndex: 42981
{

	// Fields
	private static readonly Regex NUMERIC; // 0x0
	private int defaultMargin; // 0x10

	// Properties
	protected abstract IList<BarcodeFormat> SupportedWriteFormats { get; }
	public int DefaultMargin { get; set; }

	// Methods

	//  Slot: 5
	protected abstract IList<BarcodeFormat> get_SupportedWriteFormats();

	//  Slot: 6
	public abstract bool[] encode(string contents);

	// RVA: 0x8EA5174 Offset: 0x8EA5174 VA: 0x8EA5174 Slot: 7
	public virtual bool[] encode(string contents, IDictionary<EncodeHintType, object> hints) { }

	// RVA: 0x8EA51AC Offset: 0x8EA51AC VA: 0x8EA51AC Slot: 8
	public virtual BitMatrix encode(string contents, BarcodeFormat format, int width, int height, IDictionary<EncodeHintType, object> hints) { }

	// RVA: 0x8EA5684 Offset: 0x8EA5684 VA: 0x8EA5684
	private static BitMatrix renderResult(bool[] code, int width, int height, int sidesMargin, bool noPadding) { }

	// RVA: 0x8E97D70 Offset: 0x8E97D70 VA: 0x8E97D70
	protected static void checkNumeric(string contents) { }

	// RVA: 0x8E97E60 Offset: 0x8E97E60 VA: 0x8E97E60
	protected static int appendPattern(bool[] target, int pos, int[] pattern, bool startColor) { }

	// RVA: 0x8EA5828 Offset: 0x8EA5828 VA: 0x8EA5828
	public int get_DefaultMargin() { }

	// RVA: 0x8EA5830 Offset: 0x8EA5830 VA: 0x8EA5830
	internal void set_DefaultMargin(int value) { }

	// RVA: 0x8E9608C Offset: 0x8E9608C VA: 0x8E9608C
	protected void .ctor() { }

	// RVA: 0x8EA5838 Offset: 0x8EA5838 VA: 0x8EA5838
	private static void .cctor() { }
}
