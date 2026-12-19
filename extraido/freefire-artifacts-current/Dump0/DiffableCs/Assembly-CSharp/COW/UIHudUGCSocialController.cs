// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudUGCSocialController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19526
{

	// Fields
	private const uint VISIBILITY_STATE_CAMERAMODE = 268435456;
	private UIHudUGCSocialView m_View; // 0xB0
	private UIModelInGameChat m_ModelChat; // 0xB8
	private UIModelAntiAddiction m_ModelAntiAddiction; // 0xC0
	private int m_MessageLabelOrigWidth; // 0xC8
	private bool m_DefaultLatestMessageEncoding; // 0xCC
	private uint m_MessageDispearCallID; // 0xD0
	private bool m_IsShowUGCLobbyContainer; // 0xD4
	private UITipsNormalController m_ChatRedPoint; // 0xD8

	// Methods

	// RVA: 0x2C12274 Offset: 0x2C12274 VA: 0x2C12274
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C12328 Offset: 0x2C12328 VA: 0x2C12328 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C12B3C Offset: 0x2C12B3C VA: 0x2C12B3C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2C12A04 Offset: 0x2C12A04 VA: 0x2C12A04
	private void OnCameraModeChanged(bool isOpen) { }

	// RVA: 0x2C12CA8 Offset: 0x2C12CA8 VA: 0x2C12CA8
	private void RefreshUGCLobbyShowState(bool state) { }

	// RVA: 0x2C12D10 Offset: 0x2C12D10 VA: 0x2C12D10
	private void OnChatClick() { }

	// RVA: 0x2C1341C Offset: 0x2C1341C VA: 0x2C1341C
	private void OnChatMessageBtnClick() { }

	// RVA: 0x2C1347C Offset: 0x2C1347C VA: 0x2C1347C
	private void OnFriendListBtnClick() { }

	// RVA: 0x2C12D70 Offset: 0x2C12D70 VA: 0x2C12D70
	private void ShowChatController() { }

	// RVA: 0x2C13610 Offset: 0x2C13610 VA: 0x2C13610
	private void RefreshLatestMessage() { }

	// RVA: 0x2C14010 Offset: 0x2C14010 VA: 0x2C14010
	private void OnChatMessageLabelScrollFinish() { }

	// RVA: 0x2C13B68 Offset: 0x2C13B68 VA: 0x2C13B68
	private ChatStickerData GetStickerData(string message) { }

	// RVA: 0x2C13DB0 Offset: 0x2C13DB0 VA: 0x2C13DB0
	private void SetLatestMessageContent(string message, ChatStickerData stickerData, bool isSystemMessage = false) { }

	// RVA: 0x2C128DC Offset: 0x2C128DC VA: 0x2C128DC
	private void ResetLatestMessageSticker() { }

	// RVA: 0x2C1410C Offset: 0x2C1410C VA: 0x2C1410C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2C14250 Offset: 0x2C14250 VA: 0x2C14250 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2C142DC Offset: 0x2C142DC VA: 0x2C142DC
	public void RefreshChatFeatureState() { }

	// RVA: 0x2C12A78 Offset: 0x2C12A78 VA: 0x2C12A78
	public void RefreshSocialFeatureState() { }

	// RVA: 0x2C1441C Offset: 0x2C1441C VA: 0x2C1441C
	public void .ctor() { }

	// RVA: 0x2C144A4 Offset: 0x2C144A4 VA: 0x2C144A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C144AC Offset: 0x2C144AC VA: 0x2C144AC
	public void <>iFixBaseProxy_OnUIClose() { }
}
