// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
public class TimelineAudioPlayBehaviour : PlayableBehaviour // TypeDefIndex: 32692
{

	// Fields
	public string SoundID; // 0x10
	public string AudioSourceID; // 0x18
	public int AudioMixerGroup; // 0x20
	public bool IsAuto3D; // 0x24
	public bool SeekOnLoop; // 0x25
	public GameObject Emitter; // 0x28
	private uint m_PlayingID; // 0x30
	private double m_PreviousTime; // 0x38

	// Methods

	// RVA: 0x56D9BB0 Offset: 0x56D9BB0 VA: 0x56D9BB0 Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x56DA01C Offset: 0x56DA01C VA: 0x56DA01C Slot: 19
	public override void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x56DA120 Offset: 0x56DA120 VA: 0x56DA120 Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x56D9F40 Offset: 0x56D9F40 VA: 0x56D9F40
	private void SeekTimelineAudio(float timelineTime) { }

	// RVA: 0x56DA220 Offset: 0x56DA220 VA: 0x56DA220
	public void .ctor() { }

	// RVA: 0x56DA230 Offset: 0x56DA230 VA: 0x56DA230
	public void <>iFixBaseProxy_OnBehaviourPlay(Playable P0, FrameData P1) { }

	// RVA: 0x56DA264 Offset: 0x56DA264 VA: 0x56DA264
	public void <>iFixBaseProxy_PrepareFrame(Playable P0, FrameData P1) { }

	// RVA: 0x56DA298 Offset: 0x56DA298 VA: 0x56DA298
	public void <>iFixBaseProxy_OnBehaviourPause(Playable P0, FrameData P1) { }
}
