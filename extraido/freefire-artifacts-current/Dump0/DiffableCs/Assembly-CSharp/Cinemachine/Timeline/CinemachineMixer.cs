// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine.Timeline
internal sealed class CinemachineMixer : PlayableBehaviour // TypeDefIndex: 1504
{

	// Fields
	private CinemachineBrain mBrain; // 0x10
	private int mBrainOverrideId; // 0x18
	private bool mPlaying; // 0x1C
	private float mLastOverrideFrame; // 0x20

	// Methods

	// RVA: 0x20FD0F8 Offset: 0x20FD0F8 VA: 0x20FD0F8 Slot: 16
	public override void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x20FD1C8 Offset: 0x20FD1C8 VA: 0x20FD1C8 Slot: 19
	public override void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x20FD1FC Offset: 0x20FD1FC VA: 0x20FD1FC Slot: 20
	public override void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	// RVA: 0x20FD804 Offset: 0x20FD804 VA: 0x20FD804
	private float GetDeltaTime(float deltaTime) { }

	// RVA: 0x20FD904 Offset: 0x20FD904 VA: 0x20FD904
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct ClipInfo // TypeDefIndex: 1503
{

	// Fields
	public ICinemachineCamera vcam; // 0x0
	public float weight; // 0x8
	public double localTime; // 0x10
	public double duration; // 0x18
}
