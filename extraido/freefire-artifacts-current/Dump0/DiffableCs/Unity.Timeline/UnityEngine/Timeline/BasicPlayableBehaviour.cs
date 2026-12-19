// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[Obsolete("For best performance use PlayableAsset and PlayableBehaviour.")]
[Serializable]
public class BasicPlayableBehaviour : ScriptableObject, IPlayableAsset, IPlayableBehaviour // TypeDefIndex: 43653
{

	// Properties
	public virtual double duration { get; }
	public virtual IEnumerable<PlayableBinding> outputs { get; }

	// Methods

	// RVA: 0x8CFC540 Offset: 0x8CFC540 VA: 0x8CFC540 Slot: 14
	public virtual double get_duration() { }

	// RVA: 0x8CFC5BC Offset: 0x8CFC5BC VA: 0x8CFC5BC Slot: 15
	public virtual IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x8CFC638 Offset: 0x8CFC638 VA: 0x8CFC638 Slot: 16
	public virtual void OnGraphStart(Playable playable) { }

	// RVA: 0x8CFC63C Offset: 0x8CFC63C VA: 0x8CFC63C Slot: 17
	public virtual void OnGraphStop(Playable playable) { }

	// RVA: 0x8CFC640 Offset: 0x8CFC640 VA: 0x8CFC640 Slot: 18
	public virtual void OnPlayableCreate(Playable playable) { }

	// RVA: 0x8CFC644 Offset: 0x8CFC644 VA: 0x8CFC644 Slot: 19
	public virtual void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x8CFC648 Offset: 0x8CFC648 VA: 0x8CFC648 Slot: 20
	public virtual void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x8CFC64C Offset: 0x8CFC64C VA: 0x8CFC64C Slot: 21
	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x8CFC650 Offset: 0x8CFC650 VA: 0x8CFC650 Slot: 22
	public virtual void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x8CFC654 Offset: 0x8CFC654 VA: 0x8CFC654 Slot: 23
	public virtual void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	// RVA: 0x8CFC658 Offset: 0x8CFC658 VA: 0x8CFC658 Slot: 24
	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	// RVA: 0x8CFC708 Offset: 0x8CFC708 VA: 0x8CFC708
	public void .ctor() { }
}
