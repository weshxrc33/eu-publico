// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip
public interface ITaggedData // TypeDefIndex: 1210
{

	// Properties
	public abstract short TagID { get; }

	// Methods

	//  Slot: 0
	public abstract short get_TagID();

	//  Slot: 1
	public abstract void SetData(byte[] data, int offset, int count);

	//  Slot: 2
	public abstract byte[] GetData();
}
