// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISeasonReplayDestinyWeaponTwoController : UIBaseController, IUISeasonReplayItem // TypeDefIndex: 23417
{

	// Fields
	private UISeasonReplayDestinyWeaponTwoView m_View; // 0xB0
	private UIModelSeasonReplay m_ModelSeasonReplay; // 0xB8
	private UIModelLeaderBoardTitle m_ModelLeaderboardTitle; // 0xC0
	private GameObject m_ItemCameraGo; // 0xC8
	private Camera m_ItemCamera; // 0xD0
	private bool m_IsBR; // 0xD8
	private float m_PreviewItemPosX; // 0xDC
	private uint m_Ticket_SEASONREPLAYDESTINYWEAPONTWOTITLE_VFX; // 0xE0
	private List<DestinyWeaponData> m_WeaponDatas; // 0xE8
	private List<UISeasonReplayDestinyWeaponItemController> m_ItemCtrls; // 0xF0
	private const string InAnimClip = "UIFX_UISeasonReplayDestinyWeapon_Two_In";
	private const string OutAnimClip = "UIFX_UISeasonReplayDestinyWeapon_Two_Out";

	// Methods

	// RVA: 0x3F750C0 Offset: 0x3F750C0 VA: 0x3F750C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F7516C Offset: 0x3F7516C VA: 0x3F7516C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F756B0 Offset: 0x3F756B0 VA: 0x3F756B0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3F757D8 Offset: 0x3F757D8 VA: 0x3F757D8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F75890 Offset: 0x3F75890 VA: 0x3F75890
	private void OnAsyncLoadResFinished(uint ticket, bool success, Object obj) { }

	// RVA: 0x3F75608 Offset: 0x3F75608 VA: 0x3F75608
	private void InitInput() { }

	// RVA: 0x3F759B8 Offset: 0x3F759B8 VA: 0x3F759B8 Slot: 58
	public void Init(bool isBR) { }

	// RVA: 0x3F75A40 Offset: 0x3F75A40 VA: 0x3F75A40 Slot: 56
	public void Selected(bool isFirstEnter) { }

	// RVA: 0x3F76AAC Offset: 0x3F76AAC VA: 0x3F76AAC Slot: 57
	public void UnSelected() { }

	// RVA: 0x3F76BBC Offset: 0x3F76BBC VA: 0x3F76BBC Slot: 59
	public void HidePreview() { }

	// RVA: 0x3F76C28 Offset: 0x3F76C28 VA: 0x3F76C28 Slot: 60
	public void RecoverPreview() { }

	// RVA: 0x3F76C94 Offset: 0x3F76C94 VA: 0x3F76C94 Slot: 61
	public void HideView() { }

	// RVA: 0x3F76E78 Offset: 0x3F76E78 VA: 0x3F76E78 Slot: 62
	public CombineScreenshotData BeforeCombineShare() { }

	// RVA: 0x3F7707C Offset: 0x3F7707C VA: 0x3F7707C Slot: 63
	public void AfterCombineShare() { }

	// RVA: 0x3F77298 Offset: 0x3F77298 VA: 0x3F77298 Slot: 64
	public void PrepareControllerBeforeScreenshot() { }

	// RVA: 0x3F77350 Offset: 0x3F77350 VA: 0x3F77350
	public void PlayAnim() { }

	// RVA: 0x3F7747C Offset: 0x3F7747C VA: 0x3F7747C
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x3F75C78 Offset: 0x3F75C78 VA: 0x3F75C78
	private void SetUIView() { }

	// RVA: 0x3F775A4 Offset: 0x3F775A4 VA: 0x3F775A4
	private void SetWeaponDataText(UILabel label, DestinyWeaponData data, ERanking.SeasonReplayWeaponTag weaponTag) { }

	// RVA: 0x3F7767C Offset: 0x3F7767C VA: 0x3F7767C
	public void .ctor() { }

	// RVA: 0x3F77740 Offset: 0x3F77740 VA: 0x3F77740
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F77748 Offset: 0x3F77748 VA: 0x3F77748
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3F77750 Offset: 0x3F77750 VA: 0x3F77750
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
