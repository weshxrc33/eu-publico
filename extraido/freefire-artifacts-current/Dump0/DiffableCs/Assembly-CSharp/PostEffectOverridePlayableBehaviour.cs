// Dll : Assembly-CSharp.dll
// Namespace: 
public class PostEffectOverridePlayableBehaviour : PlayableBehaviour // TypeDefIndex: 285
{

	// Fields
	public bool enableBlackWhite; // 0x10
	public bool tint; // 0x11
	public float minInput; // 0x14
	public float maxInput; // 0x18
	public UpdateParamsDelegate UpdateEffectParams; // 0x20
	public OnEffectEndDelegate OnEffectEnd; // 0x28
	private PostEffectManager _cachedManager; // 0x30

	// Methods

	// RVA: 0x1FD7910 Offset: 0x1FD7910 VA: 0x1FD7910 Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x1FD7914 Offset: 0x1FD7914 VA: 0x1FD7914 Slot: 20
	public override void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	// RVA: 0x1FD7A6C Offset: 0x1FD7A6C VA: 0x1FD7A6C Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x1FD7AB4 Offset: 0x1FD7AB4 VA: 0x1FD7AB4 Slot: 16
	public override void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x1FD7CC0 Offset: 0x1FD7CC0 VA: 0x1FD7CC0
	public void .ctor() { }
}
