// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
public sealed class QRCodeDecoderMetaData // TypeDefIndex: 42904
{

	// Fields
	private readonly bool mirrored; // 0x10
	private readonly int dataMask; // 0x14

	// Properties
	public bool IsMirrored { get; }
	public int DataMask { get; }

	// Methods

	// RVA: 0x8E59E48 Offset: 0x8E59E48 VA: 0x8E59E48
	public void .ctor(bool mirrored, int dataMask) { }

	// RVA: 0x8E5B8D4 Offset: 0x8E5B8D4 VA: 0x8E5B8D4
	public bool get_IsMirrored() { }

	// RVA: 0x8E5B8DC Offset: 0x8E5B8DC VA: 0x8E5B8DC
	public int get_DataMask() { }

	// RVA: 0x8E55238 Offset: 0x8E55238 VA: 0x8E55238
	public void applyMirroredCorrection(ResultPoint[] points) { }
}
