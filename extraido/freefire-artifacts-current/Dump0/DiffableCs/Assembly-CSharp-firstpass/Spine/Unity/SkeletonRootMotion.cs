// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[HelpURL("")]
public class SkeletonRootMotion : SkeletonRootMotionBase // TypeDefIndex: 41955
{

	// Fields
	private const int DefaultAnimationTrackFlags = -1;
	public int animationTrackFlags; // 0x88
	private AnimationState animationState; // 0x90
	private Canvas canvas; // 0x98

	// Properties
	protected override float AdditionalScale { get; }

	// Methods

	// RVA: 0x1443130 Offset: 0x1443130 VA: 0x1443130 Slot: 8
	protected override float get_AdditionalScale() { }

	// RVA: 0x14431E4 Offset: 0x14431E4 VA: 0x14431E4 Slot: 4
	protected override void Reset() { }

	// RVA: 0x144320C Offset: 0x144320C VA: 0x144320C Slot: 5
	protected override void Start() { }

	// RVA: 0x14433B0 Offset: 0x14433B0 VA: 0x14433B0 Slot: 9
	protected override Vector2 CalculateAnimationsMovementDelta() { }

	// RVA: 0x14436AC Offset: 0x14436AC VA: 0x14436AC
	private void ApplyMixAlphaToDelta(ref Vector2 currentDelta, TrackEntry next, TrackEntry track) { }

	// RVA: 0x1443758 Offset: 0x1443758 VA: 0x1443758
	public void .ctor() { }
}
