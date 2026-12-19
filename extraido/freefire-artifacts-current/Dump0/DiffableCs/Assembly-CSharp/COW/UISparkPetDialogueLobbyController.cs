// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISparkPetDialogueLobbyController : UIBaseController // TypeDefIndex: 19181
{

	// Fields
	private UISparkPetDialogueLobbyView m_View; // 0xB0
	private Action m_CallBack; // 0xB8
	private ESparkPetDialogueType m_DialogueType; // 0xC0
	private UIModelSparkPet m_ModelSparkPet; // 0xC8
	private const string BG_ACTIVE = "FF_ui_SparkPet_login_01";
	private const string BG_DORMANT = "FF_ui_SparkPet_login_02";
	private const string BG_EXTINGUISHED = "FF_ui_SparkPet_login_03";

	// Methods

	// RVA: 0x2A8C9EC Offset: 0x2A8C9EC VA: 0x2A8C9EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A8CAA0 Offset: 0x2A8CAA0 VA: 0x2A8CAA0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A8CD50 Offset: 0x2A8CD50 VA: 0x2A8CD50 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2A8CDB4 Offset: 0x2A8CDB4 VA: 0x2A8CDB4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2A8CE3C Offset: 0x2A8CE3C VA: 0x2A8CE3C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2A8CEA0 Offset: 0x2A8CEA0 VA: 0x2A8CEA0
	public void SetViewData(ESparkPetDialogueType type, string customDialogueText) { }

	// RVA: 0x2A8D3F0 Offset: 0x2A8D3F0 VA: 0x2A8D3F0
	public void SetPos(UISparkPetAvatar sparkPet, Camera uiCamera, float screenToUIRatio) { }

	// RVA: 0x2A8DD48 Offset: 0x2A8DD48 VA: 0x2A8DD48
	private Vector3 GetDialogueTopCenterWorld() { }

	// RVA: 0x2A8DB5C Offset: 0x2A8DB5C VA: 0x2A8DB5C
	private Vector3 GetDialogueBottomCenterWorld() { }

	// RVA: 0x2A8D8CC Offset: 0x2A8D8CC VA: 0x2A8D8CC
	private bool HasHorizontalSpaceForCenter(Vector3 worldPosition, Camera uiCamera, float screenToUIRatio) { }

	// RVA: 0x2A8DA34 Offset: 0x2A8DA34 VA: 0x2A8DA34
	private bool HasVerticalSpaceAbove(Vector3 worldPosition, Camera uiCamera, float screenToUIRatio) { }

	// RVA: 0x2A8DC2C Offset: 0x2A8DC2C VA: 0x2A8DC2C
	private void SetDialogueAnchorPosition(Vector3 targetWorldPos, Vector3 currentAnchorWorldPos, Camera uiCamera) { }

	// RVA: 0x2A8D7D0 Offset: 0x2A8D7D0 VA: 0x2A8D7D0
	private void HideAllArrows() { }

	// RVA: 0x2A8DE18 Offset: 0x2A8DE18 VA: 0x2A8DE18
	public void SetCloseAction(Action callBack) { }

	// RVA: 0x2A8DE80 Offset: 0x2A8DE80 VA: 0x2A8DE80
	public void .ctor() { }

	// RVA: 0x2A8DF08 Offset: 0x2A8DF08 VA: 0x2A8DF08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A8DF10 Offset: 0x2A8DF10 VA: 0x2A8DF10
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2A8DF18 Offset: 0x2A8DF18 VA: 0x2A8DF18
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2A8DF20 Offset: 0x2A8DF20 VA: 0x2A8DF20
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
