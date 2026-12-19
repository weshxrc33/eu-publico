// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[UsedByNativeCode]
[NativeHeader("Modules/Animation/Constraints/AimConstraint.h")]
[NativeHeader("Modules/Animation/Constraints/Constraint.bindings.h")]
[RequireComponent]
public sealed class AimConstraint : Behaviour, IConstraint, IConstraintInternal // TypeDefIndex: 43832
{

	// Properties
	public float weight { get; set; }
	public bool constraintActive { get; set; }
	public bool locked { get; set; }
	public Vector3 rotationAtRest { get; set; }
	public Vector3 rotationOffset { get; set; }
	public Axis rotationAxis { get; set; }
	public Vector3 aimVector { get; set; }
	public Vector3 upVector { get; set; }
	public Vector3 worldUpVector { get; set; }
	public Transform worldUpObject { get; set; }
	public AimConstraint.WorldUpType worldUpType { get; set; }
	public int sourceCount { get; }

	// Methods

	// RVA: 0x8D278DC Offset: 0x8D278DC VA: 0x8D278DC
	private void .ctor() { }

	// RVA: 0x8D27934 Offset: 0x8D27934 VA: 0x8D27934
	private static void Internal_Create(AimConstraint self) { }

	// RVA: 0x8D27984 Offset: 0x8D27984 VA: 0x8D27984 Slot: 4
	public float get_weight() { }

	// RVA: 0x8D279D4 Offset: 0x8D279D4 VA: 0x8D279D4 Slot: 5
	public void set_weight(float value) { }

	// RVA: 0x8D27A38 Offset: 0x8D27A38 VA: 0x8D27A38 Slot: 6
	public bool get_constraintActive() { }

	// RVA: 0x8D27A88 Offset: 0x8D27A88 VA: 0x8D27A88 Slot: 7
	public void set_constraintActive(bool value) { }

	// RVA: 0x8D27AEC Offset: 0x8D27AEC VA: 0x8D27AEC Slot: 8
	public bool get_locked() { }

	// RVA: 0x8D27B3C Offset: 0x8D27B3C VA: 0x8D27B3C Slot: 9
	public void set_locked(bool value) { }

	// RVA: 0x8D27BA0 Offset: 0x8D27BA0 VA: 0x8D27BA0
	public Vector3 get_rotationAtRest() { }

	// RVA: 0x8D27C68 Offset: 0x8D27C68 VA: 0x8D27C68
	public void set_rotationAtRest(Vector3 value) { }

	// RVA: 0x8D27D40 Offset: 0x8D27D40 VA: 0x8D27D40
	public Vector3 get_rotationOffset() { }

	// RVA: 0x8D27E08 Offset: 0x8D27E08 VA: 0x8D27E08
	public void set_rotationOffset(Vector3 value) { }

	// RVA: 0x8D27EE0 Offset: 0x8D27EE0 VA: 0x8D27EE0
	public Axis get_rotationAxis() { }

	// RVA: 0x8D27F30 Offset: 0x8D27F30 VA: 0x8D27F30
	public void set_rotationAxis(Axis value) { }

	// RVA: 0x8D27F94 Offset: 0x8D27F94 VA: 0x8D27F94
	public Vector3 get_aimVector() { }

	// RVA: 0x8D2805C Offset: 0x8D2805C VA: 0x8D2805C
	public void set_aimVector(Vector3 value) { }

	// RVA: 0x8D28134 Offset: 0x8D28134 VA: 0x8D28134
	public Vector3 get_upVector() { }

	// RVA: 0x8D281FC Offset: 0x8D281FC VA: 0x8D281FC
	public void set_upVector(Vector3 value) { }

	// RVA: 0x8D282D4 Offset: 0x8D282D4 VA: 0x8D282D4
	public Vector3 get_worldUpVector() { }

	// RVA: 0x8D2839C Offset: 0x8D2839C VA: 0x8D2839C
	public void set_worldUpVector(Vector3 value) { }

	// RVA: 0x8D28474 Offset: 0x8D28474 VA: 0x8D28474
	public Transform get_worldUpObject() { }

	// RVA: 0x8D284C4 Offset: 0x8D284C4 VA: 0x8D284C4
	public void set_worldUpObject(Transform value) { }

	// RVA: 0x8D28528 Offset: 0x8D28528 VA: 0x8D28528
	public AimConstraint.WorldUpType get_worldUpType() { }

	// RVA: 0x8D28578 Offset: 0x8D28578 VA: 0x8D28578
	public void set_worldUpType(AimConstraint.WorldUpType value) { }

	// RVA: 0x8D285DC Offset: 0x8D285DC VA: 0x8D285DC Slot: 10
	public int get_sourceCount() { }

	[FreeFunction("ConstraintBindings::GetSourceCount")]
	// RVA: 0x8D2862C Offset: 0x8D2862C VA: 0x8D2862C
	private static int GetSourceCountInternal(AimConstraint self) { }

	[FreeFunction(Name = "ConstraintBindings::GetSources", HasExplicitThis = true)]
	// RVA: 0x8D2867C Offset: 0x8D2867C VA: 0x8D2867C Slot: 11
	public void GetSources(List<ConstraintSource> sources) { }

	// RVA: 0x8D286E0 Offset: 0x8D286E0 VA: 0x8D286E0 Slot: 12
	public void SetSources(List<ConstraintSource> sources) { }

	[FreeFunction("ConstraintBindings::SetSources", ThrowsException = true)]
	// RVA: 0x8D28790 Offset: 0x8D28790 VA: 0x8D28790
	private static void SetSourcesInternal(AimConstraint self, List<ConstraintSource> sources) { }

	// RVA: 0x8D287F4 Offset: 0x8D287F4 VA: 0x8D287F4 Slot: 13
	public int AddSource(ConstraintSource source) { }

	// RVA: 0x8D288C8 Offset: 0x8D288C8 VA: 0x8D288C8 Slot: 14
	public void RemoveSource(int index) { }

	[NativeName("RemoveSource")]
	// RVA: 0x8D28AB4 Offset: 0x8D28AB4 VA: 0x8D28AB4
	private void RemoveSourceInternal(int index) { }

	// RVA: 0x8D28B18 Offset: 0x8D28B18 VA: 0x8D28B18 Slot: 15
	public ConstraintSource GetSource(int index) { }

	[NativeName("GetSource")]
	// RVA: 0x8D28B84 Offset: 0x8D28B84 VA: 0x8D28B84
	private ConstraintSource GetSourceInternal(int index) { }

	// RVA: 0x8D28C5C Offset: 0x8D28C5C VA: 0x8D28C5C Slot: 16
	public void SetSource(int index, ConstraintSource source) { }

	[NativeName("SetSource")]
	// RVA: 0x8D28CCC Offset: 0x8D28CCC VA: 0x8D28CCC
	private void SetSourceInternal(int index, ConstraintSource source) { }

	// RVA: 0x8D28934 Offset: 0x8D28934 VA: 0x8D28934
	private void ValidateSourceIndex(int index) { }

	// RVA: 0x8D27C04 Offset: 0x8D27C04 VA: 0x8D27C04
	private void get_rotationAtRest_Injected(out Vector3 ret) { }

	// RVA: 0x8D27CDC Offset: 0x8D27CDC VA: 0x8D27CDC
	private void set_rotationAtRest_Injected(ref Vector3 value) { }

	// RVA: 0x8D27DA4 Offset: 0x8D27DA4 VA: 0x8D27DA4
	private void get_rotationOffset_Injected(out Vector3 ret) { }

	// RVA: 0x8D27E7C Offset: 0x8D27E7C VA: 0x8D27E7C
	private void set_rotationOffset_Injected(ref Vector3 value) { }

	// RVA: 0x8D27FF8 Offset: 0x8D27FF8 VA: 0x8D27FF8
	private void get_aimVector_Injected(out Vector3 ret) { }

	// RVA: 0x8D280D0 Offset: 0x8D280D0 VA: 0x8D280D0
	private void set_aimVector_Injected(ref Vector3 value) { }

	// RVA: 0x8D28198 Offset: 0x8D28198 VA: 0x8D28198
	private void get_upVector_Injected(out Vector3 ret) { }

	// RVA: 0x8D28270 Offset: 0x8D28270 VA: 0x8D28270
	private void set_upVector_Injected(ref Vector3 value) { }

	// RVA: 0x8D28338 Offset: 0x8D28338 VA: 0x8D28338
	private void get_worldUpVector_Injected(out Vector3 ret) { }

	// RVA: 0x8D28410 Offset: 0x8D28410 VA: 0x8D28410
	private void set_worldUpVector_Injected(ref Vector3 value) { }

	// RVA: 0x8D28864 Offset: 0x8D28864 VA: 0x8D28864 Slot: 17
	private int AddSource_Injected(ref ConstraintSource source) { }

	// RVA: 0x8D28BF0 Offset: 0x8D28BF0 VA: 0x8D28BF0
	private void GetSourceInternal_Injected(int index, out ConstraintSource ret) { }

	// RVA: 0x8D28D34 Offset: 0x8D28D34 VA: 0x8D28D34
	private void SetSourceInternal_Injected(int index, ref ConstraintSource source) { }
}

// Dll : UnityEngine.AnimationModule.dll
// Namespace: 
public enum WorldUpType // TypeDefIndex: 43831
{

	// Fields
	public int value__; // 0x0
	public const AimConstraint.WorldUpType SceneUp = 0;
	public const AimConstraint.WorldUpType ObjectUp = 1;
	public const AimConstraint.WorldUpType ObjectRotationUp = 2;
	public const AimConstraint.WorldUpType Vector = 3;
	public const AimConstraint.WorldUpType None = 4;
}
