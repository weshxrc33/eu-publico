// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisChatController : UIBaseController, IEasyList // TypeDefIndex: 17948
{

	// Fields
	private UIHudMetropolisChatView m_View; // 0xB0
	public UIHudMetropolisChatController.ETab m_Tab; // 0xB8
	private UIModelMetropolis m_ModelMetropolis; // 0xC0
	private TouchScreenKeyboard m_CurKeyBoard; // 0xC8
	private string m_CachedText; // 0xD0
	private float m_SendCD; // 0xD8
	private string CHAT_MESSAGE_TXT; // 0xE0
	private string WORLD_CHANNEL_TITLE; // 0xE8
	private string POLICE_CHANNEL_TITLE; // 0xF0
	private string CRIMINAL_CHANNEL_TITLE; // 0xF8
	private string m_FactionTitle; // 0x100

	// Methods

	// RVA: 0x24FE438 Offset: 0x24FE438 VA: 0x24FE438
	public static ResourceID GetResourceID() { }

	// RVA: 0x24FE4E4 Offset: 0x24FE4E4 VA: 0x24FE4E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24FF4C0 Offset: 0x24FF4C0 VA: 0x24FF4C0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x24FF560 Offset: 0x24FF560 VA: 0x24FF560 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x24FF640 Offset: 0x24FF640 VA: 0x24FF640 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x24FF6B0 Offset: 0x24FF6B0 VA: 0x24FF6B0
	private void Update() { }

	// RVA: 0x24FFB14 Offset: 0x24FFB14 VA: 0x24FFB14
	private void OnLocalPlayerFactionChange(int value) { }

	// RVA: 0x24FFB7C Offset: 0x24FFB7C VA: 0x24FFB7C
	private void OnChatUpdate() { }

	// RVA: 0x24FFBDC Offset: 0x24FFBDC VA: 0x24FFBDC
	private void OnClickCloseBtn() { }

	// RVA: 0x24FF738 Offset: 0x24FF738 VA: 0x24FF738
	private void UpdateKeyBoard() { }

	// RVA: 0x24FFF90 Offset: 0x24FFF90 VA: 0x24FFF90
	private void OnChatBtnClick() { }

	// RVA: 0x250003C Offset: 0x250003C VA: 0x250003C
	private void OnSendBtnClick() { }

	// RVA: 0x2500634 Offset: 0x2500634 VA: 0x2500634
	private void OnBubbleClick() { }

	// RVA: 0x25006B4 Offset: 0x25006B4 VA: 0x25006B4
	private void OnMuteClick() { }

	// RVA: 0x2500750 Offset: 0x2500750 VA: 0x2500750
	private void OnUnMuteClick() { }

	// RVA: 0x25007EC Offset: 0x25007EC VA: 0x25007EC
	private void OnClickWorldTab() { }

	// RVA: 0x25008F8 Offset: 0x25008F8 VA: 0x25008F8
	private void OnClickFactionTab() { }

	// RVA: 0x2500A0C Offset: 0x2500A0C VA: 0x2500A0C
	private void OnStartDragMessage() { }

	// RVA: 0x2500A84 Offset: 0x2500A84 VA: 0x2500A84
	private void OnStopDragMessage() { }

	// RVA: 0x24FFCAC Offset: 0x24FFCAC VA: 0x24FFCAC
	private string Validate(string val) { }

	// RVA: 0x2500490 Offset: 0x2500490 VA: 0x2500490
	private EMetropolisChatChannel GetCurrentChannel() { }

	// RVA: 0x24FED88 Offset: 0x24FED88 VA: 0x24FED88
	private void RefreshFactionTab() { }

	// RVA: 0x24FF2DC Offset: 0x24FF2DC VA: 0x24FF2DC
	private void RefreshMuteInfo() { }

	// RVA: 0x24FF048 Offset: 0x24FF048 VA: 0x24FF048
	public void RefreshMessageList() { }

	// RVA: 0x2500B94 Offset: 0x2500B94 VA: 0x2500B94
	public void .ctor() { }

	// RVA: 0x2500C88 Offset: 0x2500C88 VA: 0x2500C88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2500C90 Offset: 0x2500C90 VA: 0x2500C90
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETab // TypeDefIndex: 17947
{

	// Fields
	public int value__; // 0x0
	public const UIHudMetropolisChatController.ETab World = 0;
	public const UIHudMetropolisChatController.ETab Faction = 1;
}
