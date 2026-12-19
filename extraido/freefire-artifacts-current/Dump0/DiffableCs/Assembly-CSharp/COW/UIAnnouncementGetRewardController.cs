// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAnnouncementGetRewardController : UIPopupWindowController // TypeDefIndex: 19729
{

	// Fields
	private UIAnnouncementGetRewardViewExt m_View; // 0xF0
	private RewardBtn m_BtnData; // 0xF8
	public Dictionary<int, UIAwardItemController> m_SelectedDict; // 0x100
	private int m_EquippedSuccessNum; // 0x108
	private bool m_HaveShowFailTip; // 0x10C
	private const float m_AutoCloseSecond = 1;
	private uint m_AutoCloseDC; // 0x110
	private bool m_EnableOKBtn; // 0x114
	private uint previewItemID; // 0x118
	private int quality; // 0x11C

	// Methods

	// RVA: 0x2D11770 Offset: 0x2D11770 VA: 0x2D11770
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D1181C Offset: 0x2D1181C VA: 0x2D1181C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D11EDC Offset: 0x2D11EDC VA: 0x2D11EDC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2D11FC8 Offset: 0x2D11FC8 VA: 0x2D11FC8
	public void ShowAwardList(List<BaseItemInfo> infoList, string reward_title, RewardBtn btn_data, string transfer_hint) { }

	// RVA: 0x2D12CE0 Offset: 0x2D12CE0 VA: 0x2D12CE0
	private bool IsCanEquip(uint itemId) { }

	// RVA: 0x2D12A88 Offset: 0x2D12A88 VA: 0x2D12A88
	private void SetEquipBtnStats(List<UIAwardItemController> awardList) { }

	// RVA: 0x2D12624 Offset: 0x2D12624 VA: 0x2D12624
	private void SetEquipToggleStats(List<UIAwardItemController> awardList) { }

	// RVA: 0x2D12E84 Offset: 0x2D12E84 VA: 0x2D12E84
	private void OnFastEquipClick() { }

	// RVA: 0x2D13B20 Offset: 0x2D13B20 VA: 0x2D13B20
	private void OnOKBtnClick() { }

	// RVA: 0x2D13BBC Offset: 0x2D13BBC VA: 0x2D13BBC
	private void OnBannerEquipResult(UiCollectionBannerUpdateContext ctx) { }

	// RVA: 0x2D13FD0 Offset: 0x2D13FD0 VA: 0x2D13FD0
	private void OnHeadPicEquipResult(UiCollectionHeadpicUpdateContext ctx) { }

	// RVA: 0x2D140AC Offset: 0x2D140AC VA: 0x2D140AC
	private void OnCommonEquipResult(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x2D14338 Offset: 0x2D14338 VA: 0x2D14338
	private void OnClothEquipResult(UiAvatarClothUpdateContext ctx) { }

	// RVA: 0x2D13D6C Offset: 0x2D13D6C VA: 0x2D13D6C
	private void OnEquipSuccess() { }

	// RVA: 0x2D13EC4 Offset: 0x2D13EC4 VA: 0x2D13EC4
	private void OnEquipFail() { }

	// RVA: 0x2D14414 Offset: 0x2D14414 VA: 0x2D14414
	private void AutoClose() { }

	// RVA: 0x2D1452C Offset: 0x2D1452C VA: 0x2D1452C
	private void OnGoToSharePreviewClick() { }

	// RVA: 0x2D14648 Offset: 0x2D14648 VA: 0x2D14648 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2D14714 Offset: 0x2D14714 VA: 0x2D14714 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D14AA0 Offset: 0x2D14AA0 VA: 0x2D14AA0
	public void .ctor() { }

	// RVA: 0x2D14B34 Offset: 0x2D14B34 VA: 0x2D14B34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D14B3C Offset: 0x2D14B3C VA: 0x2D14B3C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2D14B44 Offset: 0x2D14B44 VA: 0x2D14B44
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2D14B4C Offset: 0x2D14B4C VA: 0x2D14B4C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
