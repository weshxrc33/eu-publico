// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[RequireComponent]
[NativeHeader(divideByZeroDelegate = , ioDelegate = , m_LerpBeginAnimColor = , nullReferenceDelegate = , , Model = , m_attachedRess = , nullReferenceDelegate = , systemDelegate = , TypeBasedConfigID = , systemDelegate = , m_attachedRess = , nullReferenceDelegate = , systemDelegate = , , progress = , playableGraph = , bytes = , , , , HasExplicitThis = , , , , bytes = , , , , bytes = , progress = , , progress = , , , progress = , , progress = , , progress = , time = , Header = , )]
public sealed class LookAtConstraint : Behaviour, IConstraint, IConstraintInternal // TypeDefIndex: 43854
{

	// Properties
	public float weight { get; set; }
	public float roll { get; set; }
	public bool constraintActive { get; set; }
	public bool locked { get; set; }
	public Vector3 rotationAtRest { get; set; }
	public Vector3 rotationOffset { get; set; }
	public Transform worldUpObject { get; set; }
	public bool useUpObject { get; set; }
	public int sourceCount { get; }

	// Methods

	// RVA: 0x8D306C8 Offset: 0x8D306C8 VA: 0x8D306C8
	private void .ctor() { }

	// RVA: 0x8D30720 Offset: 0x8D30720 VA: 0x8D30720
	private static void Internal_Create(LookAtConstraint self) { }

	// RVA: 0x8D30770 Offset: 0x8D30770 VA: 0x8D30770 Slot: 4
	public float get_weight() { }

	// RVA: 0x8D307C0 Offset: 0x8D307C0 VA: 0x8D307C0 Slot: 5
	public void set_weight(float value) { }

	// RVA: 0x8D30824 Offset: 0x8D30824 VA: 0x8D30824
	public float get_roll() { }

	// RVA: 0x8D30874 Offset: 0x8D30874 VA: 0x8D30874
	public void set_roll(float value) { }

	// RVA: 0x8D308D8 Offset: 0x8D308D8 VA: 0x8D308D8 Slot: 6
	public bool get_constraintActive() { }

	// RVA: 0x8D30928 Offset: 0x8D30928 VA: 0x8D30928 Slot: 7
	public void set_constraintActive(bool value) { }

	// RVA: 0x8D3098C Offset: 0x8D3098C VA: 0x8D3098C Slot: 8
	public bool get_locked() { }

	// RVA: 0x8D309DC Offset: 0x8D309DC VA: 0x8D309DC Slot: 9
	public void set_locked(bool value) { }

	// RVA: 0x8D30A40 Offset: 0x8D30A40 VA: 0x8D30A40
	public Vector3 get_rotationAtRest() { }

	// RVA: 0x8D30B08 Offset: 0x8D30B08 VA: 0x8D30B08
	public void set_rotationAtRest(Vector3 value) { }

	// RVA: 0x8D30BE0 Offset: 0x8D30BE0 VA: 0x8D30BE0
	public Vector3 get_rotationOffset() { }

	// RVA: 0x8D30CA8 Offset: 0x8D30CA8 VA: 0x8D30CA8
	public void set_rotationOffset(Vector3 value) { }

	// RVA: 0x8D30D80 Offset: 0x8D30D80 VA: 0x8D30D80
	public Transform get_worldUpObject() { }

	// RVA: 0x8D30DD0 Offset: 0x8D30DD0 VA: 0x8D30DD0
	public void set_worldUpObject(Transform value) { }

	// RVA: 0x8D30E34 Offset: 0x8D30E34 VA: 0x8D30E34
	public bool get_useUpObject() { }

	// RVA: 0x8D30E84 Offset: 0x8D30E84 VA: 0x8D30E84
	public void set_useUpObject(bool value) { }

	// RVA: 0x8D30EE8 Offset: 0x8D30EE8 VA: 0x8D30EE8 Slot: 10
	public int get_sourceCount() { }

	[FreeFunction("ConstraintBindings::GetSourceCount")]
	// RVA: 0x8D30F38 Offset: 0x8D30F38 VA: 0x8D30F38
	private static int GetSourceCountInternal(LookAtConstraint self) { }

	[FreeFunction(Name = "ConstraintBindings::GetSources", HasExplicitThis = true)]
	// RVA: 0x8D30F88 Offset: 0x8D30F88 VA: 0x8D30F88 Slot: 11
	public void GetSources(List<ConstraintSource> sources) { }

	// RVA: 0x8D30FEC Offset: 0x8D30FEC VA: 0x8D30FEC Slot: 12
	public void SetSources(List<ConstraintSource> sources) { }

	[FreeFunction("ConstraintBindings::SetSources", ThrowsException = true)]
	// RVA: 0x8D3109C Offset: 0x8D3109C VA: 0x8D3109C
	private static void SetSourcesInternal(LookAtConstraint self, List<ConstraintSource> sources) { }

	// RVA: 0x8D31100 Offset: 0x8D31100 VA: 0x8D31100 Slot: 13
	public int AddSource(ConstraintSource source) { }

	// RVA: 0x8D311D4 Offset: 0x8D311D4 VA: 0x8D311D4 Slot: 14
	public void RemoveSource(int index) { }

	[NativeName("RemoveSource")]
	// RVA: 0x8D313C0 Offset: 0x8D313C0 VA: 0x8D313C0
	private void RemoveSourceInternal(int index) { }

	// RVA: 0x8D31424 Offset: 0x8D31424 VA: 0x8D31424 Slot: 15
	public ConstraintSource GetSource(int index) { }

	[NativeName("GetSource")]
	// RVA: 0x8D31490 Offset: 0x8D31490 VA: 0x8D31490
	private ConstraintSource GetSourceInternal(int index) { }

	// RVA: 0x8D31568 Offset: 0x8D31568 VA: 0x8D31568 Slot: 16
	public void SetSource(int index, ConstraintSource source) { }

	[NativeName("SetSource")]
	// RVA: 0x8D315D8 Offset: 0x8D315D8 VA: 0x8D315D8
	private void SetSourceInternal(int index, ConstraintSource source) { }

	// RVA: 0x8D31240 Offset: 0x8D31240 VA: 0x8D31240
	private void ValidateSourceIndex(int index) { }

	// RVA: 0x8D30AA4 Offset: 0x8D30AA4 VA: 0x8D30AA4
	private void get_rotationAtRest_Injected(out Vector3 ret) { }

	// RVA: 0x8D30B7C Offset: 0x8D30B7C VA: 0x8D30B7C
	private void set_rotationAtRest_Injected(ref Vector3 value) { }

	// RVA: 0x8D30C44 Offset: 0x8D30C44 VA: 0x8D30C44
	private void get_rotationOffset_Injected(out Vector3 ret) { }

	// RVA: 0x8D30D1C Offset: 0x8D30D1C VA: 0x8D30D1C
	private void set_rotationOffset_Injected(ref Vector3 value) { }

	// RVA: 0x8D31170 Offset: 0x8D31170 VA: 0x8D31170 Slot: 17
	private int AddSource_Injected(ref ConstraintSource source) { }

	// RVA: 0x8D314FC Offset: 0x8D314FC VA: 0x8D314FC
	private void GetSourceInternal_Injected(int index, out ConstraintSource ret) { }

	// RVA: 0x8D31640 Offset: 0x8D31640 VA: 0x8D31640
	private void SetSourceInternal_Injected(int index, ref ConstraintSource source) { }
}
