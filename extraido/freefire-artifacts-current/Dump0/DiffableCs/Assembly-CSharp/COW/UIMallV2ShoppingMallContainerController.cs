// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2ShoppingMallContainerController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17733
{

	// Fields
	private UIMallV2ShoppingMallContainerView m_View; // 0xB0
	private UIModelMall m_ModelMall; // 0xB8
	private UIModelShoppingMall m_ModelShoppingMall; // 0xC0
	private UIModelInventory m_ModelInventory; // 0xC8
	private ShoppingMallScreenDesc m_CurrentItem; // 0xD0
	private UIMallV2ShoppingMallItemController m_CurrentShowItemCtrl; // 0xD8
	private bool m_IsTopShowSelect; // 0xE0
	public UITable2 m_CurrentTable; // 0xE8
	private uint m_CountDownDelayCall; // 0xF0
	private UILaunchTagFrameController m_LaunchTagCtrl; // 0xF8

	// Methods

	// RVA: 0x240DFD4 Offset: 0x240DFD4 VA: 0x240DFD4
	public static ResourceID GetResourceID() { }

	// RVA: 0x240E080 Offset: 0x240E080 VA: 0x240E080 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x240E438 Offset: 0x240E438 VA: 0x240E438
	private void InitState() { }

	// RVA: 0x240E9A4 Offset: 0x240E9A4 VA: 0x240E9A4
	public void SetViewData(List<ShoppingMallScreenDesc> storeDescs) { }

	// RVA: 0x240EC20 Offset: 0x240EC20 VA: 0x240EC20
	private void TopShowRefresh() { }

	// RVA: 0x240ED84 Offset: 0x240ED84 VA: 0x240ED84
	private void OnTopShowBtnClick() { }

	// RVA: 0x240E544 Offset: 0x240E544 VA: 0x240E544
	private void RequestChannelGopos() { }

	// RVA: 0x240F108 Offset: 0x240F108 VA: 0x240F108
	public void RefreshRightState(uint indexId) { }

	// RVA: 0x240F85C Offset: 0x240F85C VA: 0x240F85C
	private void RefreshGoposBtn() { }

	// RVA: 0x240FA40 Offset: 0x240FA40 VA: 0x240FA40
	private void OnGoPosBtnClick() { }

	// RVA: 0x240FAF4 Offset: 0x240FAF4 VA: 0x240FAF4
	private void GoPos(uint gopos, string subGopos) { }

	// RVA: 0x240FFD8 Offset: 0x240FFD8 VA: 0x240FFD8
	internal void SelectItem(int index, bool force = false) { }

	// RVA: 0x24102B0 Offset: 0x24102B0 VA: 0x24102B0
	public void RefreshHightLight(int index) { }

	// RVA: 0x24109D0 Offset: 0x24109D0 VA: 0x24109D0
	internal int GetDataListCount() { }

	// RVA: 0x2410A78 Offset: 0x2410A78 VA: 0x2410A78
	public void RefreshTableAndButtonView() { }

	// RVA: 0x240E86C Offset: 0x240E86C VA: 0x240E86C
	private void InitShoppingMallItemTemplate() { }

	// RVA: 0x2410B08 Offset: 0x2410B08 VA: 0x2410B08
	private UITable2.IUITable2Item OpenNormalMallItem() { }

	// RVA: 0x2410BF4 Offset: 0x2410BF4 VA: 0x2410BF4 Slot: 40
	public override void Hide() { }

	// RVA: 0x240F2C4 Offset: 0x240F2C4 VA: 0x240F2C4
	private void ShowLaunchTag(bool show, uint tagID = 0) { }

	// RVA: 0x2410C68 Offset: 0x2410C68 VA: 0x2410C68
	private uint GetLaunchTagItemID(uint tagID) { }

	// RVA: 0x240F720 Offset: 0x240F720 VA: 0x240F720
	private void RefreshCountDownAndGoPos(bool showCountDown, ulong endTime = 0) { }

	// RVA: 0x2410D2C Offset: 0x2410D2C VA: 0x2410D2C
	private void TickCountDown(ulong endTime) { }

	// RVA: 0x2411164 Offset: 0x2411164 VA: 0x2411164
	private void OnObtainLaunchTag() { }

	// RVA: 0x24111E0 Offset: 0x24111E0 VA: 0x24111E0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2411324 Offset: 0x2411324 VA: 0x2411324 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x24113B0 Offset: 0x24113B0 VA: 0x24113B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2411438 Offset: 0x2411438 VA: 0x2411438
	private UITable2.IUITable2Item <InitShoppingMallItemTemplate>b__26_0() { }

	// RVA: 0x241143C Offset: 0x241143C VA: 0x241143C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2411444 Offset: 0x2411444 VA: 0x2411444
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UIMallV2ShoppingMallType // TypeDefIndex: 17731
{

	// Fields
	public int value__; // 0x0
	public const UIMallV2ShoppingMallContainerController.UIMallV2ShoppingMallType Normal = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 17732
{

	// Fields
	public UIMallV2ShoppingMallContainerController <>4__this; // 0x10
	public ulong endTime; // 0x18

	// Methods

	// RVA: 0x241115C Offset: 0x241115C VA: 0x241115C
	public void .ctor() { }

	// RVA: 0x241144C Offset: 0x241144C VA: 0x241144C
	internal void <TickCountDown>b__0() { }
}
