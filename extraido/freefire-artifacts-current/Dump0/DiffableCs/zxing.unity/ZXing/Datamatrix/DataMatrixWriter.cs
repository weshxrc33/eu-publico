// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix
public sealed class DataMatrixWriter : Writer // TypeDefIndex: 43032
{

	// Methods

	// RVA: 0x8EC6238 Offset: 0x8EC6238 VA: 0x8EC6238 Slot: 4
	public BitMatrix encode(string contents, BarcodeFormat format, int width, int height, IDictionary<EncodeHintType, object> hints) { }

	// RVA: 0x8EC7B18 Offset: 0x8EC7B18 VA: 0x8EC7B18
	private static BitMatrix encodeLowLevel(DefaultPlacement placement, SymbolInfo symbolInfo, int width, int height, int margin, bool noPadding) { }

	// RVA: 0x8EC7E48 Offset: 0x8EC7E48 VA: 0x8EC7E48
	private static BitMatrix convertByteMatrixToBitMatrix(ByteMatrix matrix, int reqWidth, int reqHeight, int margin, bool noPadding) { }

	// RVA: 0x8EC8058 Offset: 0x8EC8058 VA: 0x8EC8058
	public void .ctor() { }
}
