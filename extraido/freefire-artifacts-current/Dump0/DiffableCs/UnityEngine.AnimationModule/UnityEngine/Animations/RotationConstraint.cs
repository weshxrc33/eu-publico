// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[NativeHeader("Modules/Animation/Constraints/Constraint.bindings.h")]
[NativeHeader("Modules/Animation/Constraints/RotationConstraint.h")]
[RequireComponent]
public sealed class RotationConstraint : Behaviour, IConstraint, IConstraintInternal // TypeDefIndex: 43852
{

	// Properties
	public float weight { get; set; }
	public Vector3 rotationAtRest { get; set; }
	public Vector3 rotationOffset { get; set; }
	public Axis rotationAxis { get; set; }
	public bool constraintActive { get; set; }
	public bool locked { get; set; }
	public int sourceCount { get; }

	// Methods

	// RVA: 0x8D2E9D0 Offset: 0x8D2E9D0 VA: 0x8D2E9D0
	private void .ctor() { }

	// RVA: 0x8D2EA28 Offset: 0x8D2EA28 VA: 0x8D2EA28
	private static void Internal_Create(RotationConstraint self) { }

	// RVA: 0x8D2EA78 Offset: 0x8D2EA78 VA: 0x8D2EA78 Slot: 4
	public float get_weight() { }

	// RVA: 0x8D2EAC8 Offset: 0x8D2EAC8 VA: 0x8D2EAC8 Slot: 5
	public void set_weight(float value) { }

	// RVA: 0x8D2EB2C Offset: 0x8D2EB2C VA: 0x8D2EB2C
	public Vector3 get_rotationAtRest() { }

	// RVA: 0x8D2EBF4 Offset: 0x8D2EBF4 VA: 0x8D2EBF4
	public void set_rotationAtRest(Vector3 value) { }

	// RVA: 0x8D2ECCC Offset: 0x8D2ECCC VA: 0x8D2ECCC
	public Vector3 get_rotationOffset() { }

	// RVA: 0x8D2ED94 Offset: 0x8D2ED94 VA: 0x8D2ED94
	public void set_rotationOffset(Vector3 value) { }

	// RVA: 0x8D2EE6C Offset: 0x8D2EE6C VA: 0x8D2EE6C
	public Axis get_rotationAxis() { }

	// RVA: 0x8D2EEBC Offset: 0x8D2EEBC VA: 0x8D2EEBC
	public void set_rotationAxis(Axis value) { }

	// RVA: 0x8D2EF20 Offset: 0x8D2EF20 VA: 0x8D2EF20 Slot: 6
	public bool get_constraintActive() { }

	// RVA: 0x8D2EF70 Offset: 0x8D2EF70 VA: 0x8D2EF70 Slot: 7
	public void set_constraintActive(bool value) { }

	// RVA: 0x8D2EFD4 Offset: 0x8D2EFD4 VA: 0x8D2EFD4 Slot: 8
	public bool get_locked() { }

	// RVA: 0x8D2F024 Offset: 0x8D2F024 VA: 0x8D2F024 Slot: 9
	public void set_locked(bool value) { }

	// RVA: 0x8D2F088 Offset: 0x8D2F088 VA: 0x8D2F088 Slot: 10
	public int get_sourceCount() { }

	[FreeFunction("ConstraintBindings::GetSourceCount")]
	// RVA: 0x8D2F0D8 Offset: 0x8D2F0D8 VA: 0x8D2F0D8
	private static int GetSourceCountInternal(RotationConstraint self) { }

	[FreeFunction(Name = "ConstraintBindings::GetSources", HasExplicitThis = true)]
	// RVA: 0x8D2F128 Offset: 0x8D2F128 VA: 0x8D2F128 Slot: 11
	public void GetSources(List<ConstraintSource> sources) { }

	// RVA: 0x8D2F18C Offset: 0x8D2F18C VA: 0x8D2F18C Slot: 12
	public void SetSources(List<ConstraintSource> sources) { }

	[FreeFunction("ConstraintBindings::SetSources", ThrowsException = true)]
	// RVA: 0x8D2F23C Offset: 0x8D2F23C VA: 0x8D2F23C
	private static void SetSourcesInternal(RotationConstraint self, List<ConstraintSource> sources) { }

	// RVA: 0x8D2F2A0 Offset: 0x8D2F2A0 VA: 0x8D2F2A0 Slot: 13
	public int AddSource(ConstraintSource source) { }

	// RVA: 0x8D2F374 Offset: 0x8D2F374 VA: 0x8D2F374 Slot: 14
	public void RemoveSource(int index) { }

	[NativeName("RemoveSource")]
	// RVA: 0x8D2F560 Offset: 0x8D2F560 VA: 0x8D2F560
	private void RemoveSourceInternal(int index) { }

	// RVA: 0x8D2F5C4 Offset: 0x8D2F5C4 VA: 0x8D2F5C4 Slot: 15
	public ConstraintSource GetSource(int index) { }

	[NativeName("GetSource")]
	// RVA: 0x8D2F630 Offset: 0x8D2F630 VA: 0x8D2F630
	private ConstraintSource GetSourceInternal(int index) { }

	// RVA: 0x8D2F708 Offset: 0x8D2F708 VA: 0x8D2F708 Slot: 16
	public void SetSource(int index, ConstraintSource source) { }

	[NativeName("SetSource")]
	// RVA: 0x8D2F778 Offset: 0x8D2F778 VA: 0x8D2F778
	private void SetSourceInternal(int index, ConstraintSource source) { }

	// RVA: 0x8D2F3E0 Offset: 0x8D2F3E0 VA: 0x8D2F3E0
	private void ValidateSourceIndex(int index) { }

	// RVA: 0x8D2EB90 Offset: 0x8D2EB90 VA: 0x8D2EB90
	private void get_rotationAtRest_Injected(out Vector3 ret) { }

	// RVA: 0x8D2EC68 Offset: 0x8D2EC68 VA: 0x8D2EC68
	private void set_rotationAtRest_Injected(ref Vector3 value) { }

	// RVA: 0x8D2ED30 Offset: 0x8D2ED30 VA: 0x8D2ED30
	private void get_rotationOffset_Injected(out Vector3 ret) { }

	// RVA: 0x8D2EE08 Offset: 0x8D2EE08 VA: 0x8D2EE08
	private void set_rotationOffset_Injected(ref Vector3 value) { }

	// RVA: 0x8D2F310 Offset: 0x8D2F310 VA: 0x8D2F310 Slot: 17
	private int AddSource_Injected(ref ConstraintSource source) { }

	// RVA: 0x8D2F69C Offset: 0x8D2F69C VA: 0x8D2F69C
	private void GetSourceInternal_Injected(int index, out ConstraintSource ret) { }

	// RVA: 0x8D2F7E0 Offset: 0x8D2F7E0 VA: 0x8D2F7E0
	private void SetSourceInternal_Injected(int index, ref ConstraintSource source) { }
}
