// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
public class ActivationControlPlayable : PlayableBehaviour // TypeDefIndex: 43652
{

	// Fields
	public GameObject gameObject; // 0x10
	public ActivationControlPlayable.PostPlaybackState postPlayback; // 0x18
	private ActivationControlPlayable.InitialState m_InitialState; // 0x1C

	// Methods

	// RVA: 0x8CF5A44 Offset: 0x8CF5A44 VA: 0x8CF5A44
	public static ScriptPlayable<ActivationControlPlayable> Create(PlayableGraph graph, GameObject gameObject, ActivationControlPlayable.PostPlaybackState postPlaybackState) { }

	// RVA: 0x8CFC0EC Offset: 0x8CFC0EC VA: 0x8CFC0EC Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x8CFC1A8 Offset: 0x8CFC1A8 VA: 0x8CFC1A8 Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x8CFC27C Offset: 0x8CFC27C VA: 0x8CFC27C Slot: 20
	public override void ProcessFrame(Playable playable, FrameData info, object userData) { }

	// RVA: 0x8CFC338 Offset: 0x8CFC338 VA: 0x8CFC338 Slot: 13
	public override void OnGraphStart(Playable playable) { }

	// RVA: 0x8CFC40C Offset: 0x8CFC40C VA: 0x8CFC40C Slot: 16
	public override void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x8CFC530 Offset: 0x8CFC530 VA: 0x8CFC530
	public void .ctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
public enum PostPlaybackState // TypeDefIndex: 43650
{

	// Fields
	public int value__; // 0x0
	public const ActivationControlPlayable.PostPlaybackState Active = 0;
	public const ActivationControlPlayable.PostPlaybackState Inactive = 1;
	public const ActivationControlPlayable.PostPlaybackState Revert = 2;
}

// Dll : Unity.Timeline.dll
// Namespace: 
private enum InitialState // TypeDefIndex: 43651
{

	// Fields
	public int value__; // 0x0
	public const ActivationControlPlayable.InitialState Unset = 0;
	public const ActivationControlPlayable.InitialState Active = 1;
	public const ActivationControlPlayable.InitialState Inactive = 2;
}
