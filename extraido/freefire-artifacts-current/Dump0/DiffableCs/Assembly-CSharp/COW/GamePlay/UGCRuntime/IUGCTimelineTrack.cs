// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCTimelineTrack // TypeDefIndex: 38490
{

	// Properties
	public abstract bool IsDisable { get; set; }

	// Methods

	//  Slot: 0
	public abstract bool Init(IUGCTimeLine timeLine, FKJIPCNKEHP res);

	//  Slot: 1
	public abstract GAEAOKPPCHL GetUGCTimelineTrackType();

	//  Slot: 2
	public abstract int GetUpdateOrder();

	//  Slot: 3
	public abstract int GetTrackId();

	//  Slot: 4
	public abstract List<IUGCTimelineTrack> GetChildTracks();

	//  Slot: 5
	public abstract void AddChildTrack(IUGCTimelineTrack track);

	//  Slot: 6
	public abstract void RevmeChildTrack(IUGCTimelineTrack track);

	//  Slot: 7
	public abstract void SetParentTrack(IUGCTimelineTrack track);

	//  Slot: 8
	public abstract IUGCTimelineTrack GetParentTrack();

	//  Slot: 9
	public abstract float GetStartTime();

	//  Slot: 10
	public abstract float GetEndTime();

	//  Slot: 11
	public abstract void OnStart();

	//  Slot: 12
	public abstract void OnEnd();

	//  Slot: 13
	public abstract bool IsActive();

	//  Slot: 14
	public abstract void Update();

	//  Slot: 15
	public abstract void Destroy();

	//  Slot: 16
	public abstract bool get_IsDisable();

	//  Slot: 17
	public abstract void set_IsDisable(bool value);

	//  Slot: 18
	public abstract void UpdateCurKeyFrame();

	//  Slot: 19
	public abstract void OnPlay();

	//  Slot: 20
	public abstract void OnPause();
}
