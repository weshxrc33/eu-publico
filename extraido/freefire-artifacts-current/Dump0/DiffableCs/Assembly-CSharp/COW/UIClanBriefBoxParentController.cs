// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIClanBriefBoxParentController : UIPopupWindowController // TypeDefIndex: 13562
{

	// Fields
	private UIClanBriefBoxParentView m_View; // 0xF0
	private UIClanBriefBoxController m_ClanBriefBoxCtrl; // 0xF8
	private UIClickMask m_ClickMask; // 0x100
	private Vector3 m_CheckWindowLeftOrRightPos; // 0x108
	private Vector3 m_WindowPos; // 0x114
	private Vector3 m_FromPos; // 0x120
	private Vector3 m_CenterPos; // 0x12C
	private Vector3 m_ContainerPos; // 0x138
	private ClanInfo m_ClanInfo; // 0x148
	private ulong m_accountId; // 0x150
	private bool m_ShowSwitchButton; // 0x158
	private bool m_ShowTween; // 0x159
	private bool m_HasCreatedBriefBox; // 0x15A
	private bool m_IsPengdingDestroy; // 0x15B
	private bool m_HasRequestAccountInfo; // 0x15C
	private UIClanBriefBoxParentController.EClanBriefBoxParentType m_ParentType; // 0x160
	private const float m_OverBoundAdjustOffset = 20;

	// Methods

	// RVA: 0x6069450 Offset: 0x6069450 VA: 0x6069450
	public static ResourceID GetResourceID() { }

	// RVA: 0x60694F4 Offset: 0x60694F4 VA: 0x60694F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x60699D4 Offset: 0x60699D4 VA: 0x60699D4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x6069728 Offset: 0x6069728 VA: 0x6069728
	private void InitEvent() { }

	// RVA: 0x6069B38 Offset: 0x6069B38 VA: 0x6069B38
	public void UpdateMenuData(ClanInfo clanInfo, Vector3 checkWindowLeftOrRightPos, ulong accountId = 0, bool showSwitchButton = true, bool showTween = true, UIClanBriefBoxParentController.EClanBriefBoxType type = 1, Vector3 windowPos, Vector3 centerPos, Vector3 containerPos, UIClanBriefBoxParentController.EClanBriefBoxParentType parentType = 0) { }

	// RVA: 0x606A978 Offset: 0x606A978 VA: 0x606A978
	public void InitMask() { }

	// RVA: 0x60677D4 Offset: 0x60677D4 VA: 0x60677D4
	public void ChangeMaskShort() { }

	// RVA: 0x606AB44 Offset: 0x606AB44 VA: 0x606AB44
	public void AddMaskRegion(UiBriefboxAddMaskContext ctx) { }

	// RVA: 0x606ABB4 Offset: 0x606ABB4 VA: 0x606ABB4
	public void DelMaskRegion(UiBriefboxDelMaskContext ctx) { }

	// RVA: 0x6069F58 Offset: 0x6069F58 VA: 0x6069F58
	private void RefreshContainer() { }

	// RVA: 0x606A5AC Offset: 0x606A5AC VA: 0x606A5AC
	private void RefreshContainerByWindowPos() { }

	// RVA: 0x606AA4C Offset: 0x606AA4C VA: 0x606AA4C
	private void RefreshViewData(UIClanBriefBoxParentController.EClanBriefBoxType type, UIClanBriefBoxParentController.EClanBriefBoxParentType parentType = 0) { }

	// RVA: 0x606AC24 Offset: 0x606AC24 VA: 0x606AC24
	private void CheckIsOverBound() { }

	// RVA: 0x606ADEC Offset: 0x606ADEC VA: 0x606ADEC
	private void OnSwitchBtnClick() { }

	// RVA: 0x606B000 Offset: 0x606B000 VA: 0x606B000
	private void OnRequestAccountInfoFinish(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x606B3BC Offset: 0x606B3BC VA: 0x606B3BC
	private void UpdateBriefBoxState(UiClanBriefboxChangeContext ctx) { }

	// RVA: 0x606B4B0 Offset: 0x606B4B0 VA: 0x606B4B0
	public void .ctor() { }

	// RVA: 0x606B4B8 Offset: 0x606B4B8 VA: 0x606B4B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x606B4C0 Offset: 0x606B4C0 VA: 0x606B4C0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EClanBriefBoxType // TypeDefIndex: 13560
{

	// Fields
	public int value__; // 0x0
	public const UIClanBriefBoxParentController.EClanBriefBoxType ClanInfo = 0;
	public const UIClanBriefBoxParentController.EClanBriefBoxType PopupBox = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EClanBriefBoxParentType // TypeDefIndex: 13561
{

	// Fields
	public int value__; // 0x0
	public const UIClanBriefBoxParentController.EClanBriefBoxParentType None = 0;
	public const UIClanBriefBoxParentController.EClanBriefBoxParentType LeaderBoard = 1;
	public const UIClanBriefBoxParentController.EClanBriefBoxParentType PersonalProfile = 2;
	public const UIClanBriefBoxParentController.EClanBriefBoxParentType QRCode = 3;
	public const UIClanBriefBoxParentController.EClanBriefBoxParentType ClanWarChampionship = 4;
}
