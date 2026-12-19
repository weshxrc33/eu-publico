// Dll : Assembly-CSharp.dll
// Namespace: COW
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/VendingMachine", fileName = "VendingMachineEditAttributeConfig")]
public class VendingMachineEditAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 14224
{

	// Fields
	[Header("<---- Store configuration ---->")]
	public string ShopKey; // 0x18
	[Header("<---- Store trigger range ---->")]
	public string TriggerRadiusKey; // 0x20
	public float TriggerRadiusMaxValue; // 0x28
	public float TriggerRadiusMinValue; // 0x2C
	public float TriggerRadiusDefaultValue; // 0x30
	public float TriggerRadiusStep; // 0x34
	[Header("<---- Whether to display the model ---->")]
	public string ModelShowKey; // 0x38
	public List<int> ModelShowList; // 0x40
	public List<string> ModelShowKeyList; // 0x48
	private BGNDAHADKLB m_ShopEditor; // 0x50
	private List<int> m_ShopIndexList; // 0x58
	private List<string> m_ShopIDList; // 0x60

	// Methods

	// RVA: 0x77C7434 Offset: 0x77C7434 VA: 0x77C7434
	public List<ItemEditAttributeUIData> GetUIData(SceneEditObjectVendingMachine sceneEditObject) { }

	// RVA: 0x77C7FE4 Offset: 0x77C7FE4 VA: 0x77C7FE4 Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x77C8040 Offset: 0x77C8040 VA: 0x77C8040 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x77C8144 Offset: 0x77C8144 VA: 0x77C8144 Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x77C82DC Offset: 0x77C82DC VA: 0x77C82DC
	private void SetAttributeData(SceneEditObjectVendingMachine vendingMachine, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x77C84CC Offset: 0x77C84CC VA: 0x77C84CC
	public void .ctor() { }

	// RVA: 0x77C85AC Offset: 0x77C85AC VA: 0x77C85AC
	public List<ItemEditAttributeUIData> <>iFixBaseProxy_GetDefaultUIData() { }

	// RVA: 0x77C85B4 Offset: 0x77C85B4 VA: 0x77C85B4
	public List<ItemEditAttributeUIData> <>iFixBaseProxy_GetSceneEditObjectUIData(SceneEditObjectBase P0) { }

	// RVA: 0x77C85BC Offset: 0x77C85BC VA: 0x77C85BC
	public void <>iFixBaseProxy_ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase P0, List<ItemEditAttributeCacheValueBase> P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 14223
{

	// Fields
	public string curBindShopID; // 0x10
	public VendingMachineEditAttributeConfig <>4__this; // 0x18

	// Methods

	// RVA: 0x77C7FDC Offset: 0x77C7FDC VA: 0x77C7FDC
	public void .ctor() { }

	// RVA: 0x77C85C4 Offset: 0x77C85C4 VA: 0x77C85C4
	internal bool <GetUIData>b__0(string e) { }

	// RVA: 0x77C85E8 Offset: 0x77C85E8 VA: 0x77C85E8
	internal void <GetUIData>b__1(int index) { }
}
