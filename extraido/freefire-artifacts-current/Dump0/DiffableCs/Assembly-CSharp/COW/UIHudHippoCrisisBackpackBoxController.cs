// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudHippoCrisisBackpackBoxController : UIBaseController, IUIHippoCrisisDragResponseController // TypeDefIndex: 21468
{

	// Fields
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0xB0
	private UIHudHippoCrisisBackpackBoxView m_View; // 0xB8
	private UIHudHippoCrisisBackpackTitleController m_BackpackTitle; // 0xC0
	private List<UIHudHippoCrisisBackpackItemController> m_BackpackItems; // 0xC8
	private List<UIHudHippoCrisisBackpackItemController> m_SafeItems; // 0xD0
	private UIHudHippoCrisisBackpackItemController m_TemplateItem; // 0xD8
	private IHippoCrisisEquipmentBackpackData m_Data; // 0xE0
	private UIHudHippoCrisisBackpackTitleController m_SafeBoxTopCtrl; // 0xE8
	private UIHudHippoCrisisBackpackTitleController m_SafeBoxBottomCtrl; // 0xF0
	private UIHudHippoCrisisBackpackTitleController m_SafeBoxInTableCtrl; // 0xF8
	private UIPopMenuSmallControler m_InventoryPopMenuCtrl; // 0x100
	private int m_SafeBoxTitleIndex; // 0x108
	private bool IsFirstBuild; // 0x10C
	private bool m_IsDecending; // 0x10D
	private IDGAEIEEJJA NextSafeBox; // 0x110
	private const uint BackpackItemMinNum = 9;
	private const uint SafeBoxItemMinNum = 6;
	private Vector4 ItemMargin; // 0x118
	private Vector4 TitleMargin; // 0x128
	private HippoCrisisPopMenuSort m_CurrentPopMenuSort; // 0x138
	private HCContainerState m_CurBackpackContainerState; // 0x13C
	private HCContainerState m_CurSafeBoxContainerState; // 0x140
	private Dictionary<uint, string> m_PopMenuToKey; // 0x148
	private Color DefaultProcessBarColor; // 0x150
	private EDragReleaseResponseAreaType CurrentDraggingAreaType; // 0x160
	private int m_NextGuideStep; // 0x164

	// Methods

	// RVA: 0x35AE73C Offset: 0x35AE73C VA: 0x35AE73C
	public static ResourceID GetResourceID() { }

	// RVA: 0x35AE7E8 Offset: 0x35AE7E8 VA: 0x35AE7E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35B00F8 Offset: 0x35B00F8 VA: 0x35B00F8
	private void StartGuideByEvent() { }

	// RVA: 0x35AFC68 Offset: 0x35AFC68 VA: 0x35AFC68
	private void StartGuide(bool init = false) { }

	// RVA: 0x35B01C4 Offset: 0x35B01C4 VA: 0x35B01C4
	public void SetBackPackItemEnable(bool enable) { }

	// RVA: 0x35AF6AC Offset: 0x35AF6AC VA: 0x35AF6AC
	private void InitTable2() { }

	// RVA: 0x35AF45C Offset: 0x35AF45C VA: 0x35AF45C
	private void InitMarginData() { }

	// RVA: 0x35AF194 Offset: 0x35AF194 VA: 0x35AF194
	private void InitExpandSafeBoxData() { }

	// RVA: 0x35B0560 Offset: 0x35B0560 VA: 0x35B0560
	private void OnDragEnd() { }

	// RVA: 0x35B1E8C Offset: 0x35B1E8C VA: 0x35B1E8C
	private void OnDragStart(UiHippoCrisisDragStartContext ctx) { }

	// RVA: 0x35B05DC Offset: 0x35B05DC VA: 0x35B05DC
	private void RefreshBackpackContainerState(IHippoCrisisBackPackItemUIData data) { }

	// RVA: 0x35B1124 Offset: 0x35B1124 VA: 0x35B1124
	private void RefreshSafeContainerState(IHippoCrisisBackPackItemUIData data) { }

	// RVA: 0x35B249C Offset: 0x35B249C VA: 0x35B249C
	private void RefreshProcessBar(UISprite bar, UISprite addBar, uint addWeight, uint usageWeight, uint totalWeight, bool isShowBar, bool isShowAddBar) { }

	// RVA: 0x35B2764 Offset: 0x35B2764 VA: 0x35B2764
	public void SetData(IHippoCrisisEquipmentBackpackData data, bool isReset = false) { }

	// RVA: 0x35B2F2C Offset: 0x35B2F2C VA: 0x35B2F2C
	private void RefreshFakeTitle() { }

	// RVA: 0x35B343C Offset: 0x35B343C VA: 0x35B343C
	private void RefreshBackpak() { }

	// RVA: 0x35B3AE8 Offset: 0x35B3AE8 VA: 0x35B3AE8
	private void RefreshSafeBox() { }

	// RVA: 0x35B296C Offset: 0x35B296C VA: 0x35B296C
	private void RefreshUI(bool isReset = false) { }

	// RVA: 0x35B40EC Offset: 0x35B40EC VA: 0x35B40EC
	private void RefreshTitle() { }

	// RVA: 0x35B42F8 Offset: 0x35B42F8 VA: 0x35B42F8
	private void RefreshStoreBtn() { }

	// RVA: 0x35B53B0 Offset: 0x35B53B0 VA: 0x35B53B0
	private void LateUpdate() { }

	// RVA: 0x35B550C Offset: 0x35B550C VA: 0x35B550C
	public UIWidget GetDragWidgetBySlot(EHippoCrisisDragWidgetType slot) { }

	// RVA: 0x35B55B4 Offset: 0x35B55B4 VA: 0x35B55B4 Slot: 56
	public HippoCrisisDragOperationResult HippoCrisisDragResponseCB(HippoCrisisDragSourceInfo dragSourceInfo, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x35B5684 Offset: 0x35B5684 VA: 0x35B5684
	public void ScrollToBackPack() { }

	// RVA: 0x35B5710 Offset: 0x35B5710 VA: 0x35B5710
	public void ScrollToSafeBox() { }

	// RVA: 0x35B579C Offset: 0x35B579C VA: 0x35B579C
	private void OnExpandSafeBoxClick() { }

	// RVA: 0x35B5988 Offset: 0x35B5988 VA: 0x35B5988
	private void OnStroeAllClick() { }

	// RVA: 0x35AF930 Offset: 0x35AF930 VA: 0x35AF930
	private void InitSortPopMenu() { }

	// RVA: 0x35B5B4C Offset: 0x35B5B4C VA: 0x35B5B4C
	private void GeneratePopMenuData() { }

	// RVA: 0x35B6174 Offset: 0x35B6174 VA: 0x35B6174
	private void OnPopMenuSelect(object data) { }

	// RVA: 0x35B63C8 Offset: 0x35B63C8 VA: 0x35B63C8
	private void OnReverseBtnClick() { }

	// RVA: 0x35B21F4 Offset: 0x35B21F4 VA: 0x35B21F4
	public void OnDragOver(IHippoCrisisBackPackItemUIData dragingItemData, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x35B1F5C Offset: 0x35B1F5C VA: 0x35B1F5C
	public void OnDragOut(IHippoCrisisBackPackItemUIData dragingItemData, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x35B6610 Offset: 0x35B6610 VA: 0x35B6610
	public void RetractPopMenu() { }

	// RVA: 0x35B66E8 Offset: 0x35B66E8 VA: 0x35B66E8
	public void RefreshDropLeftView(bool isVisable, uint dropItemWeight = 0) { }

	// RVA: 0x35B69AC Offset: 0x35B69AC VA: 0x35B69AC
	public void SetGuideMaskState(bool show) { }

	// RVA: 0x35B6A28 Offset: 0x35B6A28 VA: 0x35B6A28
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x35B6BF0 Offset: 0x35B6BF0 VA: 0x35B6BF0
	private void <StartGuide>b__29_0() { }

	[CompilerGenerated]
	// RVA: 0x35B6CC0 Offset: 0x35B6CC0 VA: 0x35B6CC0
	private UITable2.IUITable2Item <InitTable2>b__31_0() { }

	[CompilerGenerated]
	// RVA: 0x35B6FA4 Offset: 0x35B6FA4 VA: 0x35B6FA4
	private UITable2.IUITable2Item <InitTable2>b__31_1() { }

	[CompilerGenerated]
	// RVA: 0x35B7218 Offset: 0x35B7218 VA: 0x35B7218
	private UITable2.IUITable2Item <InitTable2>b__31_2() { }

	[CompilerGenerated]
	// RVA: 0x35B7474 Offset: 0x35B7474 VA: 0x35B7474
	private UITable2.IUITable2Item <InitTable2>b__31_3() { }

	[CompilerGenerated]
	// RVA: 0x35B75D0 Offset: 0x35B75D0 VA: 0x35B75D0
	private UITable2.IUITable2Item <InitTable2>b__31_4() { }

	[CompilerGenerated]
	// RVA: 0x35B772C Offset: 0x35B772C VA: 0x35B772C
	private UITable2.IUITable2Item <InitTable2>b__31_5() { }

	// RVA: 0x35B7888 Offset: 0x35B7888 VA: 0x35B7888
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21467
{

	// Fields
	public static readonly UIHudHippoCrisisBackpackBoxController.<>c <>9; // 0x0
	public static Action <>9__29_1; // 0x8

	// Methods

	// RVA: 0x35B7890 Offset: 0x35B7890 VA: 0x35B7890
	private static void .cctor() { }

	// RVA: 0x35B78F4 Offset: 0x35B78F4 VA: 0x35B78F4
	public void .ctor() { }

	// RVA: 0x35B78FC Offset: 0x35B78FC VA: 0x35B78FC
	internal void <StartGuide>b__29_1() { }
}
