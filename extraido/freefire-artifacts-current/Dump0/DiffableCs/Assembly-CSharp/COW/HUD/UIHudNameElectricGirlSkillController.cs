// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudNameElectricGirlSkillController : UIBaseController // TypeDefIndex: 32216
{

	// Fields
	private UIHudNameElectricGirlSkillView m_View; // 0xB0
	public Transform CachedTransform; // 0xB8
	private HMGPJFPFGNN m_PlayerId; // 0xC0
	private int m_LowHpLine; // 0xD8
	private Nullable<int> m_LastDirection; // 0xDC
	private UIHudNameElectricGirlSkillController.Status m_CurStatus; // 0xE4
	private int m_PrevDistance; // 0xE8
	private int m_LastDistancePrintLength; // 0xEC
	private bool m_UpdateDisInterval; // 0xF0
	private float m_LastHpFillAmount; // 0xF4
	private Nullable<bool> m_PlayerIsDieing; // 0xF8
	private bool m_UpdateHpInterval; // 0xFA
	private float m_BigHealTargetHpHideTs; // 0xFC
	private int m_EaseOutTick; // 0x100
	private Vector3 m_TableStartLocalPos; // 0x104
	private Vector3 m_TableTargetLocalPos; // 0x110
	private float m_NameLabelOffset; // 0x11C
	private float m_TableHalfWidth; // 0x120
	private float m_TableHalfHeight; // 0x124

	// Methods

	// RVA: 0x5590458 Offset: 0x5590458 VA: 0x5590458
	public static ResourceID GetResourceID() { }

	// RVA: 0x55904FC Offset: 0x55904FC VA: 0x55904FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55906B4 Offset: 0x55906B4 VA: 0x55906B4 Slot: 27
	public override void OnUIReInit() { }

	[IDTag(1)]
	// RVA: 0x55907A4 Offset: 0x55907A4 VA: 0x55907A4
	public bool BindPlayer(HMGPJFPFGNN playerId) { }

	[IDTag(0)]
	// RVA: 0x5590840 Offset: 0x5590840 VA: 0x5590840
	public bool BindPlayer(HMGPJFPFGNN playerId, int lowHpLine) { }

	// RVA: 0x5590CAC Offset: 0x5590CAC VA: 0x5590CAC
	public void SetStatus(UIHudNameElectricGirlSkillController.Status status) { }

	// RVA: 0x55911B0 Offset: 0x55911B0 VA: 0x55911B0
	public void ShowArrow(UIHudNameController.EArrowDirection direction) { }

	// RVA: 0x5591328 Offset: 0x5591328 VA: 0x5591328
	private void UpdateDistanceText() { }

	// RVA: 0x55917E8 Offset: 0x55917E8 VA: 0x55917E8
	private void UpdateTable(UIHudNameController.EArrowDirection direction) { }

	// RVA: 0x5591A94 Offset: 0x5591A94 VA: 0x5591A94
	protected void LateUpdate() { }

	// RVA: 0x5591B00 Offset: 0x5591B00 VA: 0x5591B00
	private void EaseOutPos() { }

	// RVA: 0x5590DC0 Offset: 0x5590DC0 VA: 0x5590DC0
	private void UpdatePlayerHp(bool force = false) { }

	// RVA: 0x5591C38 Offset: 0x5591C38 VA: 0x5591C38
	private void OnActiveSkillStart(OOADMBAGAPO param) { }

	// RVA: 0x5591E70 Offset: 0x5591E70 VA: 0x5591E70
	public void .ctor() { }

	// RVA: 0x5591F10 Offset: 0x5591F10 VA: 0x5591F10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x5591F18 Offset: 0x5591F18 VA: 0x5591F18
	public void <>iFixBaseProxy_OnUIReInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Status // TypeDefIndex: 32215
{

	// Fields
	public int value__; // 0x0
	public const UIHudNameElectricGirlSkillController.Status None = 0;
	public const UIHudNameElectricGirlSkillController.Status LowHp = 1;
	public const UIHudNameElectricGirlSkillController.Status BindPlayer = 2;
	public const UIHudNameElectricGirlSkillController.Status BindPlayerKnockDown = 3;
}
