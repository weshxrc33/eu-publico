// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2GameAssistRelayMartCodeItemController : UILobbyV2GameAssistNormalItemController, IUIModelDataChangeObserver // TypeDefIndex: 18396
{

	// Fields
	private UILobbyV2GameAssistRelayMartCodeItemView m_View; // 0xD0
	private AssistRelayMartCodeInfo m_Info; // 0xD8
	private UIModelGameAssistantIntroduction m_ModelGameAssist; // 0xE0
	private UIModelRelayMart m_ModelRelayMart; // 0xE8
	private ulong m_LastBtnClickTime; // 0xF0
	private bool m_HasClickCopyAndUseBtn; // 0xF8

	// Methods

	// RVA: 0x275113C Offset: 0x275113C VA: 0x275113C
	public static ResourceID GetResourceID() { }

	// RVA: 0x27511F0 Offset: 0x27511F0 VA: 0x27511F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27514C8 Offset: 0x27514C8 VA: 0x27514C8 Slot: 62
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2751798 Offset: 0x2751798 VA: 0x2751798 Slot: 63
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2751824 Offset: 0x2751824 VA: 0x2751824 Slot: 59
	protected override void SetViewData(object data, int index) { }

	// RVA: 0x2751C50 Offset: 0x2751C50 VA: 0x2751C50 Slot: 60
	protected override void SetRead() { }

	// RVA: 0x2751968 Offset: 0x2751968 VA: 0x2751968
	private void RefreshCodeView() { }

	// RVA: 0x2751CD0 Offset: 0x2751CD0 VA: 0x2751CD0
	private void OnCopyAndUseBtnClick() { }

	// RVA: 0x27520D8 Offset: 0x27520D8 VA: 0x27520D8
	public void .ctor() { }

	// RVA: 0x27520E0 Offset: 0x27520E0 VA: 0x27520E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27520E8 Offset: 0x27520E8 VA: 0x27520E8
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x27520F0 Offset: 0x27520F0 VA: 0x27520F0
	public void <>iFixBaseProxy_SetRead() { }
}
