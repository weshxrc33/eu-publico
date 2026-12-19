// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudQuickUseMedkitController : UIBaseController // TypeDefIndex: 21856
{

	// Fields
	public const uint VISIBILITY_STATE_GB_GPGulag = 268435456;
	public static float MedkitMaxDragDis; // 0x0
	private static float MedkitMaxDragDisSquare; // 0x4
	private static float MedkitQuickDragDis; // 0x8
	private static float MedkitQuickDragDisSquare; // 0xC
	private UIHudQuickUseMedkitView m_View; // 0xB0
	private float m_StartTime; // 0xB8
	private float m_TotalTime; // 0xBC
	private int m_MedkitCount; // 0xC0
	private int m_InhalerCount; // 0xC4
	private int m_ShieldRecoverCount; // 0xC8
	private int m_PEDCount; // 0xCC
	private SafeZone m_SafeZone; // 0xD0
	private bool isPlayerWalking; // 0xD8
	private bool isInSafeZone; // 0xD9
	private bool isPlayerDashing; // 0xDA
	private EQuickUseType showType; // 0xDC
	private const string MEDKIT_ICON_SPRITENAME = "UI_icon_FirstAidKit";
	private const string INHALER_ICON_SPRITENAME = "Icon_HUD_Gold_INHALER_Attachment";
	private bool m_IsPressed; // 0xE0
	private float m_PressTime; // 0xE4
	private Vector3 m_MedkitBtnOriginalPos; // 0xE8
	private Vector3 m_MedkitBtnStartPos; // 0xF4
	private Vector3 m_MedkitBtnPressPos; // 0x100
	private Vector3 m_CurDirection; // 0x10C
	private Camera m_Camera; // 0x118
	private bool m_GlobalTouchEnd; // 0x120
	private Color m_SelectedColor; // 0x124
	private List<GameObject> m_CircleList; // 0x138
	private List<CureGearSettingData> m_GearSettingData; // 0x140
	private List<CureGearSettingData> m_EnumGearSettingData; // 0x148
	private uint m_ChangeToSuperMedkitDelayCall; // 0x150
	private uint m_SwitchBetweenShieldRecoverAndMedKitDelayCall; // 0x154
	private uint m_DelayCallInventoryPickupVFX; // 0x158
	private float m_lastTime; // 0x15C
	private Dictionary<uint, UIHudQuickUseMedkitController.IconPriority> m_IconPriorityDict; // 0x160

	// Properties
	private bool CanDriverUseMedkit { get; }

	// Methods

	// RVA: 0x381A22C Offset: 0x381A22C VA: 0x381A22C
	public static ResourceID GetResourceID() { }

	// RVA: 0x381A2D8 Offset: 0x381A2D8 VA: 0x381A2D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x381B9E4 Offset: 0x381B9E4 VA: 0x381B9E4
	private void InitIsNewUI() { }

	// RVA: 0x381B484 Offset: 0x381B484 VA: 0x381B484
	private void InitSortConfig() { }

	// RVA: 0x381BC00 Offset: 0x381BC00 VA: 0x381BC00 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x381C4A8 Offset: 0x381C4A8 VA: 0x381C4A8
	private bool get_CanDriverUseMedkit() { }

	// RVA: 0x381C554 Offset: 0x381C554 VA: 0x381C554
	private void OnRouletteUseMedkit(uint id, uint id1) { }

	// RVA: 0x381CCF4 Offset: 0x381CCF4 VA: 0x381CCF4
	private void OnBtnQuickUse() { }

	// RVA: 0x381C5D8 Offset: 0x381C5D8 VA: 0x381C5D8
	private void OnBtnQuickUseInside(uint itemUniqueID, uint moveStatus) { }

	// RVA: 0x381CECC Offset: 0x381CECC VA: 0x381CECC
	private bool CheckMedkitCanUse(Player player) { }

	// RVA: 0x381D11C Offset: 0x381D11C VA: 0x381D11C
	private void OnShowedEffect(bool param) { }

	// RVA: 0x381D2A4 Offset: 0x381D2A4 VA: 0x381D2A4
	private void OnInventoryMedkitChanged(int param) { }

	// RVA: 0x381DDA0 Offset: 0x381DDA0 VA: 0x381DDA0
	private void OnInventoryInhalerChanged(int value) { }

	// RVA: 0x381DE1C Offset: 0x381DE1C VA: 0x381DE1C
	private void OnInventoryShieldRecoverChanged(int value) { }

	// RVA: 0x381DE98 Offset: 0x381DE98 VA: 0x381DE98
	private void OnPEDChanged(int value) { }

	// RVA: 0x381DF14 Offset: 0x381DF14 VA: 0x381DF14
	private void OnInventoryPickup(LGDPEFPFOBK ctx) { }

	// RVA: 0x381E084 Offset: 0x381E084 VA: 0x381E084 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x381E3A8 Offset: 0x381E3A8 VA: 0x381E3A8
	private void Update() { }

	// RVA: 0x381F094 Offset: 0x381F094 VA: 0x381F094
	private void OnLocalPlayerPhysicsStateChange(GEvent data) { }

	// RVA: 0x381F22C Offset: 0x381F22C VA: 0x381F22C
	private bool CheckToShowUse(HMGPJFPFGNN pId) { }

	// RVA: 0x381F4BC Offset: 0x381F4BC VA: 0x381F4BC
	private void OnPlayerTryUseItem(UiHudPlayerTryuseitemContext ctx) { }

	// RVA: 0x381F7EC Offset: 0x381F7EC VA: 0x381F7EC
	private void OnPlayerCancelUseItem(uint pId, uint dataId) { }

	// RVA: 0x381F970 Offset: 0x381F970 VA: 0x381F970
	private void OnHPChanged(GEvent data) { }

	// RVA: 0x381FB78 Offset: 0x381FB78 VA: 0x381FB78
	private void OnPlayerSPChanged(GEvent data) { }

	// RVA: 0x381FD4C Offset: 0x381FD4C VA: 0x381FD4C
	private void OnPlayerEPChanged(GEvent data) { }

	// RVA: 0x381FF20 Offset: 0x381FF20 VA: 0x381FF20
	private void OnSpectatorOBChange(StartObserveTargetContext ctx) { }

	// RVA: 0x381FF84 Offset: 0x381FF84 VA: 0x381FF84
	private void OnSpectatorItemChanged(UiSpectatorSomeoneItemChangedContext ctx) { }

	// RVA: 0x381FFE8 Offset: 0x381FFE8 VA: 0x381FFE8
	private void ShowMedkitTutorial() { }

	// RVA: 0x38200D0 Offset: 0x38200D0 VA: 0x38200D0
	private void ShowMedkitTutorialInForceTutorialGame() { }

	// RVA: 0x38201B8 Offset: 0x38201B8 VA: 0x38201B8
	private void ShowMedkitDontMoveTutorialInForceTutorialGame() { }

	// RVA: 0x38202A0 Offset: 0x38202A0 VA: 0x38202A0
	private void OnGetOnVehicle(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x38203DC Offset: 0x38203DC VA: 0x38203DC
	private void OnGetOffVehicle(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x381E278 Offset: 0x381E278 VA: 0x381E278
	private void UpdateIconStatus(Player p) { }

	// RVA: 0x381D944 Offset: 0x381D944 VA: 0x381D944
	private void UpdateUrgencyEffect() { }

	// RVA: 0x3820518 Offset: 0x3820518 VA: 0x3820518
	private void OnTrainingZoneChanged(int zone_type) { }

	// RVA: 0x38205A8 Offset: 0x38205A8 VA: 0x38205A8
	private List<int> GetIconShowPriorityList(Player player) { }

	// RVA: 0x381D360 Offset: 0x381D360 VA: 0x381D360
	private void RefreshQuickUseIconShow() { }

	// RVA: 0x381D044 Offset: 0x381D044 VA: 0x381D044
	private CureGearSettingData GetGearSettingByShowType(EQuickUseType showType) { }

	// RVA: 0x382072C Offset: 0x382072C VA: 0x382072C
	private int GetItemCountByShowType(Player player, EQuickUseType showType) { }

	// RVA: 0x3820B54 Offset: 0x3820B54 VA: 0x3820B54
	private ResourceID GetIconByShowType(Player player, EQuickUseType showType) { }

	// RVA: 0x38207E4 Offset: 0x38207E4 VA: 0x38207E4
	private void ShowMedikitOrSuperMedikit(Player player, int superCount, int normalCount) { }

	// RVA: 0x3820CD0 Offset: 0x3820CD0 VA: 0x3820CD0
	private void UpdateAxisTouchingThroughArea() { }

	// RVA: 0x381DCB8 Offset: 0x381DCB8 VA: 0x381DCB8
	private void ShowRouletteGuide() { }

	// RVA: 0x381D9A0 Offset: 0x381D9A0 VA: 0x381D9A0
	private void RefreshMedkitItemList() { }

	// RVA: 0x3820F5C Offset: 0x3820F5C VA: 0x3820F5C
	private void OnRouletteGlobalTouchEnd(int value) { }

	// RVA: 0x381E6F0 Offset: 0x381E6F0 VA: 0x381E6F0
	private void UpdateRolette() { }

	// RVA: 0x3820FD0 Offset: 0x3820FD0 VA: 0x3820FD0
	private void OnPinMark() { }

	// RVA: 0x381C330 Offset: 0x381C330 VA: 0x381C330
	private void CancelMedKitChangeDelayCall() { }

	// RVA: 0x381C3EC Offset: 0x381C3EC VA: 0x381C3EC
	private void CancelSwitchBetweenShieldRecoverAndMedKitDelayCall() { }

	// RVA: 0x3821158 Offset: 0x3821158 VA: 0x3821158
	public void .ctor() { }

	// RVA: 0x3821728 Offset: 0x3821728 VA: 0x3821728
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x382177C Offset: 0x382177C VA: 0x382177C
	private void <OnInventoryPickup>b__50_0() { }

	[CompilerGenerated]
	// RVA: 0x38217A8 Offset: 0x38217A8 VA: 0x38217A8
	private void <RefreshQuickUseIconShow>b__75_0() { }

	[CompilerGenerated]
	// RVA: 0x38217B0 Offset: 0x38217B0 VA: 0x38217B0
	private void <ShowMedikitOrSuperMedikit>b__79_0() { }

	[CompilerGenerated]
	// RVA: 0x38217B8 Offset: 0x38217B8 VA: 0x38217B8
	private void <ShowMedikitOrSuperMedikit>b__79_1() { }

	[CompilerGenerated]
	// RVA: 0x38217C0 Offset: 0x38217C0 VA: 0x38217C0
	private void <ShowMedikitOrSuperMedikit>b__79_2() { }

	// RVA: 0x38217C8 Offset: 0x38217C8 VA: 0x38217C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38217D0 Offset: 0x38217D0 VA: 0x38217D0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x38217D8 Offset: 0x38217D8 VA: 0x38217D8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EIconShowPlayerState // TypeDefIndex: 21854
{

	// Fields
	public uint value__; // 0x0
	public const UIHudQuickUseMedkitController.EIconShowPlayerState None = 0;
	public const UIHudQuickUseMedkitController.EIconShowPlayerState FullHp = 1;
	public const UIHudQuickUseMedkitController.EIconShowPlayerState FullEp = 2;
	public const UIHudQuickUseMedkitController.EIconShowPlayerState Dash = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class IconPriority // TypeDefIndex: 21855
{

	// Fields
	public List<int> ShowTypes; // 0x10

	// Methods

	// RVA: 0x382150C Offset: 0x382150C VA: 0x382150C
	public void .ctor(EQuickUseType type1, EQuickUseType type2, EQuickUseType type3) { }

	// RVA: 0x381BB74 Offset: 0x381BB74 VA: 0x381BB74
	public void .ctor() { }
}
