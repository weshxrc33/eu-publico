// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudDirectionRulerLockAirDropItem : MonoBehaviour // TypeDefIndex: 21326
{

	// Fields
	[CompilerGenerated]
	private uint <ObjectID>k__BackingField; // 0x20
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; // 0x24
	[CompilerGenerated]
	private float <MarkPosY>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <IsWaitingForAlarmFinish>k__BackingField; // 0x34
	private const float RevealVfxLifetime = 1;
	private UILockAirDropIconController m_Icon; // 0x38
	private Transform m_RulerArrow; // 0x40
	private VisualInstanceHolder m_RevealVfx; // 0x48
	private bool m_PlayRevealVfxOnShow; // 0x50

	// Properties
	public uint ObjectID { get; set; }
	public Vector3 Position { get; set; }
	public float MarkPosY { get; set; }
	public bool IsWaitingForAlarmFinish { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x34DAF6C Offset: 0x34DAF6C VA: 0x34DAF6C
	public uint get_ObjectID() { }

	[CompilerGenerated]
	// RVA: 0x34DAF74 Offset: 0x34DAF74 VA: 0x34DAF74
	private void set_ObjectID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x34DAF7C Offset: 0x34DAF7C VA: 0x34DAF7C
	public Vector3 get_Position() { }

	[CompilerGenerated]
	// RVA: 0x34DAF88 Offset: 0x34DAF88 VA: 0x34DAF88
	private void set_Position(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x34DAF94 Offset: 0x34DAF94 VA: 0x34DAF94
	public float get_MarkPosY() { }

	[CompilerGenerated]
	// RVA: 0x34DAF9C Offset: 0x34DAF9C VA: 0x34DAF9C
	private void set_MarkPosY(float value) { }

	[CompilerGenerated]
	// RVA: 0x34DAFA4 Offset: 0x34DAFA4 VA: 0x34DAFA4
	public bool get_IsWaitingForAlarmFinish() { }

	[CompilerGenerated]
	// RVA: 0x34DAFAC Offset: 0x34DAFAC VA: 0x34DAFAC
	private void set_IsWaitingForAlarmFinish(bool value) { }

	// RVA: 0x34DAFB4 Offset: 0x34DAFB4 VA: 0x34DAFB4
	private void Awake() { }

	// RVA: 0x34DB0A8 Offset: 0x34DB0A8 VA: 0x34DB0A8
	private void OnDestroy() { }

	// RVA: 0x34D3278 Offset: 0x34D3278 VA: 0x34D3278
	public void Bind(uint objectID, Vector3 position, uint interactTime, bool isSignalFlare, bool waitForAlarmFinish) { }

	// RVA: 0x34D44F4 Offset: 0x34D44F4 VA: 0x34D44F4
	public void FinishAlarmWait(bool playRevealVfx) { }

	// RVA: 0x34D49F0 Offset: 0x34D49F0 VA: 0x34D49F0
	public void CancelPendingRevealVfx() { }

	// RVA: 0x34D4D20 Offset: 0x34D4D20 VA: 0x34D4D20
	public void TryPlayRevealVfx() { }

	// RVA: 0x34D3078 Offset: 0x34D3078 VA: 0x34D3078
	public void SetPosition(Vector3 position) { }

	// RVA: 0x34D3B80 Offset: 0x34D3B80 VA: 0x34D3B80
	public void SetState(InteractiveState state) { }

	// RVA: 0x34D3D5C Offset: 0x34D3D5C VA: 0x34D3D5C
	public void SetStep(int step) { }

	// RVA: 0x34D3F38 Offset: 0x34D3F38 VA: 0x34D3F38
	public void SetTime(int time) { }

	// RVA: 0x34D4F18 Offset: 0x34D4F18 VA: 0x34D4F18
	public void SetRulerArrow(bool show, bool isRight) { }

	// RVA: 0x34D3488 Offset: 0x34D3488 VA: 0x34D3488
	public void Recycle() { }

	// RVA: 0x34D4C08 Offset: 0x34D4C08 VA: 0x34D4C08
	public void HideInternalArrow() { }

	// RVA: 0x34DB154 Offset: 0x34DB154 VA: 0x34DB154
	private void ReleaseRevealVfx() { }

	// RVA: 0x34DB1D8 Offset: 0x34DB1D8 VA: 0x34DB1D8
	private void OnRevealVfxAttached(GameObject instance) { }

	// RVA: 0x34DB258 Offset: 0x34DB258 VA: 0x34DB258
	public void .ctor() { }
}
