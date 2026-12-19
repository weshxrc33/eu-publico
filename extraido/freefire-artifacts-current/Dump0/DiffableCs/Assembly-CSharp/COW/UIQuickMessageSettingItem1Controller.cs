// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIQuickMessageSettingItem1Controller : UIBaseController, UITable2.IUITable2Item, IQuickMsgItemData, IUIModelDataChangeObserver // TypeDefIndex: 23209
{

	// Fields
	private UIQuickMessageSettingItem1View m_View; // 0xB0
	private UIModelQuickMessage m_ModelQuickMessage; // 0xB8
	private UIQuickMessageSettingController m_Parent; // 0xC0
	private bool m_NeedDownload; // 0xC8
	private UINewDownloadInfoController m_DownloadCtrl; // 0xD0
	private uint m_MsgId; // 0xD8
	private GameObject m_GlowVoice; // 0xE0
	private GameObject m_Icon; // 0xE8
	private const uint m_QuickMessageTxtColor = 535887728;
	private const uint m_QuickMessageTxtLockColor = 285175920;
	private const uint m_QuickMessageTxtPlayColor = 285147320;
	private GameObject m_NewItemVFX; // 0xF0
	private UIModelInventory m_ModelInventory; // 0xF8
	private CSVBaseData m_Data; // 0x100

	// Properties
	public uint MsgId { get; }
	public uint Type { get; }

	// Methods

	// RVA: 0x3E93654 Offset: 0x3E93654 VA: 0x3E93654
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E93700 Offset: 0x3E93700 VA: 0x3E93700 Slot: 59
	public uint get_MsgId() { }

	// RVA: 0x3E93760 Offset: 0x3E93760 VA: 0x3E93760 Slot: 60
	public uint get_Type() { }

	// RVA: 0x3E937C0 Offset: 0x3E937C0 VA: 0x3E937C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E93B30 Offset: 0x3E93B30 VA: 0x3E93B30
	public void RefreshAfterCreate() { }

	// RVA: 0x3E93DA0 Offset: 0x3E93DA0 VA: 0x3E93DA0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3E93EB4 Offset: 0x3E93EB4 VA: 0x3E93EB4
	private void OnBtnClick() { }

	// RVA: 0x3E9459C Offset: 0x3E9459C VA: 0x3E9459C
	private void OnGoPosBtnClick() { }

	// RVA: 0x3E94700 Offset: 0x3E94700 VA: 0x3E94700 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x3E948C0 Offset: 0x3E948C0 VA: 0x3E948C0 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x3E94958 Offset: 0x3E94958 VA: 0x3E94958 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x3E949F0 Offset: 0x3E949F0 VA: 0x3E949F0 Slot: 61
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E952DC Offset: 0x3E952DC VA: 0x3E952DC Slot: 62
	public uint GetInterestedPropID(UIBaseModel model) { }

	[IDTag(1)]
	// RVA: 0x3E94790 Offset: 0x3E94790 VA: 0x3E94790
	private void RefreshUI(object data) { }

	[IDTag(0)]
	// RVA: 0x3E95398 Offset: 0x3E95398 VA: 0x3E95398
	private void RefreshUI(CSVBaseData data) { }

	// RVA: 0x3E95010 Offset: 0x3E95010 VA: 0x3E95010
	private void RefreshGoPos(IngameQuickChatItemData chatItemData) { }

	// RVA: 0x3E95CD8 Offset: 0x3E95CD8 VA: 0x3E95CD8
	private void ShowVoicePlayingVfx(bool value) { }

	// RVA: 0x3E94BA0 Offset: 0x3E94BA0 VA: 0x3E94BA0
	private void RefreshDownloadView() { }

	// RVA: 0x3E9400C Offset: 0x3E9400C VA: 0x3E9400C
	private void DownloadSecondConfirmWnd() { }

	// RVA: 0x3E960EC Offset: 0x3E960EC VA: 0x3E960EC
	private void DownloadRes() { }

	// RVA: 0x3E95BC0 Offset: 0x3E95BC0 VA: 0x3E95BC0
	private void ClearDownloadView() { }

	// RVA: 0x3E96348 Offset: 0x3E96348 VA: 0x3E96348
	public void .ctor() { }

	// RVA: 0x3E963D0 Offset: 0x3E963D0 VA: 0x3E963D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E963D8 Offset: 0x3E963D8 VA: 0x3E963D8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
