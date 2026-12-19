// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Trails
[AddComponentMenu("GCommon/Effects/Smoke Plume")]
public class SmokePlume : TrailRenderer_Base // TypeDefIndex: 39488
{

	// Fields
	public float TimeBetweenPoints; // 0x48
	public Color MainColor; // 0x4C
	public Vector3 ConstantForce; // 0x5C
	public Vector3 RandomForceScale; // 0x68
	public int MaxNumberOfPoints; // 0x74
	private float m_TimeSincePoint; // 0x78

	// Methods

	// RVA: 0x7318B4C Offset: 0x7318B4C VA: 0x7318B4C Slot: 5
	protected override void Start() { }

	// RVA: 0x7318CE4 Offset: 0x7318CE4 VA: 0x7318CE4 Slot: 11
	protected override void Reset() { }

	// RVA: 0x7319168 Offset: 0x7319168 VA: 0x7319168 Slot: 7
	protected override void Update() { }

	// RVA: 0x7319664 Offset: 0x7319664 VA: 0x7319664 Slot: 12
	protected override void InitialiseNewPoint(PCTrailPoint newPoint) { }

	// RVA: 0x7319714 Offset: 0x7319714 VA: 0x7319714 Slot: 13
	protected override void UpdateTrail(PCTrail trail, float deltaTime) { }

	// RVA: 0x73197EC Offset: 0x73197EC VA: 0x73197EC Slot: 9
	protected override Color GetMainColor() { }

	// RVA: 0x73197F8 Offset: 0x73197F8 VA: 0x73197F8 Slot: 10
	protected override int GetMaxNumberOfPoints() { }

	// RVA: 0x7319800 Offset: 0x7319800 VA: 0x7319800
	public void .ctor() { }
}
