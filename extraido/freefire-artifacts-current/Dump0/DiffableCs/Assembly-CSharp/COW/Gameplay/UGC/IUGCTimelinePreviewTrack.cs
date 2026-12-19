// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public interface IUGCTimelinePreviewTrack // TypeDefIndex: 33158
{

	// Methods

	//  Slot: 0
	public abstract void Init(UGCTimelinePreviewMgr previewMgr, IUGCTimelineTrack track);

	//  Slot: 1
	public abstract IUGCTimelineTrack GetTrack();

	//  Slot: 2
	public abstract bool TryRestoreTrackControlValue(float lastPlayProgress);

	//  Slot: 3
	public abstract void Destroy();
}
