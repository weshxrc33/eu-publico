// Dll : zxing.unity.dll
// Namespace: ZXing
public class BarcodeReaderGeneric // TypeDefIndex: 42862
{

	// Fields
	private static readonly Func<LuminanceSource, Binarizer> defaultCreateBinarizer; // 0x0
	protected static readonly Func<byte[], int, int, RGBLuminanceSource.BitmapFormat, LuminanceSource> defaultCreateRGBLuminanceSource; // 0x8
	private Reader reader; // 0x10
	private readonly Func<byte[], int, int, RGBLuminanceSource.BitmapFormat, LuminanceSource> createRGBLuminanceSource; // 0x18
	private readonly Func<LuminanceSource, Binarizer> createBinarizer; // 0x20
	private bool usePreviousState; // 0x28
	private DecodingOptions options; // 0x30
	[CompilerGenerated]
	private Action<Result> ResultFound; // 0x38
	[CompilerGenerated]
	private bool <AutoRotate>k__BackingField; // 0x40

	// Properties
	public DecodingOptions Options { get; }
	protected Reader Reader { get; }
	public bool AutoRotate { get; set; }
	protected Func<LuminanceSource, Binarizer> CreateBinarizer { get; }

	// Methods

	// RVA: 0x8E4C674 Offset: 0x8E4C674 VA: 0x8E4C674 Slot: 4
	public DecodingOptions get_Options() { }

	// RVA: 0x8E4C764 Offset: 0x8E4C764 VA: 0x8E4C764
	protected Reader get_Reader() { }

	[CompilerGenerated]
	// RVA: 0x8E4C7EC Offset: 0x8E4C7EC VA: 0x8E4C7EC
	public bool get_AutoRotate() { }

	[CompilerGenerated]
	// RVA: 0x8E4C7F4 Offset: 0x8E4C7F4 VA: 0x8E4C7F4
	public void set_AutoRotate(bool value) { }

	// RVA: 0x8E4C7FC Offset: 0x8E4C7FC VA: 0x8E4C7FC
	protected Func<LuminanceSource, Binarizer> get_CreateBinarizer() { }

	// RVA: 0x8E4C1A8 Offset: 0x8E4C1A8 VA: 0x8E4C1A8
	public void .ctor(Reader reader, Func<LuminanceSource, Binarizer> createBinarizer, Func<byte[], int, int, RGBLuminanceSource.BitmapFormat, LuminanceSource> createRGBLuminanceSource) { }

	// RVA: 0x8E4C88C Offset: 0x8E4C88C VA: 0x8E4C88C Slot: 5
	public virtual Result Decode(LuminanceSource luminanceSource) { }

	// RVA: 0x8E4D340 Offset: 0x8E4D340 VA: 0x8E4D340
	protected void OnResultFound(Result result) { }

	// RVA: 0x8E4D35C Offset: 0x8E4D35C VA: 0x8E4D35C Slot: 6
	public Result Decode(byte[] rawRGB, int width, int height, RGBLuminanceSource.BitmapFormat format) { }

	// RVA: 0x8E4D3FC Offset: 0x8E4D3FC VA: 0x8E4D3FC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x8E4D53C Offset: 0x8E4D53C VA: 0x8E4D53C
	private void <get_Options>b__8_0(object o, EventArgs args) { }
}

// Dll : zxing.unity.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 42861
{

	// Fields
	public static readonly BarcodeReaderGeneric.<>c <>9; // 0x0

	// Methods

	// RVA: 0x8E4D544 Offset: 0x8E4D544 VA: 0x8E4D544
	private static void .cctor() { }

	// RVA: 0x8E4D5A8 Offset: 0x8E4D5A8 VA: 0x8E4D5A8
	public void .ctor() { }

	// RVA: 0x8E4D5B0 Offset: 0x8E4D5B0 VA: 0x8E4D5B0
	internal Binarizer <.cctor>b__39_0(LuminanceSource luminanceSource) { }

	// RVA: 0x8E4D618 Offset: 0x8E4D618 VA: 0x8E4D618
	internal LuminanceSource <.cctor>b__39_1(byte[] rawBytes, int width, int height, RGBLuminanceSource.BitmapFormat format) { }
}
