// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
public class ActivateBasedOnFlipDirection : MonoBehaviour // TypeDefIndex: 41975
{

	// Fields
	public SkeletonRenderer skeletonRenderer; // 0x20
	public GameObject activeOnNormalX; // 0x28
	public GameObject activeOnFlippedX; // 0x30
	private HingeJoint2D[] jointsNormalX; // 0x38
	private HingeJoint2D[] jointsFlippedX; // 0x40
	private ISkeletonComponent skeletonComponent; // 0x48
	private bool wasFlippedXBefore; // 0x50

	// Methods

	// RVA: 0x144EA7C Offset: 0x144EA7C VA: 0x144EA7C
	private void Start() { }

	// RVA: 0x144EB90 Offset: 0x144EB90 VA: 0x144EB90
	private void FixedUpdate() { }

	// RVA: 0x144EC88 Offset: 0x144EC88 VA: 0x144EC88
	private void HandleFlip(bool isFlippedX) { }

	// RVA: 0x144ED44 Offset: 0x144ED44 VA: 0x144ED44
	private void ResetJointPositions(HingeJoint2D[] joints) { }

	// RVA: 0x144EE00 Offset: 0x144EE00 VA: 0x144EE00
	private void CompensateMovementAfterFlipX(Transform toActivate, Transform toDeactivate) { }

	// RVA: 0x144EED4 Offset: 0x144EED4 VA: 0x144EED4
	public void .ctor() { }
}
