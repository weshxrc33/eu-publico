// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public interface IUGCTimelinePreviewEntity // TypeDefIndex: 33157
{

	// Methods

	//  Slot: 0
	public abstract bool Init(UGCRuntime ugcRuntime, string entityID);

	//  Slot: 1
	public abstract void Destroy();

	//  Slot: 2
	public abstract IUGCValue GetPreviewRepItemData(long propId);
}
