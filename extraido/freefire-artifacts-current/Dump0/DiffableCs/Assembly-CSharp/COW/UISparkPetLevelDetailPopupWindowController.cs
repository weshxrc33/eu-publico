// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISparkPetLevelDetailPopupWindowController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 19187
{

	// Fields
	private UISparkPetLevelDetailPopupWindowView m_View; // 0xF0
	private UIModelSparkPet m_ModelSparkPet; // 0xF8
	private List<SparkLevelAwardDesc> m_LevelAwardList; // 0x100

	// Methods

	// RVA: 0x2A91C1C Offset: 0x2A91C1C VA: 0x2A91C1C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A91CD0 Offset: 0x2A91CD0 VA: 0x2A91CD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A921B8 Offset: 0x2A921B8 VA: 0x2A921B8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2A92040 Offset: 0x2A92040 VA: 0x2A92040
	private void SetLobbySocialInputEnable(bool enable) { }

	// RVA: 0x2A922F8 Offset: 0x2A922F8 VA: 0x2A922F8 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2A923F4 Offset: 0x2A923F4 VA: 0x2A923F4 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2A92464 Offset: 0x2A92464 VA: 0x2A92464 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2A926A0 Offset: 0x2A926A0 VA: 0x2A926A0 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2A9272C Offset: 0x2A9272C VA: 0x2A9272C
	public void ScrollToCurrentLevel() { }

	// RVA: 0x2A91FAC Offset: 0x2A91FAC VA: 0x2A91FAC
	private void InitView() { }

	// RVA: 0x2A92558 Offset: 0x2A92558 VA: 0x2A92558
	private void RefreshView() { }

	// RVA: 0x2A932E4 Offset: 0x2A932E4 VA: 0x2A932E4
	private void UpdateSparkPetDisplay() { }

	// RVA: 0x2A92954 Offset: 0x2A92954 VA: 0x2A92954
	private void PrepareDataList() { }

	// RVA: 0x2A92A74 Offset: 0x2A92A74 VA: 0x2A92A74
	private void UpdateLevelDisplay() { }

	// RVA: 0x2A93838 Offset: 0x2A93838 VA: 0x2A93838
	public void .ctor() { }

	// RVA: 0x2A93840 Offset: 0x2A93840 VA: 0x2A93840
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A93848 Offset: 0x2A93848 VA: 0x2A93848
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 19186
{

	// Fields
	public uint currentLevel; // 0x10

	// Methods

	// RVA: 0x2A93850 Offset: 0x2A93850 VA: 0x2A93850
	public void .ctor() { }

	// RVA: 0x2A93858 Offset: 0x2A93858 VA: 0x2A93858
	internal bool <UpdateLevelDisplay>b__0(SparkLevelAwardDesc x) { }
}
