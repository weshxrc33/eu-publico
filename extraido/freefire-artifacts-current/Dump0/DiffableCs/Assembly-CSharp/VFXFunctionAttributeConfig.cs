// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemFunctionAttributeConfig/VFXFunctionAttributeConfig", fileName = "VFXFunctionAttributeConfig")]
public class VFXFunctionAttributeConfig : ItemFunctionAttributeBaseConfig // TypeDefIndex: 421
{

	// Fields
	public string EditTitle; // 0x18
	public string EditButtonIcon; // 0x20
	public int ShowIndex; // 0x28
	private string mCurrentVFXResID; // 0x30
	private SceneEditObjectBase mCurrentObj; // 0x38
	private ItemFunctionUIData mCurrentFunctionUIData; // 0x40

	// Methods

	// RVA: 0x352A724 Offset: 0x352A724 VA: 0x352A724 Slot: 4
	public override void OnCreateObject(SceneEditObjectBase obj) { }

	// RVA: 0x352A9B0 Offset: 0x352A9B0 VA: 0x352A9B0 Slot: 5
	public override List<ItemFunctionUIData> GetUIData(SceneEditObjectBase objBase) { }

	// RVA: 0x352ADC0 Offset: 0x352ADC0 VA: 0x352ADC0
	private string GetShowLabel(string resId) { }

	// RVA: 0x352AF38 Offset: 0x352AF38 VA: 0x352AF38
	private void OnEditButtonClick() { }

	// RVA: 0x352AFC8 Offset: 0x352AFC8 VA: 0x352AFC8
	private void OnFinalSelected(string resourceName, int itemID) { }

	// RVA: 0x352B184 Offset: 0x352B184 VA: 0x352B184
	public void .ctor() { }
}
