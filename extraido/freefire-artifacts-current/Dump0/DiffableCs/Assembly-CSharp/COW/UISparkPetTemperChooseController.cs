// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISparkPetTemperChooseController : UIPopupWindowController // TypeDefIndex: 19204
{

	// Fields
	private UISparkPetTemperChooseView m_View; // 0xF0
	private UIModelSparkPet m_ModelSparkPet; // 0xF8
	private ESparkPetTemper m_SparkPetTemper; // 0x100
	private UIButton[] temperButtonArray; // 0x108
	private GameObject[] temperSelectArray; // 0x110
	private UISprite[] temperSpriteArray; // 0x118
	private ESparkPetTemper[] sparkPetTempers; // 0x120

	// Methods

	// RVA: 0x2AE7778 Offset: 0x2AE7778 VA: 0x2AE7778
	public static ResourceID GetResourceID() { }

	// RVA: 0x2AE782C Offset: 0x2AE782C VA: 0x2AE782C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2AE8040 Offset: 0x2AE8040 VA: 0x2AE8040 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2AE80B8 Offset: 0x2AE80B8 VA: 0x2AE80B8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2AE8200 Offset: 0x2AE8200 VA: 0x2AE8200 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2AE8264 Offset: 0x2AE8264 VA: 0x2AE8264
	public void SetViewData(bool isFirstChoose = false) { }

	// RVA: 0x2AE8658 Offset: 0x2AE8658 VA: 0x2AE8658
	private void OnBackButtonClick() { }

	// RVA: 0x2AE86CC Offset: 0x2AE86CC VA: 0x2AE86CC
	private void OnConfirmButtonClick() { }

	// RVA: 0x2AE8790 Offset: 0x2AE8790 VA: 0x2AE8790
	private void OnTemper2Click() { }

	// RVA: 0x2AE88B8 Offset: 0x2AE88B8 VA: 0x2AE88B8
	private void OnTemper1Click() { }

	// RVA: 0x2AE89E0 Offset: 0x2AE89E0 VA: 0x2AE89E0
	private void OnTemper3Click() { }

	// RVA: 0x2AE8B08 Offset: 0x2AE8B08 VA: 0x2AE8B08
	public void .ctor() { }

	// RVA: 0x2AE8B9C Offset: 0x2AE8B9C VA: 0x2AE8B9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2AE8BA4 Offset: 0x2AE8BA4 VA: 0x2AE8BA4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2AE8BAC Offset: 0x2AE8BAC VA: 0x2AE8BAC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2AE8BB4 Offset: 0x2AE8BB4 VA: 0x2AE8BB4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
