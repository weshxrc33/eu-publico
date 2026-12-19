// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal interface ICurvesOwner // TypeDefIndex: 43594
{

	// Properties
	public abstract AnimationClip curves { get; }
	public abstract bool hasCurves { get; }
	public abstract double duration { get; }
	public abstract string defaultCurvesName { get; }
	public abstract Object asset { get; }
	public abstract Object assetOwner { get; }
	public abstract TrackAsset targetTrack { get; }

	// Methods

	//  Slot: 0
	public abstract AnimationClip get_curves();

	//  Slot: 1
	public abstract bool get_hasCurves();

	//  Slot: 2
	public abstract double get_duration();

	//  Slot: 3
	public abstract void CreateCurves(string curvesClipName);

	//  Slot: 4
	public abstract string get_defaultCurvesName();

	//  Slot: 5
	public abstract Object get_asset();

	//  Slot: 6
	public abstract Object get_assetOwner();

	//  Slot: 7
	public abstract TrackAsset get_targetTrack();
}
