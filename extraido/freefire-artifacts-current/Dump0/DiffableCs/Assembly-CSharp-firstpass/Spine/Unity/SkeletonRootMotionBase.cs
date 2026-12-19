// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
public abstract class SkeletonRootMotionBase : MonoBehaviour // TypeDefIndex: 41956
{

	// Fields
	[SerializeField]
	[SpineBone("", "", true, false)]
	protected string rootMotionBoneName; // 0x20
	public bool transformPositionX; // 0x28
	public bool transformPositionY; // 0x29
	public float rootMotionScaleX; // 0x2C
	public float rootMotionScaleY; // 0x30
	public float rootMotionTranslateXPerY; // 0x34
	public float rootMotionTranslateYPerX; // 0x38
	[Header("Optional")]
	public Rigidbody2D rigidBody2D; // 0x40
	public Rigidbody rigidBody; // 0x48
	protected ISkeletonComponent skeletonComponent; // 0x50
	protected Bone rootMotionBone; // 0x58
	protected int rootMotionBoneIndex; // 0x60
	protected List<Bone> topLevelBones; // 0x68
	protected Vector2 initialOffset; // 0x70
	protected Vector2 tempSkeletonDisplacement; // 0x78
	protected Vector2 rigidbodyDisplacement; // 0x80

	// Properties
	public bool UsesRigidbody { get; }
	protected virtual float AdditionalScale { get; }

	// Methods

	// RVA: 0x1443764 Offset: 0x1443764 VA: 0x1443764
	public bool get_UsesRigidbody() { }

	// RVA: 0x1442738 Offset: 0x1442738 VA: 0x1442738 Slot: 4
	protected virtual void Reset() { }

	// RVA: 0x144296C Offset: 0x144296C VA: 0x144296C Slot: 5
	protected virtual void Start() { }

	// RVA: 0x1443FD0 Offset: 0x1443FD0 VA: 0x1443FD0 Slot: 6
	protected virtual void FixedUpdate() { }

	// RVA: 0x1444454 Offset: 0x1444454 VA: 0x1444454 Slot: 7
	protected virtual void OnDisable() { }

	// RVA: 0x1443830 Offset: 0x1443830 VA: 0x1443830
	protected void FindRigidbodyComponent() { }

	// RVA: 0x14444B8 Offset: 0x14444B8 VA: 0x14444B8 Slot: 8
	protected virtual float get_AdditionalScale() { }

	//  Slot: 9
	protected abstract Vector2 CalculateAnimationsMovementDelta();

	// RVA: 0x1443CF8 Offset: 0x1443CF8 VA: 0x1443CF8
	public void SetRootMotionBone(string name) { }

	// RVA: 0x1442F1C Offset: 0x1442F1C VA: 0x1442F1C
	public Vector2 GetAnimationRootMotion(float startTime, float endTime, Animation animation) { }

	// RVA: 0x14444C0 Offset: 0x14444C0 VA: 0x14444C0
	private Vector2 GetTimelineMovementDelta(float startTime, float endTime, TranslateTimeline timeline, Animation animation) { }

	// RVA: 0x1443A44 Offset: 0x1443A44 VA: 0x1443A44
	private void GatherTopLevelBones() { }

	// RVA: 0x1444614 Offset: 0x1444614 VA: 0x1444614
	private void HandleUpdateLocal(ISkeletonAnimation animatedSkeletonComponent) { }

	// RVA: 0x1444750 Offset: 0x1444750 VA: 0x1444750
	private void ApplyRootMotion(Vector2 skeletonDelta, Vector2 parentBoneScale) { }

	// RVA: 0x14441F0 Offset: 0x14441F0 VA: 0x14441F0
	private Vector2 GetScaleAffectingRootMotion(out Vector2 parentBoneScale) { }

	// RVA: 0x14446DC Offset: 0x14446DC VA: 0x14446DC
	private Vector2 GetSkeletonSpaceMovementDelta(Vector2 boneLocalDelta, out Vector2 parentBoneScale) { }

	// RVA: 0x1444948 Offset: 0x1444948 VA: 0x1444948
	private void SetEffectiveBoneOffsetsTo(Vector2 displacementSkeletonSpace, Vector2 parentBoneScale) { }

	// RVA: 0x14443DC Offset: 0x14443DC VA: 0x14443DC
	private void ClearEffectiveBoneOffsets(Vector2 parentBoneScale) { }

	// RVA: 0x1443030 Offset: 0x1443030 VA: 0x1443030
	protected void .ctor() { }
}
