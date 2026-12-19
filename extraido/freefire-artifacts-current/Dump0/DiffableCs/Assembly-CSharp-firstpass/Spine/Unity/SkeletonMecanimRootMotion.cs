// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[HelpURL("")]
public class SkeletonMecanimRootMotion : SkeletonRootMotionBase // TypeDefIndex: 41954
{

	// Fields
	private const int DefaultMecanimLayerFlags = -1;
	public int mecanimLayerFlags; // 0x88
	protected Vector2 movementDelta; // 0x8C
	private SkeletonMecanim skeletonMecanim; // 0x98

	// Properties
	public SkeletonMecanim SkeletonMecanim { get; }

	// Methods

	// RVA: 0x144262C Offset: 0x144262C VA: 0x144262C
	public SkeletonMecanim get_SkeletonMecanim() { }

	// RVA: 0x1442710 Offset: 0x1442710 VA: 0x1442710 Slot: 4
	protected override void Reset() { }

	// RVA: 0x144273C Offset: 0x144273C VA: 0x144273C Slot: 5
	protected override void Start() { }

	// RVA: 0x1442DD0 Offset: 0x1442DD0 VA: 0x1442DD0
	private void OnClipApplied(Animation animation, int layerIndex, float weight, float time, float lastTime, bool playsBackward) { }

	// RVA: 0x1442FB4 Offset: 0x1442FB4 VA: 0x1442FB4 Slot: 9
	protected override Vector2 CalculateAnimationsMovementDelta() { }

	// RVA: 0x1443024 Offset: 0x1443024 VA: 0x1443024
	public void .ctor() { }
}
