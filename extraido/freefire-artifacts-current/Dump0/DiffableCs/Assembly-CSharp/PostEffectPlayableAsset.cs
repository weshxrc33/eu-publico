// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PostEffectPlayableAsset : PlayableAsset // TypeDefIndex: 282
{

	// Fields
	[Header("BlackWhite")]
	public BlackWhiteOverrideSettings blackWhiteOverrideSetting; // 0x18
	[Header("Distort")]
	[Tooltip("Override distort on/off state")]
	public DistortOverrideSettings distortOverrideSetting; // 0x20

	// Methods

	// RVA: 0x1FD707C Offset: 0x1FD707C VA: 0x1FD707C Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x1FD74D0 Offset: 0x1FD74D0 VA: 0x1FD74D0
	private void UpdateEffectParams(float overrideWeight, PostEffectManager activeMng) { }

	// RVA: 0x1FD7604 Offset: 0x1FD7604 VA: 0x1FD7604
	private void OnEffectEnd(PostEffectManager activeMng) { }

	// RVA: 0x1FD76C0 Offset: 0x1FD76C0 VA: 0x1FD76C0
	public void .ctor() { }
}
