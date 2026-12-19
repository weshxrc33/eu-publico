// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[UsedByNativeCode]
[RequireComponent]
[NativeHeader(divideByZeroDelegate = , ioDelegate = , m_LerpBeginAnimColor = , nullReferenceDelegate = , , Model = , m_attachedRess = , nullReferenceDelegate = , systemDelegate = , TypeBasedConfigID = , systemDelegate = , Center = , <SlideNumber>k__BackingField = , Model = , , System.Collections.Generic.IEnumerator<System.Object>.Current = , , progress = , time = , Header = , HasExplicitThis = , , , , bytes = , , , , bytes = , progress = , , progress = , , bytes = , progress = , , progress = , playableGraph = , bytes = , , , )]
public sealed class PositionConstraint : Behaviour, IConstraint, IConstraintInternal // TypeDefIndex: 43851
{

	// Properties
	public float weight { get; set; }
	public Vector3 translationAtRest { get; set; }
	public Vector3 translationOffset { get; set; }
	public Axis translationAxis { get; set; }
	public bool constraintActive { get; set; }
	public bool locked { get; set; }
	public int sourceCount { get; }

	// Methods

	// RVA: 0x8D2DB54 Offset: 0x8D2DB54 VA: 0x8D2DB54
	private void .ctor() { }

	// RVA: 0x8D2DBAC Offset: 0x8D2DBAC VA: 0x8D2DBAC
	private static void Internal_Create(PositionConstraint self) { }

	// RVA: 0x8D2DBFC Offset: 0x8D2DBFC VA: 0x8D2DBFC Slot: 4
	public float get_weight() { }

	// RVA: 0x8D2DC4C Offset: 0x8D2DC4C VA: 0x8D2DC4C Slot: 5
	public void set_weight(float value) { }

	// RVA: 0x8D2DCB0 Offset: 0x8D2DCB0 VA: 0x8D2DCB0
	public Vector3 get_translationAtRest() { }

	// RVA: 0x8D2DD78 Offset: 0x8D2DD78 VA: 0x8D2DD78
	public void set_translationAtRest(Vector3 value) { }

	// RVA: 0x8D2DE50 Offset: 0x8D2DE50 VA: 0x8D2DE50
	public Vector3 get_translationOffset() { }

	// RVA: 0x8D2DF18 Offset: 0x8D2DF18 VA: 0x8D2DF18
	public void set_translationOffset(Vector3 value) { }

	// RVA: 0x8D2DFF0 Offset: 0x8D2DFF0 VA: 0x8D2DFF0
	public Axis get_translationAxis() { }

	// RVA: 0x8D2E040 Offset: 0x8D2E040 VA: 0x8D2E040
	public void set_translationAxis(Axis value) { }

	// RVA: 0x8D2E0A4 Offset: 0x8D2E0A4 VA: 0x8D2E0A4 Slot: 6
	public bool get_constraintActive() { }

	// RVA: 0x8D2E0F4 Offset: 0x8D2E0F4 VA: 0x8D2E0F4 Slot: 7
	public void set_constraintActive(bool value) { }

	// RVA: 0x8D2E158 Offset: 0x8D2E158 VA: 0x8D2E158 Slot: 8
	public bool get_locked() { }

	// RVA: 0x8D2E1A8 Offset: 0x8D2E1A8 VA: 0x8D2E1A8 Slot: 9
	public void set_locked(bool value) { }

	// RVA: 0x8D2E20C Offset: 0x8D2E20C VA: 0x8D2E20C Slot: 10
	public int get_sourceCount() { }

	[FreeFunction("ConstraintBindings::GetSourceCount")]
	// RVA: 0x8D2E25C Offset: 0x8D2E25C VA: 0x8D2E25C
	private static int GetSourceCountInternal(PositionConstraint self) { }

	[FreeFunction(Name = "ConstraintBindings::GetSources", HasExplicitThis = true)]
	// RVA: 0x8D2E2AC Offset: 0x8D2E2AC VA: 0x8D2E2AC Slot: 11
	public void GetSources(List<ConstraintSource> sources) { }

	// RVA: 0x8D2E310 Offset: 0x8D2E310 VA: 0x8D2E310 Slot: 12
	public void SetSources(List<ConstraintSource> sources) { }

	[FreeFunction("ConstraintBindings::SetSources", ThrowsException = true)]
	// RVA: 0x8D2E3C0 Offset: 0x8D2E3C0 VA: 0x8D2E3C0
	private static void SetSourcesInternal(PositionConstraint self, List<ConstraintSource> sources) { }

	// RVA: 0x8D2E424 Offset: 0x8D2E424 VA: 0x8D2E424 Slot: 13
	public int AddSource(ConstraintSource source) { }

	// RVA: 0x8D2E4F8 Offset: 0x8D2E4F8 VA: 0x8D2E4F8 Slot: 14
	public void RemoveSource(int index) { }

	[NativeName("RemoveSource")]
	// RVA: 0x8D2E6E4 Offset: 0x8D2E6E4 VA: 0x8D2E6E4
	private void RemoveSourceInternal(int index) { }

	// RVA: 0x8D2E748 Offset: 0x8D2E748 VA: 0x8D2E748 Slot: 15
	public ConstraintSource GetSource(int index) { }

	[NativeName("GetSource")]
	// RVA: 0x8D2E7B4 Offset: 0x8D2E7B4 VA: 0x8D2E7B4
	private ConstraintSource GetSourceInternal(int index) { }

	// RVA: 0x8D2E88C Offset: 0x8D2E88C VA: 0x8D2E88C Slot: 16
	public void SetSource(int index, ConstraintSource source) { }

	[NativeName("SetSource")]
	// RVA: 0x8D2E8FC Offset: 0x8D2E8FC VA: 0x8D2E8FC
	private void SetSourceInternal(int index, ConstraintSource source) { }

	// RVA: 0x8D2E564 Offset: 0x8D2E564 VA: 0x8D2E564
	private void ValidateSourceIndex(int index) { }

	// RVA: 0x8D2DD14 Offset: 0x8D2DD14 VA: 0x8D2DD14
	private void get_translationAtRest_Injected(out Vector3 ret) { }

	// RVA: 0x8D2DDEC Offset: 0x8D2DDEC VA: 0x8D2DDEC
	private void set_translationAtRest_Injected(ref Vector3 value) { }

	// RVA: 0x8D2DEB4 Offset: 0x8D2DEB4 VA: 0x8D2DEB4
	private void get_translationOffset_Injected(out Vector3 ret) { }

	// RVA: 0x8D2DF8C Offset: 0x8D2DF8C VA: 0x8D2DF8C
	private void set_translationOffset_Injected(ref Vector3 value) { }

	// RVA: 0x8D2E494 Offset: 0x8D2E494 VA: 0x8D2E494 Slot: 17
	private int AddSource_Injected(ref ConstraintSource source) { }

	// RVA: 0x8D2E820 Offset: 0x8D2E820 VA: 0x8D2E820
	private void GetSourceInternal_Injected(int index, out ConstraintSource ret) { }

	// RVA: 0x8D2E964 Offset: 0x8D2E964 VA: 0x8D2E964
	private void SetSourceInternal_Injected(int index, ref ConstraintSource source) { }
}
