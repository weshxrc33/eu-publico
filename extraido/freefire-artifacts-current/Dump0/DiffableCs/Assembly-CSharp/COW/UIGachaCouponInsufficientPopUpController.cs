// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaCouponInsufficientPopUpController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20880
{

	// Fields
	private UIGachaCouponInsufficientPopUpView m_View; // 0xF0
	private UIModelGacha m_ModelGacha; // 0xF8
	private uint m_GachaID; // 0x100
	private UIModelGacha.GachaDrawType m_DrawType; // 0x104
	private uint m_TokenID; // 0x108
	private List<UIModelBigEvent.TokenTipsData> m_SourceChannelList; // 0x110
	private List<UIGachaCouponInsufficientPopUpChannelItemController> m_SourceItemList; // 0x118
	private bool m_IsCloseByGoto; // 0x120
	public static uint FrameStyle; // 0x0
	private const int MaxSourceChannelCount = 3;

	// Methods

	// RVA: 0x32C3B34 Offset: 0x32C3B34 VA: 0x32C3B34
	public static ResourceID GetResourceID() { }

	// RVA: 0x32C3BE0 Offset: 0x32C3BE0 VA: 0x32C3BE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32C3E18 Offset: 0x32C3E18 VA: 0x32C3E18 Slot: 66
	protected override ResourceID GetFrameResourceId() { }

	// RVA: 0x32C3ED4 Offset: 0x32C3ED4 VA: 0x32C3ED4
	public void SetViewData(uint chestID, UIModelGacha.GachaDrawType drawType) { }

	// RVA: 0x32C3F54 Offset: 0x32C3F54 VA: 0x32C3F54
	private void RefreshSourceChannel() { }

	// RVA: 0x32C4D34 Offset: 0x32C4D34 VA: 0x32C4D34
	private void SetTokenText(UILabel label, ResourceID iconRes, uint couponNeed) { }

	// RVA: 0x32C4FB8 Offset: 0x32C4FB8 VA: 0x32C4FB8
	private void SetSymbolLabelAtlasInfo(UILabel label, ResourceID iconRes, uint couponNeed) { }

	// RVA: 0x32C5234 Offset: 0x32C5234 VA: 0x32C5234 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x32C5314 Offset: 0x32C5314 VA: 0x32C5314 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x32C53E0 Offset: 0x32C53E0 VA: 0x32C53E0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x32C546C Offset: 0x32C546C VA: 0x32C546C
	public void .ctor() { }

	// RVA: 0x32C554C Offset: 0x32C554C VA: 0x32C554C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x32C559C Offset: 0x32C559C VA: 0x32C559C
	private void <RefreshSourceChannel>b__14_1() { }

	[CompilerGenerated]
	// RVA: 0x32C566C Offset: 0x32C566C VA: 0x32C566C
	private void <RefreshSourceChannel>b__14_2() { }

	// RVA: 0x32C573C Offset: 0x32C573C VA: 0x32C573C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32C5744 Offset: 0x32C5744 VA: 0x32C5744
	public ResourceID <>iFixBaseProxy_GetFrameResourceId() { }

	// RVA: 0x32C574C Offset: 0x32C574C VA: 0x32C574C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20877
{

	// Fields
	public static readonly UIGachaCouponInsufficientPopUpController.<>c <>9; // 0x0
	public static Converter<CSSharedItemData, uint> <>9__14_0; // 0x8

	// Methods

	// RVA: 0x32C5754 Offset: 0x32C5754 VA: 0x32C5754
	private static void .cctor() { }

	// RVA: 0x32C57B8 Offset: 0x32C57B8 VA: 0x32C57B8
	public void .ctor() { }

	// RVA: 0x32C57C0 Offset: 0x32C57C0 VA: 0x32C57C0
	internal uint <RefreshSourceChannel>b__14_0(CSSharedItemData coupon) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 20878
{

	// Fields
	public UIModelBigEvent.TokenTipsData sourceChannel; // 0x10

	// Methods

	// RVA: 0x32C4F28 Offset: 0x32C4F28 VA: 0x32C4F28
	public void .ctor() { }

	// RVA: 0x32C57D8 Offset: 0x32C57D8 VA: 0x32C57D8
	internal bool <RefreshSourceChannel>b__3(UIModelBigEvent.TokenTipsData source) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 20879
{

	// Fields
	public UILabel label; // 0x10
	public uint couponNeed; // 0x18

	// Methods

	// RVA: 0x32C4FB0 Offset: 0x32C4FB0 VA: 0x32C4FB0
	public void .ctor() { }

	// RVA: 0x32C5820 Offset: 0x32C5820 VA: 0x32C5820
	internal void <SetTokenText>b__0(bool downloadResult, string spriteName, bool hasPending) { }
}
