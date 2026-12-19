// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public interface IUGCTimelineEditorManager // TypeDefIndex: 33154
{

	// Properties
	public abstract List<IUGCTimelineEditorTrackBaseWarp> Tracks { get; }
	public abstract string Name { get; }
	public abstract string AssetID { get; }
	public abstract float Duration { get; }
	public abstract int FrameRate { get; }
	public abstract int Mode { get; }
	public abstract float Zoom { get; }
	public abstract int Unit { get; }

	// Methods

	//  Slot: 0
	public abstract List<IUGCTimelineEditorTrackBaseWarp> get_Tracks();

	//  Slot: 1
	public abstract string get_Name();

	//  Slot: 2
	public abstract string get_AssetID();

	//  Slot: 3
	public abstract float get_Duration();

	//  Slot: 4
	public abstract int get_FrameRate();

	//  Slot: 5
	public abstract int get_Mode();

	//  Slot: 6
	public abstract float get_Zoom();

	//  Slot: 7
	public abstract int get_Unit();

	//  Slot: 8
	public abstract bool Serialized();

	//  Slot: 9
	public abstract void Deserialize();

	//  Slot: 10
	public abstract void Load(AEDLBHLOOGD editorAsset, CGIAJEFBIAM runtimeAsset);

	//  Slot: 11
	public abstract void UnLoad();

	//  Slot: 12
	public abstract void Destroy();

	//  Slot: 13
	public abstract void Play();

	//  Slot: 14
	public abstract void SlowGoToTime(float newTime);

	//  Slot: 15
	public abstract void Stop();

	//  Slot: 16
	public abstract void Pause();

	//  Slot: 17
	public abstract bool HasTrack(string entityID);
}
