// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
public class TimelineEmoteAudioPlayBehaviour : PlayableBehaviour // TypeDefIndex: 32697
{

	// Fields
	public string SoundID; // 0x10
	public bool SeekOnLoop; // 0x18
	public GameObject Emitter; // 0x20
	private uint m_EmotePlayingID; // 0x28
	private double m_PreviousTime; // 0x30

	// Methods

	// RVA: 0x56DAC7C Offset: 0x56DAC7C VA: 0x56DAC7C Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x56DB360 Offset: 0x56DB360 VA: 0x56DB360
	private ResourceID ResolveTimelineEmoteResourceId(Player ownerPlayer) { }

	// RVA: 0x56DB194 Offset: 0x56DB194 VA: 0x56DB194
	private Player ResolveEmitterOwnerPlayer(GameObject emitter) { }

	// RVA: 0x56DB59C Offset: 0x56DB59C VA: 0x56DB59C Slot: 19
	public override void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x56DB6E0 Offset: 0x56DB6E0 VA: 0x56DB6E0 Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x56DB964 Offset: 0x56DB964 VA: 0x56DB964
	public void StopEmoteSound() { }

	// RVA: 0x56DB9FC Offset: 0x56DB9FC VA: 0x56DB9FC
	public void .ctor() { }

	// RVA: 0x56DBA04 Offset: 0x56DBA04 VA: 0x56DBA04
	public void <>iFixBaseProxy_OnBehaviourPlay(Playable P0, FrameData P1) { }

	// RVA: 0x56DBA38 Offset: 0x56DBA38 VA: 0x56DBA38
	public void <>iFixBaseProxy_PrepareFrame(Playable P0, FrameData P1) { }

	// RVA: 0x56DBA6C Offset: 0x56DBA6C VA: 0x56DBA6C
	public void <>iFixBaseProxy_OnBehaviourPause(Playable P0, FrameData P1) { }
}
