// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDShareBannerController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22005
{

	// Fields
	private UIHUDShareBannerView m_View; // 0xB0
	private UIModelSetting m_ModelSetting; // 0xB8
	private UIModelFriends m_ModelFriends; // 0xC0
	private UIModelCDNAd m_ModelCDNAd; // 0xC8
	private string m_ShareCode; // 0xD0
	private bool m_hasSendRequest; // 0xD8

	// Methods

	// RVA: 0x38C057C Offset: 0x38C057C VA: 0x38C057C
	public static ResourceID GetResourceID() { }

	// RVA: 0x38C0630 Offset: 0x38C0630 VA: 0x38C0630 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38C0AA0 Offset: 0x38C0AA0 VA: 0x38C0AA0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38C0B04 Offset: 0x38C0B04 VA: 0x38C0B04
	public void SetViewData(MessageInfo msgInfo) { }

	// RVA: 0x38C0CF4 Offset: 0x38C0CF4 VA: 0x38C0CF4
	public void SetPanelDepth(int depth) { }

	// RVA: 0x38C0944 Offset: 0x38C0944 VA: 0x38C0944
	private void InitHUDIcon() { }

	// RVA: 0x38C0DF8 Offset: 0x38C0DF8 VA: 0x38C0DF8
	private void OnLinkClick() { }

	// RVA: 0x38C1198 Offset: 0x38C1198 VA: 0x38C1198
	private void HandleUseHudSettingRes(CSUseHudSettingsShareCodeRes data) { }

	// RVA: 0x38C18E4 Offset: 0x38C18E4 VA: 0x38C18E4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x38C1970 Offset: 0x38C1970 VA: 0x38C1970 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x38C1BC4 Offset: 0x38C1BC4 VA: 0x38C1BC4
	public void .ctor() { }

	// RVA: 0x38C1C4C Offset: 0x38C1C4C VA: 0x38C1C4C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38C1C54 Offset: 0x38C1C54 VA: 0x38C1C54
	public void <>iFixBaseProxy_OnUIDestory() { }
}
