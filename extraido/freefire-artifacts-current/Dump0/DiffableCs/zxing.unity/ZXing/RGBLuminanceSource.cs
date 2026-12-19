// Dll : zxing.unity.dll
// Namespace: ZXing
public class RGBLuminanceSource : BaseLuminanceSource // TypeDefIndex: 42885
{

	// Methods

	// RVA: 0x8E53530 Offset: 0x8E53530 VA: 0x8E53530
	protected void .ctor(int width, int height) { }

	// RVA: 0x8E4D6F4 Offset: 0x8E4D6F4 VA: 0x8E4D6F4
	public void .ctor(byte[] rgbRawBytes, int width, int height, RGBLuminanceSource.BitmapFormat bitmapFormat) { }

	// RVA: 0x8E538C0 Offset: 0x8E538C0 VA: 0x8E538C0 Slot: 10
	protected override LuminanceSource CreateLuminanceSource(byte[] newLuminances, int width, int height) { }

	// RVA: 0x8E53994 Offset: 0x8E53994 VA: 0x8E53994
	private static RGBLuminanceSource.BitmapFormat DetermineBitmapFormat(byte[] rgbRawBytes, int width, int height) { }

	// RVA: 0x8E535B4 Offset: 0x8E535B4 VA: 0x8E535B4
	protected void CalculateLuminance(byte[] rgbRawBytes, RGBLuminanceSource.BitmapFormat bitmapFormat) { }

	// RVA: 0x8E53FE4 Offset: 0x8E53FE4 VA: 0x8E53FE4
	private void CalculateLuminanceRGB565(byte[] rgb565RawData) { }

	// RVA: 0x8E53A90 Offset: 0x8E53A90 VA: 0x8E53A90
	private void CalculateLuminanceRGB24(byte[] rgbRawBytes) { }

	// RVA: 0x8E53B40 Offset: 0x8E53B40 VA: 0x8E53B40
	private void CalculateLuminanceBGR24(byte[] rgbRawBytes) { }

	// RVA: 0x8E53BF0 Offset: 0x8E53BF0 VA: 0x8E53BF0
	private void CalculateLuminanceRGB32(byte[] rgbRawBytes) { }

	// RVA: 0x8E53CA0 Offset: 0x8E53CA0 VA: 0x8E53CA0
	private void CalculateLuminanceBGR32(byte[] rgbRawBytes) { }

	// RVA: 0x8E53F08 Offset: 0x8E53F08 VA: 0x8E53F08
	private void CalculateLuminanceBGRA32(byte[] rgbRawBytes) { }

	// RVA: 0x8E53D50 Offset: 0x8E53D50 VA: 0x8E53D50
	private void CalculateLuminanceRGBA32(byte[] rgbRawBytes) { }

	// RVA: 0x8E53E2C Offset: 0x8E53E2C VA: 0x8E53E2C
	private void CalculateLuminanceARGB32(byte[] rgbRawBytes) { }

	// RVA: 0x8E540B0 Offset: 0x8E540B0 VA: 0x8E540B0
	private void CalculateLuminanceUYVY(byte[] uyvyRawBytes) { }

	// RVA: 0x8E54164 Offset: 0x8E54164 VA: 0x8E54164
	private void CalculateLuminanceYUYV(byte[] yuyvRawBytes) { }

	// RVA: 0x8E53A20 Offset: 0x8E53A20 VA: 0x8E53A20
	private void CalculateLuminanceGray16(byte[] gray16RawBytes) { }
}

// Dll : zxing.unity.dll
// Namespace: 
public enum BitmapFormat // TypeDefIndex: 42884
{

	// Fields
	public int value__; // 0x0
	public const RGBLuminanceSource.BitmapFormat Unknown = 0;
	public const RGBLuminanceSource.BitmapFormat Gray8 = 1;
	public const RGBLuminanceSource.BitmapFormat Gray16 = 2;
	public const RGBLuminanceSource.BitmapFormat RGB24 = 3;
	public const RGBLuminanceSource.BitmapFormat RGB32 = 4;
	public const RGBLuminanceSource.BitmapFormat ARGB32 = 5;
	public const RGBLuminanceSource.BitmapFormat BGR24 = 6;
	public const RGBLuminanceSource.BitmapFormat BGR32 = 7;
	public const RGBLuminanceSource.BitmapFormat BGRA32 = 8;
	public const RGBLuminanceSource.BitmapFormat RGB565 = 9;
	public const RGBLuminanceSource.BitmapFormat RGBA32 = 10;
	public const RGBLuminanceSource.BitmapFormat UYVY = 11;
	public const RGBLuminanceSource.BitmapFormat YUYV = 12;
}
