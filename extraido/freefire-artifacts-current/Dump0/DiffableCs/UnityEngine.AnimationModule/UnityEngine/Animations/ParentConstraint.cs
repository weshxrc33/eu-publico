// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[NativeHeader("Modules/Animation/Constraints/ParentConstraint.h")]
[NativeHeader("Modules/Animation/Constraints/Constraint.bindings.h")]
[RequireComponent]
public sealed class ParentConstraint : Behaviour, IConstraint, IConstraintInternal // TypeDefIndex: 43855
{

	// Properties
	public float weight { get; set; }
	public bool constraintActive { get; set; }
	public bool locked { get; set; }
	public int sourceCount { get; }
	public Vector3 translationAtRest { get; set; }
	public Vector3 rotationAtRest { get; set; }
	public Vector3[] translationOffsets { get; set; }
	public Vector3[] rotationOffsets { get; set; }
	public Axis translationAxis { get; set; }
	public Axis rotationAxis { get; set; }

	// Methods

	// RVA: 0x8D316AC Offset: 0x8D316AC VA: 0x8D316AC
	private void .ctor() { }

	// RVA: 0x8D31704 Offset: 0x8D31704 VA: 0x8D31704
	private static void Internal_Create(ParentConstraint self) { }

	// RVA: 0x8D31754 Offset: 0x8D31754 VA: 0x8D31754 Slot: 4
	public float get_weight() { }

	// RVA: 0x8D317A4 Offset: 0x8D317A4 VA: 0x8D317A4 Slot: 5
	public void set_weight(float value) { }

	// RVA: 0x8D31808 Offset: 0x8D31808 VA: 0x8D31808 Slot: 6
	public bool get_constraintActive() { }

	// RVA: 0x8D31858 Offset: 0x8D31858 VA: 0x8D31858 Slot: 7
	public void set_constraintActive(bool value) { }

	// RVA: 0x8D318BC Offset: 0x8D318BC VA: 0x8D318BC Slot: 8
	public bool get_locked() { }

	// RVA: 0x8D3190C Offset: 0x8D3190C VA: 0x8D3190C Slot: 9
	public void set_locked(bool value) { }

	// RVA: 0x8D31970 Offset: 0x8D31970 VA: 0x8D31970 Slot: 10
	public int get_sourceCount() { }

	[FreeFunction("ConstraintBindings::GetSourceCount")]
	// RVA: 0x8D319C0 Offset: 0x8D319C0 VA: 0x8D319C0
	private static int GetSourceCountInternal(ParentConstraint self) { }

	// RVA: 0x8D31A10 Offset: 0x8D31A10 VA: 0x8D31A10
	public Vector3 get_translationAtRest() { }

	// RVA: 0x8D31AD8 Offset: 0x8D31AD8 VA: 0x8D31AD8
	public void set_translationAtRest(Vector3 value) { }

	// RVA: 0x8D31BB0 Offset: 0x8D31BB0 VA: 0x8D31BB0
	public Vector3 get_rotationAtRest() { }

	// RVA: 0x8D31C78 Offset: 0x8D31C78 VA: 0x8D31C78
	public void set_rotationAtRest(Vector3 value) { }

	// RVA: 0x8D31D50 Offset: 0x8D31D50 VA: 0x8D31D50
	public Vector3[] get_translationOffsets() { }

	// RVA: 0x8D31DA0 Offset: 0x8D31DA0 VA: 0x8D31DA0
	public void set_translationOffsets(Vector3[] value) { }

	// RVA: 0x8D31E04 Offset: 0x8D31E04 VA: 0x8D31E04
	public Vector3[] get_rotationOffsets() { }

	// RVA: 0x8D31E54 Offset: 0x8D31E54 VA: 0x8D31E54
	public void set_rotationOffsets(Vector3[] value) { }

	// RVA: 0x8D31EB8 Offset: 0x8D31EB8 VA: 0x8D31EB8
	public Axis get_translationAxis() { }

	// RVA: 0x8D31F08 Offset: 0x8D31F08 VA: 0x8D31F08
	public void set_translationAxis(Axis value) { }

	// RVA: 0x8D31F6C Offset: 0x8D31F6C VA: 0x8D31F6C
	public Axis get_rotationAxis() { }

	// RVA: 0x8D31FBC Offset: 0x8D31FBC VA: 0x8D31FBC
	public void set_rotationAxis(Axis value) { }

	// RVA: 0x8D32020 Offset: 0x8D32020 VA: 0x8D32020
	public Vector3 GetTranslationOffset(int index) { }

	// RVA: 0x8D32288 Offset: 0x8D32288 VA: 0x8D32288
	public void SetTranslationOffset(int index, Vector3 value) { }

	[NativeName("GetTranslationOffset")]
	// RVA: 0x8D32214 Offset: 0x8D32214 VA: 0x8D32214
	private Vector3 GetTranslationOffsetInternal(int index) { }

	[NativeName("SetTranslationOffset")]
	// RVA: 0x8D32310 Offset: 0x8D32310 VA: 0x8D32310
	private void SetTranslationOffsetInternal(int index, Vector3 value) { }

	// RVA: 0x8D32454 Offset: 0x8D32454 VA: 0x8D32454
	public Vector3 GetRotationOffset(int index) { }

	// RVA: 0x8D3253C Offset: 0x8D3253C VA: 0x8D3253C
	public void SetRotationOffset(int index, Vector3 value) { }

	[NativeName("GetRotationOffset")]
	// RVA: 0x8D324C8 Offset: 0x8D324C8 VA: 0x8D324C8
	private Vector3 GetRotationOffsetInternal(int index) { }

	[NativeName("SetRotationOffset")]
	// RVA: 0x8D325C4 Offset: 0x8D325C4 VA: 0x8D325C4
	private void SetRotationOffsetInternal(int index, Vector3 value) { }

	// RVA: 0x8D32094 Offset: 0x8D32094 VA: 0x8D32094
	private void ValidateSourceIndex(int index) { }

	[FreeFunction(Name = "ConstraintBindings::GetSources", HasExplicitThis = true)]
	// RVA: 0x8D32708 Offset: 0x8D32708 VA: 0x8D32708 Slot: 11
	public void GetSources(List<ConstraintSource> sources) { }

	// RVA: 0x8D3276C Offset: 0x8D3276C VA: 0x8D3276C Slot: 12
	public void SetSources(List<ConstraintSource> sources) { }

	[FreeFunction("ConstraintBindings::SetSources", ThrowsException = true)]
	// RVA: 0x8D3281C Offset: 0x8D3281C VA: 0x8D3281C
	private static void SetSourcesInternal(ParentConstraint self, List<ConstraintSource> sources) { }

	// RVA: 0x8D32880 Offset: 0x8D32880 VA: 0x8D32880 Slot: 13
	public int AddSource(ConstraintSource source) { }

	// RVA: 0x8D32954 Offset: 0x8D32954 VA: 0x8D32954 Slot: 14
	public void RemoveSource(int index) { }

	[NativeName("RemoveSource")]
	// RVA: 0x8D329C0 Offset: 0x8D329C0 VA: 0x8D329C0
	private void RemoveSourceInternal(int index) { }

	// RVA: 0x8D32A24 Offset: 0x8D32A24 VA: 0x8D32A24 Slot: 15
	public ConstraintSource GetSource(int index) { }

	[NativeName("GetSource")]
	// RVA: 0x8D32A90 Offset: 0x8D32A90 VA: 0x8D32A90
	private ConstraintSource GetSourceInternal(int index) { }

	// RVA: 0x8D32B68 Offset: 0x8D32B68 VA: 0x8D32B68 Slot: 16
	public void SetSource(int index, ConstraintSource source) { }

	[NativeName("SetSource")]
	// RVA: 0x8D32BD8 Offset: 0x8D32BD8 VA: 0x8D32BD8
	private void SetSourceInternal(int index, ConstraintSource source) { }

	// RVA: 0x8D31A74 Offset: 0x8D31A74 VA: 0x8D31A74
	private void get_translationAtRest_Injected(out Vector3 ret) { }

	// RVA: 0x8D31B4C Offset: 0x8D31B4C VA: 0x8D31B4C
	private void set_translationAtRest_Injected(ref Vector3 value) { }

	// RVA: 0x8D31C14 Offset: 0x8D31C14 VA: 0x8D31C14
	private void get_rotationAtRest_Injected(out Vector3 ret) { }

	// RVA: 0x8D31CEC Offset: 0x8D31CEC VA: 0x8D31CEC
	private void set_rotationAtRest_Injected(ref Vector3 value) { }

	// RVA: 0x8D3237C Offset: 0x8D3237C VA: 0x8D3237C
	private void GetTranslationOffsetInternal_Injected(int index, out Vector3 ret) { }

	// RVA: 0x8D323E8 Offset: 0x8D323E8 VA: 0x8D323E8
	private void SetTranslationOffsetInternal_Injected(int index, ref Vector3 value) { }

	// RVA: 0x8D32630 Offset: 0x8D32630 VA: 0x8D32630
	private void GetRotationOffsetInternal_Injected(int index, out Vector3 ret) { }

	// RVA: 0x8D3269C Offset: 0x8D3269C VA: 0x8D3269C
	private void SetRotationOffsetInternal_Injected(int index, ref Vector3 value) { }

	// RVA: 0x8D328F0 Offset: 0x8D328F0 VA: 0x8D328F0 Slot: 17
	private int AddSource_Injected(ref ConstraintSource source) { }

	// RVA: 0x8D32AFC Offset: 0x8D32AFC VA: 0x8D32AFC
	private void GetSourceInternal_Injected(int index, out ConstraintSource ret) { }

	// RVA: 0x8D32C40 Offset: 0x8D32C40 VA: 0x8D32C40
	private void SetSourceInternal_Injected(int index, ref ConstraintSource source) { }
}
