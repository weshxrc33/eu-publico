// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[NativeHeader("Modules/Animation/Constraints/Constraint.bindings.h")]
[RequireComponent]
[UsedByNativeCode("Modules/Animation/Constraints/ScaleConstraint.h")]
public sealed class ScaleConstraint : Behaviour, IConstraint, IConstraintInternal // TypeDefIndex: 43853
{

	// Properties
	public float weight { get; set; }
	public Vector3 scaleAtRest { get; set; }
	public Vector3 scaleOffset { get; set; }
	public Axis scalingAxis { get; set; }
	public bool constraintActive { get; set; }
	public bool locked { get; set; }
	public int sourceCount { get; }

	// Methods

	// RVA: 0x8D2F84C Offset: 0x8D2F84C VA: 0x8D2F84C
	private void .ctor() { }

	// RVA: 0x8D2F8A4 Offset: 0x8D2F8A4 VA: 0x8D2F8A4
	private static void Internal_Create(ScaleConstraint self) { }

	// RVA: 0x8D2F8F4 Offset: 0x8D2F8F4 VA: 0x8D2F8F4 Slot: 4
	public float get_weight() { }

	// RVA: 0x8D2F944 Offset: 0x8D2F944 VA: 0x8D2F944 Slot: 5
	public void set_weight(float value) { }

	// RVA: 0x8D2F9A8 Offset: 0x8D2F9A8 VA: 0x8D2F9A8
	public Vector3 get_scaleAtRest() { }

	// RVA: 0x8D2FA70 Offset: 0x8D2FA70 VA: 0x8D2FA70
	public void set_scaleAtRest(Vector3 value) { }

	// RVA: 0x8D2FB48 Offset: 0x8D2FB48 VA: 0x8D2FB48
	public Vector3 get_scaleOffset() { }

	// RVA: 0x8D2FC10 Offset: 0x8D2FC10 VA: 0x8D2FC10
	public void set_scaleOffset(Vector3 value) { }

	// RVA: 0x8D2FCE8 Offset: 0x8D2FCE8 VA: 0x8D2FCE8
	public Axis get_scalingAxis() { }

	// RVA: 0x8D2FD38 Offset: 0x8D2FD38 VA: 0x8D2FD38
	public void set_scalingAxis(Axis value) { }

	// RVA: 0x8D2FD9C Offset: 0x8D2FD9C VA: 0x8D2FD9C Slot: 6
	public bool get_constraintActive() { }

	// RVA: 0x8D2FDEC Offset: 0x8D2FDEC VA: 0x8D2FDEC Slot: 7
	public void set_constraintActive(bool value) { }

	// RVA: 0x8D2FE50 Offset: 0x8D2FE50 VA: 0x8D2FE50 Slot: 8
	public bool get_locked() { }

	// RVA: 0x8D2FEA0 Offset: 0x8D2FEA0 VA: 0x8D2FEA0 Slot: 9
	public void set_locked(bool value) { }

	// RVA: 0x8D2FF04 Offset: 0x8D2FF04 VA: 0x8D2FF04 Slot: 10
	public int get_sourceCount() { }

	[FreeFunction("ConstraintBindings::GetSourceCount")]
	// RVA: 0x8D2FF54 Offset: 0x8D2FF54 VA: 0x8D2FF54
	private static int GetSourceCountInternal(ScaleConstraint self) { }

	[FreeFunction(Name = "ConstraintBindings::GetSources", HasExplicitThis = true)]
	// RVA: 0x8D2FFA4 Offset: 0x8D2FFA4 VA: 0x8D2FFA4 Slot: 11
	public void GetSources(List<ConstraintSource> sources) { }

	// RVA: 0x8D30008 Offset: 0x8D30008 VA: 0x8D30008 Slot: 12
	public void SetSources(List<ConstraintSource> sources) { }

	[FreeFunction("ConstraintBindings::SetSources", ThrowsException = true)]
	// RVA: 0x8D300B8 Offset: 0x8D300B8 VA: 0x8D300B8
	private static void SetSourcesInternal(ScaleConstraint self, List<ConstraintSource> sources) { }

	// RVA: 0x8D3011C Offset: 0x8D3011C VA: 0x8D3011C Slot: 13
	public int AddSource(ConstraintSource source) { }

	// RVA: 0x8D301F0 Offset: 0x8D301F0 VA: 0x8D301F0 Slot: 14
	public void RemoveSource(int index) { }

	[NativeName("RemoveSource")]
	// RVA: 0x8D303DC Offset: 0x8D303DC VA: 0x8D303DC
	private void RemoveSourceInternal(int index) { }

	// RVA: 0x8D30440 Offset: 0x8D30440 VA: 0x8D30440 Slot: 15
	public ConstraintSource GetSource(int index) { }

	[NativeName("GetSource")]
	// RVA: 0x8D304AC Offset: 0x8D304AC VA: 0x8D304AC
	private ConstraintSource GetSourceInternal(int index) { }

	// RVA: 0x8D30584 Offset: 0x8D30584 VA: 0x8D30584 Slot: 16
	public void SetSource(int index, ConstraintSource source) { }

	[NativeName("SetSource")]
	// RVA: 0x8D305F4 Offset: 0x8D305F4 VA: 0x8D305F4
	private void SetSourceInternal(int index, ConstraintSource source) { }

	// RVA: 0x8D3025C Offset: 0x8D3025C VA: 0x8D3025C
	private void ValidateSourceIndex(int index) { }

	// RVA: 0x8D2FA0C Offset: 0x8D2FA0C VA: 0x8D2FA0C
	private void get_scaleAtRest_Injected(out Vector3 ret) { }

	// RVA: 0x8D2FAE4 Offset: 0x8D2FAE4 VA: 0x8D2FAE4
	private void set_scaleAtRest_Injected(ref Vector3 value) { }

	// RVA: 0x8D2FBAC Offset: 0x8D2FBAC VA: 0x8D2FBAC
	private void get_scaleOffset_Injected(out Vector3 ret) { }

	// RVA: 0x8D2FC84 Offset: 0x8D2FC84 VA: 0x8D2FC84
	private void set_scaleOffset_Injected(ref Vector3 value) { }

	// RVA: 0x8D3018C Offset: 0x8D3018C VA: 0x8D3018C Slot: 17
	private int AddSource_Injected(ref ConstraintSource source) { }

	// RVA: 0x8D30518 Offset: 0x8D30518 VA: 0x8D30518
	private void GetSourceInternal_Injected(int index, out ConstraintSource ret) { }

	// RVA: 0x8D3065C Offset: 0x8D3065C VA: 0x8D3065C
	private void SetSourceInternal_Injected(int index, ref ConstraintSource source) { }
}
