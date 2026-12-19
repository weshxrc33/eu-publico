// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface ICSVDataMap // TypeDefIndex: 38996
{

	// Properties
	public abstract ResourceID ResourceID { get; set; }
	public abstract int Count { get; }

	// Methods

	//  Slot: 0
	public abstract ResourceID get_ResourceID();

	//  Slot: 1
	public abstract void set_ResourceID(ResourceID value);

	//  Slot: 2
	public abstract int get_Count();

	//  Slot: 3
	public abstract void Clear();

	//  Slot: 4
	public abstract void SyncLoad();

	//  Slot: 5
	public abstract void AsyncLoad();

	//  Slot: 6
	public abstract void UnLoad();
}
