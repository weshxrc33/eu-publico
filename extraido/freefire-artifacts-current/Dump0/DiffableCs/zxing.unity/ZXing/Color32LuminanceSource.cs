// Dll : zxing.unity.dll
// Namespace: ZXing
public class Color32LuminanceSource : BaseLuminanceSource // TypeDefIndex: 42887
{

	// Methods

	// RVA: 0x8E542F8 Offset: 0x8E542F8 VA: 0x8E542F8
	public void .ctor(int width, int height) { }

	[CLSCompliant(false)]
	// RVA: 0x8E4C5E0 Offset: 0x8E4C5E0 VA: 0x8E4C5E0
	public void .ctor(Color32[] color32s, int width, int height) { }

	[CLSCompliant(false)]
	// RVA: 0x8E5437C Offset: 0x8E5437C VA: 0x8E5437C
	public void SetPixels(Color32[] color32s) { }

	// RVA: 0x8E544E8 Offset: 0x8E544E8 VA: 0x8E544E8 Slot: 10
	protected override LuminanceSource CreateLuminanceSource(byte[] newLuminances, int width, int height) { }
}
