// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Trails
public abstract class TrailRenderer_Base : MonoBehaviour // TypeDefIndex: 39492
{

	// Fields
	public PCTrailRendererData TrailData; // 0x20
	protected bool m_NoDecay; // 0x28
	private PCTrail m_ActiveTrail; // 0x30
	protected Transform m_Transform; // 0x38
	private TrailManager m_Manager; // 0x40

	// Methods

	// RVA: 0x7319E88 Offset: 0x7319E88 VA: 0x7319E88 Slot: 4
	protected virtual void Awake() { }

	// RVA: 0x7318BF8 Offset: 0x7318BF8 VA: 0x7318BF8 Slot: 5
	protected virtual void Start() { }

	// RVA: 0x731A20C Offset: 0x731A20C VA: 0x731A20C Slot: 6
	protected virtual void LateUpdate() { }

	// RVA: 0x73195D8 Offset: 0x73195D8 VA: 0x73195D8 Slot: 7
	protected virtual void Update() { }

	// RVA: 0x731AE90 Offset: 0x731AE90 VA: 0x731AE90 Slot: 8
	protected virtual void OnDestroy() { }

	//  Slot: 9
	protected abstract Color GetMainColor();

	//  Slot: 10
	protected abstract int GetMaxNumberOfPoints();

	// RVA: 0x7318F30 Offset: 0x7318F30 VA: 0x7318F30 Slot: 11
	protected virtual void Reset() { }

	// RVA: 0x731B0B4 Offset: 0x731B0B4 VA: 0x731B0B4 Slot: 12
	protected virtual void InitialiseNewPoint(PCTrailPoint newPoint) { }

	// RVA: 0x731B0B8 Offset: 0x731B0B8 VA: 0x731B0B8 Slot: 13
	protected virtual void UpdateTrail(PCTrail trail, float deltaTime) { }

	// RVA: 0x7319240 Offset: 0x7319240 VA: 0x7319240
	protected void AddPoint(Vector3 pos) { }

	// RVA: 0x731A2F8 Offset: 0x731A2F8 VA: 0x731A2F8
	private void GenerateMesh(PCTrail trail) { }

	// RVA: 0x731A210 Offset: 0x731A210 VA: 0x731A210
	private void UpdatePoints(PCTrail line, float deltaTime) { }

	[Obsolete("UpdatePoint is deprecated, you should instead override UpdateTrail and loop through the individual points yourself (See Smoke or Smoke Plume scripts for how to do this).", true)]
	// RVA: 0x731B17C Offset: 0x731B17C VA: 0x731B17C Slot: 14
	protected virtual void UpdatePoint(PCTrailPoint pCTrailPoint, float deltaTime) { }

	// RVA: 0x731B0BC Offset: 0x731B0BC VA: 0x731B0BC
	private int NumberOfActivePoints(PCTrail line) { }

	// RVA: 0x731B180 Offset: 0x731B180 VA: 0x731B180 Slot: 15
	protected virtual void InitPCTrail(Type type) { }

	// RVA: 0x731B1FC Offset: 0x731B1FC VA: 0x731B1FC
	private void OnEnable() { }

	// RVA: 0x731B210 Offset: 0x731B210 VA: 0x731B210
	private void OnDisable() { }

	// RVA: 0x73198E4 Offset: 0x73198E4 VA: 0x73198E4
	protected void .ctor() { }
}
