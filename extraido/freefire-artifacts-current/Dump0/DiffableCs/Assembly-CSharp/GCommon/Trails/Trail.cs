// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Trails
[AddComponentMenu("GCommon/Effects/Trail")]
public class Trail : TrailRenderer_Base // TypeDefIndex: 39491
{

	// Fields
	public Color MainColor; // 0x48
	public float MinVertexDistance; // 0x58
	public int MaxNumberOfPoints; // 0x5C
	private Vector3 m_LastPosition; // 0x60
	private float m_DistanceMoved; // 0x6C

	// Methods

	// RVA: 0x7319C44 Offset: 0x7319C44 VA: 0x7319C44 Slot: 5
	protected override void Start() { }

	// RVA: 0x7319D08 Offset: 0x7319D08 VA: 0x7319D08 Slot: 7
	protected override void Update() { }

	// RVA: 0x7319E28 Offset: 0x7319E28 VA: 0x7319E28 Slot: 11
	protected override void Reset() { }

	// RVA: 0x7319E54 Offset: 0x7319E54 VA: 0x7319E54 Slot: 9
	protected override Color GetMainColor() { }

	// RVA: 0x7319E60 Offset: 0x7319E60 VA: 0x7319E60 Slot: 10
	protected override int GetMaxNumberOfPoints() { }

	// RVA: 0x7319E68 Offset: 0x7319E68 VA: 0x7319E68
	public void .ctor() { }
}
