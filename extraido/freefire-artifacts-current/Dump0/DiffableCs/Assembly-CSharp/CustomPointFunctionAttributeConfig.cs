// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemFunctionAttributeConfig/CustomPoint", fileName = "CustomPointFunctionAttributeConfig")]
public class CustomPointFunctionAttributeConfig : ItemFunctionAttributeBaseConfig // TypeDefIndex: 414
{

	// Fields
	public string EditPointTitle; // 0x18
	public string RemovePointButtonIcon; // 0x20
	public string AddPointButtonIcon; // 0x28
	private SceneEditObjectCustomPointV2 editObj; // 0x30

	// Methods

	// RVA: 0x35290A0 Offset: 0x35290A0 VA: 0x35290A0 Slot: 5
	public override List<ItemFunctionUIData> GetUIData(SceneEditObjectBase objBase) { }

	// RVA: 0x35294E8 Offset: 0x35294E8 VA: 0x35294E8
	private void OnAddButtonClick() { }

	// RVA: 0x3529674 Offset: 0x3529674 VA: 0x3529674
	private void OnRemoveButtonClick() { }

	// RVA: 0x352992C Offset: 0x352992C VA: 0x352992C
	public void .ctor() { }
}
