// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyOptionalDownloaderController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22569
{

	// Fields
	private const float CIRCLE_SPEED = 0.2;
	private UIModelOptionalDownload m_Model; // 0xB0
	private UILobbyOptionalDownloaderView m_View; // 0xB8
	private bool m_isShowTips; // 0xC0
	private bool m_ContentShow; // 0xC1
	private bool m_NeedCheckTips; // 0xC2
	private UITipsNormalController m_GiftTipsCtrl; // 0xC8
	private EDownloadContextState lastMode; // 0xD0

	// Methods

	// RVA: 0x3B66824 Offset: 0x3B66824 VA: 0x3B66824
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B668D0 Offset: 0x3B668D0 VA: 0x3B668D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B66F44 Offset: 0x3B66F44 VA: 0x3B66F44 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3B670A4 Offset: 0x3B670A4 VA: 0x3B670A4
	private void Update() { }

	// RVA: 0x3B66D3C Offset: 0x3B66D3C VA: 0x3B66D3C
	private void UpdateGiftTips() { }

	// RVA: 0x3B671B8 Offset: 0x3B671B8 VA: 0x3B671B8
	private void OnControlBtnClick() { }

	// RVA: 0x3B67378 Offset: 0x3B67378 VA: 0x3B67378
	private void OnTipsClose() { }

	// RVA: 0x3B673D8 Offset: 0x3B673D8 VA: 0x3B673D8
	private void OnFlyInNotify(UiOptionaldownloadFlyinContext data) { }

	// RVA: 0x3B67B9C Offset: 0x3B67B9C VA: 0x3B67B9C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B67E40 Offset: 0x3B67E40 VA: 0x3B67E40 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B67ECC Offset: 0x3B67ECC VA: 0x3B67ECC
	public void .ctor() { }

	// RVA: 0x3B67F64 Offset: 0x3B67F64 VA: 0x3B67F64
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B67F6C Offset: 0x3B67F6C VA: 0x3B67F6C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
