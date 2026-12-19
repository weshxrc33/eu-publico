// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[Serializable]
internal class AudioMixerProperties : PlayableBehaviour // TypeDefIndex: 43616
{

	// Fields
	[Range(0, 1)]
	public float volume; // 0x10
	[Range(-1, 1)]
	public float stereoPan; // 0x14
	[Range(0, 1)]
	public float spatialBlend; // 0x18

	// Methods

	// RVA: 0x8CF1A60 Offset: 0x8CF1A60 VA: 0x8CF1A60 Slot: 19
	public override void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x8CF1D40 Offset: 0x8CF1D40 VA: 0x8CF1D40
	public void .ctor() { }
}
