// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILegendDrawAnimPopWindowController : UIPopupWindowController, IEasyList // TypeDefIndex: 20858
{

	// Fields
	private uint m_GachaID; // 0xF0
	private uint m_DelayCallID; // 0xF4
	private int m_ListCount; // 0xF8
	private float m_TotalTime; // 0xFC
	private float m_StayTimeAfterAnimEnd; // 0x100
	private UILegendDrawAnimPopWindowView m_View; // 0x108
	private UIModelGacha m_Model; // 0x110
	private int m_TargetIndex; // 0x118
	private List<BaseItemInfo> gachaShowItems; // 0x120

	// Methods

	// RVA: 0x32B3B18 Offset: 0x32B3B18 VA: 0x32B3B18
	public static ResourceID GetResourceID() { }

	// RVA: 0x32B3BC4 Offset: 0x32B3BC4 VA: 0x32B3BC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32B3E24 Offset: 0x32B3E24 VA: 0x32B3E24 Slot: 40
	public override void Hide() { }

	// RVA: 0x32B3F3C Offset: 0x32B3F3C VA: 0x32B3F3C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x32B4034 Offset: 0x32B4034 VA: 0x32B4034
	public void SetGachaID(uint gachaID) { }

	// RVA: 0x32B40A8 Offset: 0x32B40A8 VA: 0x32B40A8
	private void RefreshEasyListView() { }

	// RVA: 0x32B48F4 Offset: 0x32B48F4 VA: 0x32B48F4
	private void DOScroll() { }

	// RVA: 0x32B4BEC Offset: 0x32B4BEC VA: 0x32B4BEC
	private void OnFinished() { }

	// RVA: 0x32B4DD4 Offset: 0x32B4DD4 VA: 0x32B4DD4 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x32B4E44 Offset: 0x32B4E44 VA: 0x32B4E44 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x32B4FC4 Offset: 0x32B4FC4 VA: 0x32B4FC4 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x32B5024 Offset: 0x32B5024 VA: 0x32B5024
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x32B50C4 Offset: 0x32B50C4 VA: 0x32B50C4
	private void <OnFinished>b__16_0() { }

	// RVA: 0x32B5170 Offset: 0x32B5170 VA: 0x32B5170
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32B5178 Offset: 0x32B5178 VA: 0x32B5178
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x32B5180 Offset: 0x32B5180 VA: 0x32B5180
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x32B5188 Offset: 0x32B5188 VA: 0x32B5188
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 20857
{

	// Fields
	public List<GachaShowItem> lotteriesSorted; // 0x10

	// Methods

	// RVA: 0x32B4BE4 Offset: 0x32B4BE4 VA: 0x32B4BE4
	public void .ctor() { }

	// RVA: 0x32B5190 Offset: 0x32B5190 VA: 0x32B5190
	internal bool <RefreshEasyListView>b__0(BaseItemInfo x) { }
}
