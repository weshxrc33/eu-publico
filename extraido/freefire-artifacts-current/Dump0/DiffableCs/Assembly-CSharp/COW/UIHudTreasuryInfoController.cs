// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTreasuryInfoController : UIBaseController // TypeDefIndex: 22157
{

	// Fields
	private Vector3 m_InTriggerPosition; // 0xAC
	private const float DeltaHeight = 3;
	private UIHudTreasuryInfoView m_View; // 0xB8
	private LevelTreasury m_CurrentTreasury; // 0xC0
	private float m_TreasuryShowDis; // 0xC8
	private int m_TreasuryDis; // 0xCC
	private MutableString m_CountStr; // 0xD0
	private int m_CurrentCountDown; // 0xD8
	private EUIHudTreasuryMapState m_State; // 0xDC
	private Dictionary<uint, LevelTreasury> m_Treasuries; // 0xE0
	private StringBuilder m_DistanceStr; // 0xE8
	private float m_Countdown; // 0xF0
	private int m_PlayerCount; // 0xF4
	private FollowCamera m_FollowCamera; // 0xF8
	protected Camera m_FollowCameraComponent; // 0x100
	private Color m_CurrentColor; // 0x108
	private bool m_IsFighting; // 0x118

	// Properties
	private LevelTreasury CurrentTreasury { get; set; }

	// Methods

	// RVA: 0x3966EC8 Offset: 0x3966EC8 VA: 0x3966EC8
	private LevelTreasury get_CurrentTreasury() { }

	// RVA: 0x3966F28 Offset: 0x3966F28 VA: 0x3966F28
	private void set_CurrentTreasury(LevelTreasury value) { }

	// RVA: 0x3967234 Offset: 0x3967234 VA: 0x3967234
	public static ResourceID GetResourceID() { }

	// RVA: 0x39672E0 Offset: 0x39672E0 VA: 0x39672E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39678A8 Offset: 0x39678A8 VA: 0x39678A8
	private void OnRemoveLevelObject(uint objectType, uint objectID) { }

	// RVA: 0x3967BA8 Offset: 0x3967BA8 VA: 0x3967BA8
	public void SetData(float distance) { }

	// RVA: 0x3967EAC Offset: 0x3967EAC VA: 0x3967EAC
	private void Update() { }

	// RVA: 0x3969564 Offset: 0x3969564 VA: 0x3969564
	private void LateUpdate() { }

	// RVA: 0x3969894 Offset: 0x3969894 VA: 0x3969894
	private void ComputeDistance() { }

	// RVA: 0x3969EE0 Offset: 0x3969EE0 VA: 0x3969EE0
	private void OnObserverChanged(ObserverSwitchContext ctx) { }

	// RVA: 0x3969A34 Offset: 0x3969A34 VA: 0x3969A34
	private void SetTreasury(Player player) { }

	// RVA: 0x396A510 Offset: 0x396A510 VA: 0x396A510
	public void OnUpdateTreasuryState(UiUpdateTreasuryStateContext ctx) { }

	// RVA: 0x396A590 Offset: 0x396A590 VA: 0x396A590
	public void OnTreasuryUpgraded(uint treasuryID) { }

	// RVA: 0x396A040 Offset: 0x396A040 VA: 0x396A040
	private void UpdateTreasuryState(LevelTreasury levelTreasury, EUIHudTreasuryMapState state) { }

	// RVA: 0x396A9F0 Offset: 0x396A9F0 VA: 0x396A9F0
	private void RefreshStateBg(string bgSpriteName) { }

	// RVA: 0x39689B4 Offset: 0x39689B4 VA: 0x39689B4
	private void RefreshCountdownColors() { }

	// RVA: 0x3969170 Offset: 0x3969170 VA: 0x3969170
	private void UpdateNamePosition(Transform trans, Vector3 position) { }

	// RVA: 0x3968CCC Offset: 0x3968CCC VA: 0x3968CCC
	private void OnPlayerCountChanged() { }

	// RVA: 0x3968DE4 Offset: 0x3968DE4 VA: 0x3968DE4
	private void UpdateFightingState() { }

	// RVA: 0x3967AF0 Offset: 0x3967AF0 VA: 0x3967AF0
	private void ClearFightingState() { }

	// RVA: 0x396AB54 Offset: 0x396AB54 VA: 0x396AB54
	public void .ctor() { }

	// RVA: 0x396AC24 Offset: 0x396AC24 VA: 0x396AC24
	public void <>iFixBaseProxy_OnUIInit() { }
}
