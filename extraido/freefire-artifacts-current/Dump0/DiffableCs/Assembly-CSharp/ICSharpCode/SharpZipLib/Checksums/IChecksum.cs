// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Checksums
public interface IChecksum // TypeDefIndex: 1252
{

	// Properties
	public abstract long Value { get; }

	// Methods

	//  Slot: 0
	public abstract long get_Value();

	//  Slot: 1
	public abstract void Reset();

	//  Slot: 2
	public abstract void Update(int value);

	//  Slot: 3
	public abstract void Update(byte[] buffer);

	//  Slot: 4
	public abstract void Update(byte[] buffer, int offset, int count);
}
