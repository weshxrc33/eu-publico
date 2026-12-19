// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2GiftSendCheckTipController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22696
{

	// Fields
	private UIMallV2GiftSendCheckTipView m_View; // 0xB0
	private UIModelMall m_ModelMall; // 0xB8
	private List<FriendInfo> m_FriendList; // 0xC0
	private GiftItem m_SelectedGift; // 0xC8
	private List<UIMallV2GiftSendCheckTipItemController> m_ItemList; // 0xD0
	public bool isRepeat; // 0xD8
	private const int m_BeginBGHight = 46;
	private const int m_EndBGHight = 52;
	private const int m_MaxBGHight = 150;
	private const int m_BeginPosition = -55;
	private uint m_DelayCallId; // 0xDC

	// Methods

	// RVA: 0x3C19EF8 Offset: 0x3C19EF8 VA: 0x3C19EF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C19FA4 Offset: 0x3C19FA4 VA: 0x3C19FA4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C1A1B4 Offset: 0x3C1A1B4 VA: 0x3C1A1B4
	public void RefreshDataAndRequest(List<FriendInfo> receiversList, GiftItem selectedGift, bool isPrime) { }

	// RVA: 0x3C1A844 Offset: 0x3C1A844 VA: 0x3C1A844
	private void RefreshRepeatList(List<CSCheckOwnedBeforeSendGiftRes.GiftSource> giftSourceList) { }

	// RVA: 0x3C1A4CC Offset: 0x3C1A4CC VA: 0x3C1A4CC
	private void RefreshShowState(bool isStart) { }

	// RVA: 0x3C1AF0C Offset: 0x3C1AF0C VA: 0x3C1AF0C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C1AFD8 Offset: 0x3C1AFD8 VA: 0x3C1AFD8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3C1B064 Offset: 0x3C1B064 VA: 0x3C1B064 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3C1B194 Offset: 0x3C1B194 VA: 0x3C1B194
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C1B24C Offset: 0x3C1B24C VA: 0x3C1B24C
	private void <RefreshRepeatList>b__14_0() { }

	// RVA: 0x3C1B254 Offset: 0x3C1B254 VA: 0x3C1B254
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C1B25C Offset: 0x3C1B25C VA: 0x3C1B25C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22695
{

	// Fields
	public static readonly UIMallV2GiftSendCheckTipController.<>c <>9; // 0x0
	public static Func<FriendInfo, ulong> <>9__13_0; // 0x8

	// Methods

	// RVA: 0x3C1B264 Offset: 0x3C1B264 VA: 0x3C1B264
	private static void .cctor() { }

	// RVA: 0x3C1B2C8 Offset: 0x3C1B2C8 VA: 0x3C1B2C8
	public void .ctor() { }

	// RVA: 0x3C1B2D0 Offset: 0x3C1B2D0 VA: 0x3C1B2D0
	internal ulong <RefreshDataAndRequest>b__13_0(FriendInfo a) { }
}
