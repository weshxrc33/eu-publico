// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemFunctionAttributeConfig/ItemGeneratorFunctionAttributeConfig", fileName = "ItemGeneratorFunctionAttributeConfig")]
public class ItemGeneratorFunctionAttributeConfig : ItemFunctionAttributeBaseConfig // TypeDefIndex: 420
{

	// Fields
	public string EditTitle; // 0x18
	public string EditButtonIcon; // 0x20
	public int ShowIndex; // 0x28
	private int mItemID; // 0x2C
	private SceneEditObjectBase mCurrentObj; // 0x30
	private ItemFunctionUIData mCurrentFunctionUIData; // 0x38

	// Methods

	// RVA: 0x3529B64 Offset: 0x3529B64 VA: 0x3529B64 Slot: 4
	public override void OnCreateObject(SceneEditObjectBase obj) { }

	// RVA: 0x3529F70 Offset: 0x3529F70 VA: 0x3529F70 Slot: 5
	public override List<ItemFunctionUIData> GetUIData(SceneEditObjectBase objBase) { }

	// RVA: 0x352A2F8 Offset: 0x352A2F8 VA: 0x352A2F8
	private void GetShowLabel(int itemID, ref string showLabel, ref string entityName) { }

	// RVA: 0x352A484 Offset: 0x352A484 VA: 0x352A484
	private void OnEditButtonClick() { }

	// RVA: 0x352A520 Offset: 0x352A520 VA: 0x352A520
	private void OnFinalSelected(string resID, int itemID) { }

	// RVA: 0x3529D48 Offset: 0x3529D48 VA: 0x3529D48
	private string UpdateItemID(int itemID, SceneEditObjectBase obj, bool forceUpdate = false) { }

	// RVA: 0x352A71C Offset: 0x352A71C VA: 0x352A71C
	public void .ctor() { }
}
