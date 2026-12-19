// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2GiftSendController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 17709
{

	// Fields
	private UIMallV2GiftSendView m_View; // 0xF0
	private UIModelGift m_ModelGift; // 0xF8
	private UIModelMall m_ModelMall; // 0x100
	private GiftItem m_SelectedGift; // 0x108
	private string m_ReceiversName; // 0x110
	private int m_ItemCount; // 0x118
	private bool m_ApplyAll; // 0x11C
	private EGiftSendSource m_GiftSource; // 0x120
	private bool m_IsPrime; // 0x124
	private string m_DefaultString; // 0x128
	private string m_CurrentString; // 0x130
	private List<FriendInfo> m_FriendList; // 0x138
	private List<UIMallV2GiftReceiverController> m_ReceiverList; // 0x140
	private Dictionary<ulong, string> m_MessageDict; // 0x148
	private UIMallV2GiftSendCheckTipController m_GiftSendCheckTipCtrl; // 0x150
	private FriendInfo m_CurFriendInfo; // 0x158
	private UIBaseProfileInfoController m_ProfileInfoController; // 0x160

	// Methods

	// RVA: 0x23EF7F4 Offset: 0x23EF7F4 VA: 0x23EF7F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x23EF8A0 Offset: 0x23EF8A0 VA: 0x23EF8A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23EFE40 Offset: 0x23EFE40 VA: 0x23EFE40
	private void OnSendBtnClick() { }

	// RVA: 0x23F0648 Offset: 0x23F0648 VA: 0x23F0648 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x23F077C Offset: 0x23F077C VA: 0x23F077C
	private void ProcessAnimEvent(string data) { }

	// RVA: 0x23F08AC Offset: 0x23F08AC VA: 0x23F08AC Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x23F083C Offset: 0x23F083C VA: 0x23F083C
	private void ShowContainer() { }

	// RVA: 0x23F0D70 Offset: 0x23F0D70 VA: 0x23F0D70
	public void ShowGiftMessage(List<FriendInfo> receiversList, GiftItem selectedGift, int itemCount, EGiftSendSource source = 0, bool isPrime = false) { }

	// RVA: 0x23F1874 Offset: 0x23F1874 VA: 0x23F1874
	public void ShowRepeatTips() { }

	// RVA: 0x23F12CC Offset: 0x23F12CC VA: 0x23F12CC
	private void LoadFriendList() { }

	// RVA: 0x23F1A18 Offset: 0x23F1A18 VA: 0x23F1A18
	private void SelectFriend(int index) { }

	// RVA: 0x23F1CA8 Offset: 0x23F1CA8 VA: 0x23F1CA8
	private void OnInputChange() { }

	// RVA: 0x23F1DA0 Offset: 0x23F1DA0 VA: 0x23F1DA0
	private void OnMutliInputChange() { }

	// RVA: 0x23F1AF4 Offset: 0x23F1AF4 VA: 0x23F1AF4
	private void RefreshFriendInfo(FriendInfo friendInfo) { }

	// RVA: 0x23F1E98 Offset: 0x23F1E98 VA: 0x23F1E98
	private void OnCloseBtnClick() { }

	// RVA: 0x23F2114 Offset: 0x23F2114 VA: 0x23F2114 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x23F2178 Offset: 0x23F2178 VA: 0x23F2178 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x23EF6A4 Offset: 0x23EF6A4 VA: 0x23EF6A4
	public GiftItem GetSelectedGift() { }

	// RVA: 0x23EF704 Offset: 0x23EF704 VA: 0x23EF704
	public uint GetSelectedItemCount() { }

	// RVA: 0x23F2204 Offset: 0x23F2204 VA: 0x23F2204
	public void .ctor() { }

	// RVA: 0x23F2354 Offset: 0x23F2354 VA: 0x23F2354
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23F235C Offset: 0x23F235C VA: 0x23F235C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x23F2364 Offset: 0x23F2364 VA: 0x23F2364
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17708
{

	// Fields
	public static readonly UIMallV2GiftSendController.<>c <>9; // 0x0
	public static Func<FriendInfo, ulong> <>9__17_0; // 0x8

	// Methods

	// RVA: 0x23F236C Offset: 0x23F236C VA: 0x23F236C
	private static void .cctor() { }

	// RVA: 0x23F23D0 Offset: 0x23F23D0 VA: 0x23F23D0
	public void .ctor() { }

	// RVA: 0x23F23D8 Offset: 0x23F23D8 VA: 0x23F23D8
	internal ulong <OnSendBtnClick>b__17_0(FriendInfo a) { }
}
