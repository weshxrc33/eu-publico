// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Trails
[AddComponentMenu("GCommon/Effects/Smoke Trail")]
public class SmokeTrail : TrailRenderer_Base // TypeDefIndex: 39489
{

	// Fields
	public Color MainColor; // 0x48
	public float MinVertexDistance; // 0x58
	public int MaxNumberOfPoints; // 0x5C
	private Vector3 m_LastPosition; // 0x60
	private float m_DistanceMoved; // 0x6C
	public float RandomForceScale; // 0x70

	// Methods

	// RVA: 0x73198EC Offset: 0x73198EC VA: 0x73198EC Slot: 5
	protected override void Start() { }

	// RVA: 0x73199B0 Offset: 0x73199B0 VA: 0x73199B0 Slot: 7
	protected override void Update() { }

	// RVA: 0x7319AD0 Offset: 0x7319AD0 VA: 0x7319AD0 Slot: 11
	protected override void Reset() { }

	// RVA: 0x7319B04 Offset: 0x7319B04 VA: 0x7319B04 Slot: 12
	protected override void InitialiseNewPoint(PCTrailPoint newPoint) { }

	// RVA: 0x7319BB0 Offset: 0x7319BB0 VA: 0x7319BB0 Slot: 9
	protected override Color GetMainColor() { }

	// RVA: 0x7319BBC Offset: 0x7319BBC VA: 0x7319BBC Slot: 10
	protected override int GetMaxNumberOfPoints() { }

	// RVA: 0x7319BC4 Offset: 0x7319BC4 VA: 0x7319BC4
	public void .ctor() { }
}
