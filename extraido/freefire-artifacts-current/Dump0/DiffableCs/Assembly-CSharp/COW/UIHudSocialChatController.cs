// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSocialChatController : UIBaseController, IUIModelDataChangeObserver, ITipsDelegate // TypeDefIndex: 22053
{

	// Fields
	private const uint VISIBILITY_STATE_CAMERAMODE = 268435456;
	private UIHudSocialChatView m_View; // 0xB0
	private UIModelChat m_ModelChat; // 0xB8
	private UIModelGroup m_ModelGroup; // 0xC0
	private UIModelCustomRoom m_ModelCustomRoom; // 0xC8
	private UIChatParentController m_ChatController; // 0xD0
	private int m_MessageLabelOrigWidth; // 0xD8
	private uint m_MessageDispearCallID; // 0xDC
	private bool m_IsCustomRoom; // 0xE0
	private UITipsNormalController m_ChatRedPoint; // 0xE8

	// Methods

	// RVA: 0x38EF224 Offset: 0x38EF224 VA: 0x38EF224
	public static ResourceID GetResourceID() { }

	// RVA: 0x38EF2D0 Offset: 0x38EF2D0 VA: 0x38EF2D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38EF9CC Offset: 0x38EF9CC VA: 0x38EF9CC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x38EFC94 Offset: 0x38EFC94 VA: 0x38EFC94 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x38EFDD0 Offset: 0x38EFDD0 VA: 0x38EFDD0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38EFE94 Offset: 0x38EFE94 VA: 0x38EFE94
	public void SetIsCustomRoom(bool isCustomRoom) { }

	// RVA: 0x38EF958 Offset: 0x38EF958 VA: 0x38EF958
	private void OnCameraModeChanged(bool isOpen) { }

	// RVA: 0x38EFF00 Offset: 0x38EFF00 VA: 0x38EFF00
	private void OnChatClick() { }

	// RVA: 0x38F0310 Offset: 0x38F0310 VA: 0x38F0310
	private void OnChatMessageBtnClick() { }

	// RVA: 0x38F00D0 Offset: 0x38F00D0 VA: 0x38F00D0
	private void ShowChatController(EChannel.ChannelType toChannel, ulong roomId = 0) { }

	// RVA: 0x38F0508 Offset: 0x38F0508 VA: 0x38F0508
	private void OnRecruitTeammateBtn() { }

	// RVA: 0x38F05BC Offset: 0x38F05BC VA: 0x38F05BC
	private void OnChatRecruitBtnClick() { }

	// RVA: 0x38F0774 Offset: 0x38F0774 VA: 0x38F0774
	private void RefreshLatestMessage() { }

	// RVA: 0x38F0A9C Offset: 0x38F0A9C VA: 0x38F0A9C
	private void OnChatMessageLabelScrollFinish() { }

	// RVA: 0x38F0BB8 Offset: 0x38F0BB8 VA: 0x38F0BB8
	private void RefreshRecruitBtn() { }

	// RVA: 0x38EFA38 Offset: 0x38EFA38 VA: 0x38EFA38
	private void OnChatGroupInfoChange() { }

	// RVA: 0x38F0D28 Offset: 0x38F0D28 VA: 0x38F0D28 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x38F0F20 Offset: 0x38F0F20 VA: 0x38F0F20 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x38F0FAC Offset: 0x38F0FAC VA: 0x38F0FAC Slot: 58
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x38F11E4 Offset: 0x38F11E4 VA: 0x38F11E4
	public void .ctor() { }

	// RVA: 0x38F126C Offset: 0x38F126C VA: 0x38F126C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38F1274 Offset: 0x38F1274 VA: 0x38F1274
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x38F127C Offset: 0x38F127C VA: 0x38F127C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x38F1284 Offset: 0x38F1284 VA: 0x38F1284
	public void <>iFixBaseProxy_OnUIDestory() { }
}
