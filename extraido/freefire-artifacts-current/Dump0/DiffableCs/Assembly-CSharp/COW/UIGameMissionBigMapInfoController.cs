// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameMissionBigMapInfoController : UIBaseController, IGameMissionCountdownUI // TypeDefIndex: 20941
{

	// Fields
	private const int TUTORIAL_TYPE_RARE = 1;
	private const uint TITLE_BACKGROUND_NORMAL = 275662117;
	private const uint TITLE_BACKGROUND_RARE = 269055390;
	private const string DEFAULT_AFFIX_ICON = "ingame_GameplayAffix_Icon_Cube_Sml";
	private const string DEFAULT_AFFIX_TITLE_KEY = "T_41_JH_WS_MODETAG6";
	private const string DEFAULT_AFFIX_DESCRIPTION_KEY = "T_52_RW_RANDOMAFFIX_GENERATE";
	private const string AFFIX_ANIMATION_NORMAL = "UIFX_UIGameMissionBigMapInfo_Blue";
	private const string AFFIX_ANIMATION_RARE = "UIFX_UIGameMissionBigMapInfo_Golden";
	private UIGameMissionBigMapInfoView m_View; // 0xB0
	private PBOCCFHCAPB m_Mission; // 0xB8
	private float m_TimeCount; // 0xC0
	private bool m_HasTimeWarning; // 0xC4
	private Action<uint> m_OnClose; // 0xC8
	private bool m_NeedUpdateCountDown; // 0xD0
	private bool m_UseCountStr; // 0xD1
	private MutableString m_CountStr; // 0xD8
	private MutableString m_ProgressStr; // 0xE0
	public uint MissionID; // 0xE8
	private bool m_IsMissionAffix; // 0xEC
	private uint m_AffixID; // 0xF0
	private GameplayAffixConfigData m_AffixConfigData; // 0xF8
	private bool m_IsTutorialRandomAffix; // 0x100
	private bool m_IsWaitingAffixReveal; // 0x101
	private string m_PlayedAffixAnimationName; // 0x108
	private uint m_IconLoadTicket; // 0x110
	private float m_lastProgress; // 0x114
	private int m_LastProgressPercent; // 0x118
	private int m_LastCount; // 0x11C

	// Properties
	public bool HasCountdown { get; }

	// Methods

	// RVA: 0x32FD10C Offset: 0x32FD10C VA: 0x32FD10C Slot: 56
	public bool get_HasCountdown() { }

	// RVA: 0x32FD1F8 Offset: 0x32FD1F8 VA: 0x32FD1F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x32FD2A4 Offset: 0x32FD2A4 VA: 0x32FD2A4 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x32FD304 Offset: 0x32FD304 VA: 0x32FD304
	public static bool DontDestroy() { }

	// RVA: 0x32FD350 Offset: 0x32FD350 VA: 0x32FD350 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32FD4CC Offset: 0x32FD4CC VA: 0x32FD4CC
	private void OnEnable() { }

	// RVA: 0x32FD65C Offset: 0x32FD65C VA: 0x32FD65C Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x32FDAC4 Offset: 0x32FDAC4 VA: 0x32FDAC4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x32FDC60 Offset: 0x32FDC60 VA: 0x32FDC60
	public void SetFakeViewData() { }

	// RVA: 0x32FE070 Offset: 0x32FE070 VA: 0x32FE070
	public void SetViewData(PBOCCFHCAPB mission, string description, Action<uint> onClose) { }

	// RVA: 0x32FE75C Offset: 0x32FE75C VA: 0x32FE75C
	public void SetMissionAffixViewData(GameplayAffixConfigData affixConfigData) { }

	// RVA: 0x32FE984 Offset: 0x32FE984 VA: 0x32FE984
	private bool IsTutorialRandomAffix(GameplayAffixConfigData affixConfigData) { }

	// RVA: 0x32FEAB4 Offset: 0x32FEAB4 VA: 0x32FEAB4
	private void SetSpoilerAffixViewData() { }

	// RVA: 0x32FECAC Offset: 0x32FECAC VA: 0x32FECAC
	private void SetFinalAffixViewData(bool playAnimation) { }

	// RVA: 0x32FEEBC Offset: 0x32FEEBC VA: 0x32FEEBC
	private string GetAffixAnimationName() { }

	// RVA: 0x32FD52C Offset: 0x32FD52C VA: 0x32FD52C
	private void ResetAffixAnimation() { }

	// RVA: 0x32FEF7C Offset: 0x32FEF7C VA: 0x32FEF7C
	private void OnTutorialFinalAffix(uint affixID) { }

	// RVA: 0x32FE3D4 Offset: 0x32FE3D4 VA: 0x32FE3D4
	private void SetIcon(ResourceID iconResourceID) { }

	// RVA: 0x32FDBB4 Offset: 0x32FDBB4 VA: 0x32FDBB4
	private void CancelIconLoad() { }

	// RVA: 0x32FF018 Offset: 0x32FF018 VA: 0x32FF018
	public void ResetGlobalMission(uint missionID) { }

	// RVA: 0x32FF084 Offset: 0x32FF084 VA: 0x32FF084
	private void OnGameMissionProgressChanged(uint missionID) { }

	// RVA: 0x32FF104 Offset: 0x32FF104 VA: 0x32FF104
	private void Update() { }

	// RVA: 0x32FE4B0 Offset: 0x32FE4B0 VA: 0x32FE4B0
	public void RefreshProgress() { }

	// RVA: 0x32FE5C8 Offset: 0x32FE5C8 VA: 0x32FE5C8
	public void RefreshReward() { }

	// RVA: 0x32FE6D4 Offset: 0x32FE6D4 VA: 0x32FE6D4
	public void UpdateCountDown(bool isForceUpdate = false) { }

	// RVA: 0x32FDE14 Offset: 0x32FDE14 VA: 0x32FDE14
	public void TableReposition() { }

	// RVA: 0x32FF168 Offset: 0x32FF168 VA: 0x32FF168
	private void UpdateMissionCountDown(bool isForceUpdate = false) { }

	// RVA: 0x32FF434 Offset: 0x32FF434 VA: 0x32FF434
	private void UpdateGlobalMissionCountDown(bool isForceUpdate = false) { }

	// RVA: 0x32FF490 Offset: 0x32FF490 VA: 0x32FF490
	private void SetCountdownText(float time) { }

	// RVA: 0x32FF590 Offset: 0x32FF590 VA: 0x32FF590
	private void OnMissionClose(uint missionID) { }

	// RVA: 0x32FF658 Offset: 0x32FF658 VA: 0x32FF658
	public UIWidget GetContainerWidget() { }

	// RVA: 0x32FF6C0 Offset: 0x32FF6C0 VA: 0x32FF6C0
	public uint GetMissionID() { }

	// RVA: 0x32FF734 Offset: 0x32FF734 VA: 0x32FF734
	public bool IsMissionAffix() { }

	// RVA: 0x32FF794 Offset: 0x32FF794 VA: 0x32FF794
	public bool IsBountyMission() { }

	// RVA: 0x32FF85C Offset: 0x32FF85C VA: 0x32FF85C
	public void .ctor() { }

	// RVA: 0x32FF8E8 Offset: 0x32FF8E8 VA: 0x32FF8E8
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x32FF8F0 Offset: 0x32FF8F0 VA: 0x32FF8F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32FF8F8 Offset: 0x32FF8F8 VA: 0x32FF8F8
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x32FF900 Offset: 0x32FF900 VA: 0x32FF900
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
