// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISeasonReplayDestinyWeaponOneController : UIBaseController, IUISeasonReplayItem // TypeDefIndex: 23415
{

	// Fields
	private UISeasonReplayDestinyWeaponOneView m_View; // 0xB0
	private UIModelSeasonReplay m_ModelSeasonReplay; // 0xB8
	private UIModelLeaderBoardTitle m_ModelLeaderboardTitle; // 0xC0
	private List<DestinyWeaponData> m_WeaponDatas; // 0xC8
	private UISeasonReplayDestinyWeaponItemController m_ItemCtrl; // 0xD0
	private GameObject m_ItemCameraGo; // 0xD8
	private Camera m_ItemCamera; // 0xE0
	private bool m_IsBR; // 0xE8
	private float m_PreviewItemPosX; // 0xEC
	private uint m_Ticket_SEASONREPLAYDESTINYWEAPONONETITLE_VFX; // 0xF0
	private const string InAnimClip = "UIFX_UISeasonReplayDestinyWeapon_One_In";
	private const string OutAnimClip = "UIFX_UISeasonReplayDestinyWeapon_One_Out";

	// Methods

	// RVA: 0x3F71364 Offset: 0x3F71364 VA: 0x3F71364
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F71410 Offset: 0x3F71410 VA: 0x3F71410 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F7192C Offset: 0x3F7192C VA: 0x3F7192C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3F71A54 Offset: 0x3F71A54 VA: 0x3F71A54 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F71B0C Offset: 0x3F71B0C VA: 0x3F71B0C
	private void OnAsyncLoadResFinished(uint ticket, bool success, Object obj) { }

	// RVA: 0x3F718AC Offset: 0x3F718AC VA: 0x3F718AC
	private void InitInput() { }

	// RVA: 0x3F71C34 Offset: 0x3F71C34 VA: 0x3F71C34 Slot: 58
	public void Init(bool isBR) { }

	// RVA: 0x3F71CBC Offset: 0x3F71CBC VA: 0x3F71CBC Slot: 56
	public void Selected(bool isFirstEnter) { }

	// RVA: 0x3F72258 Offset: 0x3F72258 VA: 0x3F72258 Slot: 57
	public void UnSelected() { }

	// RVA: 0x3F72368 Offset: 0x3F72368 VA: 0x3F72368 Slot: 59
	public void HidePreview() { }

	// RVA: 0x3F723D4 Offset: 0x3F723D4 VA: 0x3F723D4 Slot: 60
	public void RecoverPreview() { }

	// RVA: 0x3F72440 Offset: 0x3F72440 VA: 0x3F72440 Slot: 61
	public void HideView() { }

	// RVA: 0x3F7252C Offset: 0x3F7252C VA: 0x3F7252C Slot: 62
	public CombineScreenshotData BeforeCombineShare() { }

	// RVA: 0x3F72640 Offset: 0x3F72640 VA: 0x3F72640 Slot: 63
	public void AfterCombineShare() { }

	// RVA: 0x3F72764 Offset: 0x3F72764 VA: 0x3F72764 Slot: 64
	public void PrepareControllerBeforeScreenshot() { }

	// RVA: 0x3F7281C Offset: 0x3F7281C VA: 0x3F7281C
	public void PlayAnim() { }

	// RVA: 0x3F72948 Offset: 0x3F72948 VA: 0x3F72948
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x3F71E08 Offset: 0x3F71E08 VA: 0x3F71E08
	private void SetUIView() { }

	// RVA: 0x3F72A70 Offset: 0x3F72A70 VA: 0x3F72A70
	public void .ctor() { }

	// RVA: 0x3F72B08 Offset: 0x3F72B08 VA: 0x3F72B08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F72B10 Offset: 0x3F72B10 VA: 0x3F72B10
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3F72B18 Offset: 0x3F72B18 VA: 0x3F72B18
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
