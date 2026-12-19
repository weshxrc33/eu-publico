// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISeasonReplayDestinyWeaponThreeController : UIBaseController, IUISeasonReplayItem // TypeDefIndex: 23416
{

	// Fields
	private UISeasonReplayDestinyWeaponThreeView m_View; // 0xB0
	private UIModelSeasonReplay m_ModelSeasonReplay; // 0xB8
	private UIModelLeaderBoardTitle m_ModelLeaderboardTitle; // 0xC0
	private GameObject m_ItemCameraGo; // 0xC8
	private Camera m_ItemCamera; // 0xD0
	private bool m_IsBR; // 0xD8
	private float m_PreviewItemPosX; // 0xDC
	private uint m_Ticket_SEASONREPLAYDESTINYWEAPONTHREETITLE_VFX; // 0xE0
	private List<DestinyWeaponData> m_WeaponDatas; // 0xE8
	private List<UISeasonReplayDestinyWeaponItemController> m_ItemCtrls; // 0xF0
	private const string InAnimClip = "UIFX_UISeasonReplayDestinyWeapon_Three_In";
	private const string OutAnimClip = "UIFX_UISeasonReplayDestinyWeapon_Three_Out";
	private const float WeaponScaleCoefficient2_3 = 0.9;

	// Methods

	// RVA: 0x3F72B20 Offset: 0x3F72B20 VA: 0x3F72B20
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F72BCC Offset: 0x3F72BCC VA: 0x3F72BCC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F73138 Offset: 0x3F73138 VA: 0x3F73138 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3F73260 Offset: 0x3F73260 VA: 0x3F73260 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F73318 Offset: 0x3F73318 VA: 0x3F73318
	private void OnAsyncLoadResFinished(uint ticket, bool success, Object obj) { }

	// RVA: 0x3F73068 Offset: 0x3F73068 VA: 0x3F73068
	private void InitInput() { }

	// RVA: 0x3F73440 Offset: 0x3F73440 VA: 0x3F73440 Slot: 58
	public void Init(bool isBR) { }

	// RVA: 0x3F734C8 Offset: 0x3F734C8 VA: 0x3F734C8 Slot: 56
	public void Selected(bool isFirstEnter) { }

	// RVA: 0x3F74414 Offset: 0x3F74414 VA: 0x3F74414 Slot: 57
	public void UnSelected() { }

	// RVA: 0x3F74524 Offset: 0x3F74524 VA: 0x3F74524 Slot: 59
	public void HidePreview() { }

	// RVA: 0x3F74590 Offset: 0x3F74590 VA: 0x3F74590 Slot: 60
	public void RecoverPreview() { }

	// RVA: 0x3F745FC Offset: 0x3F745FC VA: 0x3F745FC Slot: 61
	public void HideView() { }

	// RVA: 0x3F747E0 Offset: 0x3F747E0 VA: 0x3F747E0 Slot: 62
	public CombineScreenshotData BeforeCombineShare() { }

	// RVA: 0x3F749E4 Offset: 0x3F749E4 VA: 0x3F749E4 Slot: 63
	public void AfterCombineShare() { }

	// RVA: 0x3F74C00 Offset: 0x3F74C00 VA: 0x3F74C00 Slot: 64
	public void PrepareControllerBeforeScreenshot() { }

	// RVA: 0x3F74CB8 Offset: 0x3F74CB8 VA: 0x3F74CB8
	public void PlayAnim() { }

	// RVA: 0x3F74DE4 Offset: 0x3F74DE4 VA: 0x3F74DE4
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x3F73700 Offset: 0x3F73700 VA: 0x3F73700
	private void SetUIView() { }

	// RVA: 0x3F74F0C Offset: 0x3F74F0C VA: 0x3F74F0C
	private void SetWeaponDataText(UILabel label, DestinyWeaponData data, ERanking.SeasonReplayWeaponTag weaponTag) { }

	// RVA: 0x3F74FE4 Offset: 0x3F74FE4 VA: 0x3F74FE4
	public void .ctor() { }

	// RVA: 0x3F750A8 Offset: 0x3F750A8 VA: 0x3F750A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F750B0 Offset: 0x3F750B0 VA: 0x3F750B0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3F750B8 Offset: 0x3F750B8 VA: 0x3F750B8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
