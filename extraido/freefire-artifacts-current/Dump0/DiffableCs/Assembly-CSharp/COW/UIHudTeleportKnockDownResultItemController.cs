// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTeleportKnockDownResultItemController : UIHudNameBaseController // TypeDefIndex: 22131
{

	// Fields
	private UIHudTeleportKnockDownResultItemView m_View; // 0x108
	public Transform CachedTransform; // 0x110
	[CompilerGenerated]
	private HMGPJFPFGNN <MarkPlayerId>k__BackingField; // 0x118
	private readonly Color m_EnemyColor; // 0x130
	private readonly Color m_TeammateColor; // 0x140
	private readonly Color m_AimedColor; // 0x150
	private bool m_MarkPlayerIsLocalPlayerTeammate; // 0x160
	private bool m_IsAimed; // 0x161

	// Properties
	public HMGPJFPFGNN MarkPlayerId { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3952D38 Offset: 0x3952D38 VA: 0x3952D38
	public HMGPJFPFGNN get_MarkPlayerId() { }

	[CompilerGenerated]
	// RVA: 0x3952D50 Offset: 0x3952D50 VA: 0x3952D50
	private void set_MarkPlayerId(HMGPJFPFGNN value) { }

	// RVA: 0x3952D68 Offset: 0x3952D68 VA: 0x3952D68
	public static ResourceID GetResourceID() { }

	// RVA: 0x3952E14 Offset: 0x3952E14 VA: 0x3952E14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3952678 Offset: 0x3952678 VA: 0x3952678
	public void SetData(HMGPJFPFGNN playerId) { }

	// RVA: 0x3952B84 Offset: 0x3952B84 VA: 0x3952B84
	public void SetAimed(bool aimed, bool forceRefresh = false) { }

	// RVA: 0x3952FD8 Offset: 0x3952FD8 VA: 0x3952FD8 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x3953188 Offset: 0x3953188 VA: 0x3953188 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x39531E8 Offset: 0x39531E8 VA: 0x39531E8 Slot: 64
	protected override bool KeepShowDownArrow() { }

	// RVA: 0x3953248 Offset: 0x3953248 VA: 0x3953248
	public void .ctor() { }

	// RVA: 0x3953270 Offset: 0x3953270 VA: 0x3953270
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3953278 Offset: 0x3953278 VA: 0x3953278
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x3953280 Offset: 0x3953280 VA: 0x3953280
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x3953288 Offset: 0x3953288 VA: 0x3953288
	public bool <>iFixBaseProxy_KeepShowDownArrow() { }
}
