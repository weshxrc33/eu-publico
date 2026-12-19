// Dll : zxing.unity.dll
// Namespace: ZXing
[CLSCompliant(false)]
public class BarcodeReader : BarcodeReaderGeneric // TypeDefIndex: 42860
{

	// Fields
	private static readonly Func<Color32[], int, int, LuminanceSource> defaultCreateLuminanceSource; // 0x0
	private readonly Func<Color32[], int, int, LuminanceSource> createLuminanceSource; // 0x48

	// Properties
	protected Func<Color32[], int, int, LuminanceSource> CreateLuminanceSource { get; }

	// Methods

	// RVA: 0x8E4BFE8 Offset: 0x8E4BFE8 VA: 0x8E4BFE8
	public void .ctor() { }

	// RVA: 0x8E4C090 Offset: 0x8E4C090 VA: 0x8E4C090
	public void .ctor(Reader reader, Func<Color32[], int, int, LuminanceSource> createLuminanceSource, Func<LuminanceSource, Binarizer> createBinarizer) { }

	// RVA: 0x8E4C098 Offset: 0x8E4C098 VA: 0x8E4C098
	public void .ctor(Reader reader, Func<Color32[], int, int, LuminanceSource> createLuminanceSource, Func<LuminanceSource, Binarizer> createBinarizer, Func<byte[], int, int, RGBLuminanceSource.BitmapFormat, LuminanceSource> createRGBLuminanceSource) { }

	// RVA: 0x8E4C2F0 Offset: 0x8E4C2F0 VA: 0x8E4C2F0
	protected Func<Color32[], int, int, LuminanceSource> get_CreateLuminanceSource() { }

	// RVA: 0x8E4C2F8 Offset: 0x8E4C2F8 VA: 0x8E4C2F8 Slot: 7
	public Result Decode(Color32[] rawColor32, int width, int height) { }

	// RVA: 0x8E4C3DC Offset: 0x8E4C3DC VA: 0x8E4C3DC
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 42859
{

	// Fields
	public static readonly BarcodeReader.<>c <>9; // 0x0

	// Methods

	// RVA: 0x8E4C4A8 Offset: 0x8E4C4A8 VA: 0x8E4C4A8
	private static void .cctor() { }

	// RVA: 0x8E4C50C Offset: 0x8E4C50C VA: 0x8E4C50C
	public void .ctor() { }

	// RVA: 0x8E4C514 Offset: 0x8E4C514 VA: 0x8E4C514
	internal LuminanceSource <.cctor>b__9_0(Color32[] rawColor32, int width, int height) { }
}
