// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
public interface IMarker // TypeDefIndex: 43636
{

	// Properties
	public abstract double time { get; set; }
	public abstract TrackAsset parent { get; }

	// Methods

	//  Slot: 0
	public abstract double get_time();

	//  Slot: 1
	public abstract void set_time(double value);

	//  Slot: 2
	public abstract TrackAsset get_parent();

	//  Slot: 3
	public abstract void Initialize(TrackAsset parent);
}
