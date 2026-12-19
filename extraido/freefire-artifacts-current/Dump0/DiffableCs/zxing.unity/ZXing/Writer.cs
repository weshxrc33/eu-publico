// Dll : zxing.unity.dll
// Namespace: ZXing
public interface Writer // TypeDefIndex: 42889
{

	// Methods

	//  Slot: 0
	public abstract BitMatrix encode(string contents, BarcodeFormat format, int width, int height, IDictionary<EncodeHintType, object> hints);
}
