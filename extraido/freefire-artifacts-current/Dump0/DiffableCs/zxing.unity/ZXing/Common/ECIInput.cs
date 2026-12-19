// Dll : zxing.unity.dll
// Namespace: ZXing.Common
public interface ECIInput // TypeDefIndex: 43072
{

	// Properties
	public abstract int Length { get; }

	// Methods

	//  Slot: 0
	public abstract int get_Length();

	//  Slot: 1
	public abstract char charAt(int index);

	//  Slot: 2
	public abstract string subSequence(int start, int end);

	//  Slot: 3
	public abstract bool isECI(int index);

	//  Slot: 4
	public abstract int getECIValue(int index);
}
