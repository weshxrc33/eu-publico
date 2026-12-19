// Dll : zxing.unity.dll
// Namespace: ZXing
public interface Reader // TypeDefIndex: 42878
{

	// Methods

	//  Slot: 0
	public abstract Result decode(BinaryBitmap image, IDictionary<DecodeHintType, object> hints);

	//  Slot: 1
	public abstract void reset();
}
