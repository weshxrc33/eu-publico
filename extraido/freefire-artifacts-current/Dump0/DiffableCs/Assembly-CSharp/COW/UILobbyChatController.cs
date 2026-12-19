// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyChatController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22535
{

	// Fields
	private UILobbyChatView m_View; // 0xB0
	private UIModelChat m_ChatModel; // 0xB8
	private UIModelGroup m_GroupModel; // 0xC0
	private uint m_MessageDispearCallID; // 0xC8
	private int m_MessageLabelOrigWidth; // 0xCC
	private bool m_HideBtn; // 0xD0

	// Methods

	// RVA: 0x3B4BEF8 Offset: 0x3B4BEF8 VA: 0x3B4BEF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B4BFA4 Offset: 0x3B4BFA4 VA: 0x3B4BFA4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B4C80C Offset: 0x3B4C80C VA: 0x3B4C80C
	private void OnChatRecruitBtnClick() { }

	// RVA: 0x3B4C9BC Offset: 0x3B4C9BC VA: 0x3B4C9BC
	private void OnRecruitBtnClick() { }

	// RVA: 0x3B4D228 Offset: 0x3B4D228 VA: 0x3B4D228
	private void OnFastSendGiftBtnClick() { }

	// RVA: 0x3B4D710 Offset: 0x3B4D710 VA: 0x3B4D710
	private void OnChatMessageBtnClick() { }

	// RVA: 0x3B4D910 Offset: 0x3B4D910 VA: 0x3B4D910 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3B4DB58 Offset: 0x3B4DB58 VA: 0x3B4DB58
	public void OnChatBtnClick() { }

	// RVA: 0x3B4DEE4 Offset: 0x3B4DEE4 VA: 0x3B4DEE4 Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B4DFF4 Offset: 0x3B4DFF4 VA: 0x3B4DFF4
	private void RefreshLatestMessage() { }

	// RVA: 0x3B4E28C Offset: 0x3B4E28C VA: 0x3B4E28C
	private void OnScrollFinish() { }

	// RVA: 0x3B4E394 Offset: 0x3B4E394 VA: 0x3B4E394 Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B4C594 Offset: 0x3B4C594 VA: 0x3B4C594
	private void RefreshBtnState() { }

	// RVA: 0x3B4E420 Offset: 0x3B4E420 VA: 0x3B4E420
	public void .ctor() { }

	// RVA: 0x3B4E4A8 Offset: 0x3B4E4A8 VA: 0x3B4E4A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B4E4B0 Offset: 0x3B4E4B0 VA: 0x3B4E4B0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22534
{

	// Fields
	public static readonly UILobbyChatController.<>c <>9; // 0x0
	public static Converter<GroupMemberInfo, FriendInfo> <>9__10_0; // 0x8

	// Methods

	// RVA: 0x3B4E4B8 Offset: 0x3B4E4B8 VA: 0x3B4E4B8
	private static void .cctor() { }

	// RVA: 0x3B4E51C Offset: 0x3B4E51C VA: 0x3B4E51C
	public void .ctor() { }

	// RVA: 0x3B4E524 Offset: 0x3B4E524 VA: 0x3B4E524
	internal FriendInfo <OnFastSendGiftBtnClick>b__10_0(GroupMemberInfo teammate) { }
}
