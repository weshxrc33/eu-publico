// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISparkPetDialogueController : UIBaseController // TypeDefIndex: 19180
{

	// Fields
	private UISparkPetDialogueView m_View; // 0xB0
	private UISparkPetTemperChooseController m_TemperChooseController; // 0xB8
	private Action m_CallBack; // 0xC0
	private ESparkPetDialogueType m_DialogueType; // 0xC8
	private UIModelSparkPet m_ModelSparkPet; // 0xD0

	// Methods

	// RVA: 0x2A8BD24 Offset: 0x2A8BD24 VA: 0x2A8BD24
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A8BDD8 Offset: 0x2A8BDD8 VA: 0x2A8BDD8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A8C13C Offset: 0x2A8C13C VA: 0x2A8C13C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2A8C1A0 Offset: 0x2A8C1A0 VA: 0x2A8C1A0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2A8C228 Offset: 0x2A8C228 VA: 0x2A8C228 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2A8C28C Offset: 0x2A8C28C VA: 0x2A8C28C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2A8C2F0 Offset: 0x2A8C2F0 VA: 0x2A8C2F0
	public void SetViewData(ESparkPetDialogueType type) { }

	// RVA: 0x2A8C3C8 Offset: 0x2A8C3C8 VA: 0x2A8C3C8
	public void SetCloseAction(Action callBack) { }

	// RVA: 0x2A8C430 Offset: 0x2A8C430 VA: 0x2A8C430
	public void SetPos(UISparkPetAvatar sparkPet, Camera uiCamera, float screenToUIRatio) { }

	// RVA: 0x2A8C638 Offset: 0x2A8C638 VA: 0x2A8C638
	private void OnGoposClick() { }

	// RVA: 0x2A8C87C Offset: 0x2A8C87C VA: 0x2A8C87C
	public void CloseWithNoTemperChooseOpen() { }

	// RVA: 0x2A8C93C Offset: 0x2A8C93C VA: 0x2A8C93C
	public void .ctor() { }

	// RVA: 0x2A8C9C4 Offset: 0x2A8C9C4 VA: 0x2A8C9C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A8C9CC Offset: 0x2A8C9CC VA: 0x2A8C9CC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2A8C9D4 Offset: 0x2A8C9D4 VA: 0x2A8C9D4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2A8C9DC Offset: 0x2A8C9DC VA: 0x2A8C9DC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2A8C9E4 Offset: 0x2A8C9E4 VA: 0x2A8C9E4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
