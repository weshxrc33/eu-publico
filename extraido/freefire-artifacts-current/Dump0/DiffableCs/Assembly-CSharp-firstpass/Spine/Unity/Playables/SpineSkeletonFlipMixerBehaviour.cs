// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity.Playables
public class SpineSkeletonFlipMixerBehaviour : PlayableBehaviour // TypeDefIndex: 42034
{

	// Fields
	private float originalScaleX; // 0x10
	private float originalScaleY; // 0x14
	private float baseScaleX; // 0x18
	private float baseScaleY; // 0x1C
	private SpinePlayableHandleBase playableHandle; // 0x20
	private bool m_FirstFrameHappened; // 0x28

	// Methods

	// RVA: 0x145F2E4 Offset: 0x145F2E4 VA: 0x145F2E4 Slot: 20
	public override void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	// RVA: 0x145F738 Offset: 0x145F738 VA: 0x145F738
	public void SetSkeletonScaleFromFlip(Skeleton skeleton, bool flipX, bool flipY) { }

	// RVA: 0x145F76C Offset: 0x145F76C VA: 0x145F76C Slot: 14
	public override void OnGraphStop(Playable playable) { }

	// RVA: 0x145F84C Offset: 0x145F84C VA: 0x145F84C
	public void .ctor() { }
}
