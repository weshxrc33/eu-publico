// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemFunctionAttributeConfig/BotGenerator", fileName = "BotGeneratorFunctionAttributeConfig")]
public class BotGeneratorFunctionAttributeConfig : ItemFunctionAttributeBaseConfig // TypeDefIndex: 411
{

	// Fields
	public string EditBotTitle; // 0x18
	public string EditButtonIcon; // 0x20
	public string EditBotDetailWindowConfig; // 0x28
	public string EditBotDetailWindowVariableConfig; // 0x30
	private SceneEditObjectVariableAttrBase editObject; // 0x38
	private GBFOMOHMAED mSettingData; // 0x40

	// Properties
	public GBFOMOHMAED SettingData { get; }

	// Methods

	// RVA: 0x3527CE0 Offset: 0x3527CE0 VA: 0x3527CE0
	public GBFOMOHMAED get_SettingData() { }

	// RVA: 0x3527CE8 Offset: 0x3527CE8 VA: 0x3527CE8 Slot: 5
	public override List<ItemFunctionUIData> GetUIData(SceneEditObjectBase objBase) { }

	// RVA: 0x35282BC Offset: 0x35282BC VA: 0x35282BC Slot: 7
	protected virtual uint GetItemType() { }

	// RVA: 0x35282C4 Offset: 0x35282C4 VA: 0x35282C4
	private void OnEditButtonClick() { }

	// RVA: 0x3528AD4 Offset: 0x3528AD4 VA: 0x3528AD4
	public void OnPickedObject(SceneEditObjectBase pickedObj) { }

	// RVA: 0x3528BE0 Offset: 0x3528BE0 VA: 0x3528BE0 Slot: 6
	public override void Clear() { }

	// RVA: 0x3528BF0 Offset: 0x3528BF0 VA: 0x3528BF0
	public void .ctor() { }
}
