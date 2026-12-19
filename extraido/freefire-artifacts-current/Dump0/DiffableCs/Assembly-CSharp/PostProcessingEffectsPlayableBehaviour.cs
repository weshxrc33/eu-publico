// Dll : Assembly-CSharp.dll
// Namespace: 
public class PostProcessingEffectsPlayableBehaviour : PlayableBehaviour // TypeDefIndex: 288
{

	// Fields
	private List<PostEffectProfile> m_BlackWhites; // 0x10
	public GameObject TargetObject; // 0x18
	public bool tint; // 0x20
	public bool invert; // 0x21
	public float minInput; // 0x24
	public float maxInput; // 0x28

	// Methods

	// RVA: 0x1FD7F70 Offset: 0x1FD7F70 VA: 0x1FD7F70 Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x1FD8168 Offset: 0x1FD8168 VA: 0x1FD8168 Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x1FD82DC Offset: 0x1FD82DC VA: 0x1FD82DC Slot: 13
	public override void OnGraphStart(Playable playable) { }

	// RVA: 0x1FD8580 Offset: 0x1FD8580 VA: 0x1FD8580
	public void .ctor() { }
}
