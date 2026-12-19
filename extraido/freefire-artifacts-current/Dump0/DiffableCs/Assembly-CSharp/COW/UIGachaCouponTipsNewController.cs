// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaCouponTipsNewController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20885
{

	// Fields
	protected UIGachaCouponTipsNewView m_View; // 0xB0
	protected uint m_ChestID; // 0xB8
	protected const int MaxRowCount = 3;
	protected const int MaxSourceChannelCount = 3;
	protected UIModelGacha m_ModelGacha; // 0xC0
	protected List<UIStandardItemMiniController> m_CouponCtrlList; // 0xC8
	protected List<UIModelBigEvent.TokenTipsData> m_SourceChannelList; // 0xD0
	protected List<GameObject> m_SourceChannelGoList; // 0xD8
	protected List<UILabel> m_SourceChannelLabelList; // 0xE0
	protected List<UIButton> m_SourceChannelButtonList; // 0xE8

	// Methods

	// RVA: 0x32C5B14 Offset: 0x32C5B14 VA: 0x32C5B14
	public static ResourceID GetResourceID() { }

	// RVA: 0x32C5BC8 Offset: 0x32C5BC8 VA: 0x32C5BC8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32C63B8 Offset: 0x32C63B8 VA: 0x32C63B8
	private void OnMaskBtnClick() { }

	// RVA: 0x32C5E84 Offset: 0x32C5E84 VA: 0x32C5E84
	private void InitViewData() { }

	// RVA: 0x32C6414 Offset: 0x32C6414 VA: 0x32C6414 Slot: 58
	public virtual void SetViewData(uint chestID) { }

	// RVA: 0x32C64D8 Offset: 0x32C64D8 VA: 0x32C64D8 Slot: 59
	protected virtual void RefreshCouponList() { }

	// RVA: 0x32C6E98 Offset: 0x32C6E98 VA: 0x32C6E98 Slot: 60
	protected virtual void RefreshSourceChannel() { }

	// RVA: 0x32C75E8 Offset: 0x32C75E8 VA: 0x32C75E8 Slot: 61
	protected virtual List<CSSharedItemData> GetCouponItemsList() { }

	// RVA: 0x32C7654 Offset: 0x32C7654 VA: 0x32C7654 Slot: 62
	protected virtual List<uint> GetCouponItemIds() { }

	// RVA: 0x32C783C Offset: 0x32C783C VA: 0x32C783C Slot: 63
	protected virtual uint GetTotalCouponCount() { }

	// RVA: 0x32C78AC Offset: 0x32C78AC VA: 0x32C78AC Slot: 64
	protected virtual UINavigationUtil.UINavigationFrom GetNavigationFrom() { }

	// RVA: 0x32C790C Offset: 0x32C790C VA: 0x32C790C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x32C7998 Offset: 0x32C7998 VA: 0x32C7998 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x32C7AA0 Offset: 0x32C7AA0 VA: 0x32C7AA0
	public void .ctor() { }

	// RVA: 0x32C7C98 Offset: 0x32C7C98 VA: 0x32C7C98
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20881
{

	// Fields
	public static readonly UIGachaCouponTipsNewController.<>c <>9; // 0x0
	public static Converter<CSSharedItemData, uint> <>9__18_0; // 0x8

	// Methods

	// RVA: 0x32C7CA0 Offset: 0x32C7CA0 VA: 0x32C7CA0
	private static void .cctor() { }

	// RVA: 0x32C7D04 Offset: 0x32C7D04 VA: 0x32C7D04
	public void .ctor() { }

	// RVA: 0x32C7D0C Offset: 0x32C7D0C VA: 0x32C7D0C
	internal uint <GetCouponItemIds>b__18_0(CSSharedItemData coupon) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 20882
{

	// Fields
	public UIGachaCouponTipsNewController <>4__this; // 0x10
	public Dictionary<uint, int> dic; // 0x18

	// Methods

	// RVA: 0x32C6E90 Offset: 0x32C6E90 VA: 0x32C6E90
	public void .ctor() { }

	// RVA: 0x32C7D24 Offset: 0x32C7D24 VA: 0x32C7D24
	internal int <RefreshCouponList>b__0(CSSharedItemData a, CSSharedItemData b) { }

	// RVA: 0x32C7FA4 Offset: 0x32C7FA4 VA: 0x32C7FA4
	internal bool <RefreshCouponList>b__1(CSSharedItemData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 20883
{

	// Fields
	public UIModelBigEvent.TokenTipsData sourceChannel; // 0x10

	// Methods

	// RVA: 0x32C75D8 Offset: 0x32C75D8 VA: 0x32C75D8
	public void .ctor() { }

	// RVA: 0x32C7FE0 Offset: 0x32C7FE0 VA: 0x32C7FE0
	internal bool <RefreshSourceChannel>b__0(UIModelBigEvent.TokenTipsData source) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_1 // TypeDefIndex: 20884
{

	// Fields
	public UINavigationUtil.UINavigationFrom navFrom; // 0x10
	public UIModelBigEvent.TokenTipsData sourceChannel; // 0x18

	// Methods

	// RVA: 0x32C75E0 Offset: 0x32C75E0 VA: 0x32C75E0
	public void .ctor() { }

	// RVA: 0x32C8028 Offset: 0x32C8028 VA: 0x32C8028
	internal void <RefreshSourceChannel>b__1() { }
}
