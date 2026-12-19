// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Playables
public interface IPlayableAsset // TypeDefIndex: 42798
{

	// Properties
	public abstract double duration { get; }

	// Methods

	//  Slot: 0
	public abstract Playable CreatePlayable(PlayableGraph graph, GameObject owner);

	//  Slot: 1
	public abstract double get_duration();
}
