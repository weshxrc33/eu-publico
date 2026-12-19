// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBuildGuideChooseWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19938
{

	// Fields
	private bool m_IsNewbie; // 0xF0
	private UIBuildGuideChooseWndView m_View; // 0xF8
	private UIModelLoadout m_ModelLoadout; // 0x100
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x108
	private UIModelMatch m_ModelMatch; // 0x110
	private Action m_OnCloseAction; // 0x118
	private List<Transform> m_NewbieSkillPos; // 0x120
	private List<Transform> m_VeteranSkillPos; // 0x128
	private List<UIBuildGuideChooseWndItemController> m_Items; // 0x130
	private List<uint> m_NewbieSkills; // 0x138
	private NewbiePresetDesc m_NewbiePresetData; // 0x140
	private List<NewbiePresetDesc> m_VeteranPresetData; // 0x148
	public int SelectedIndex; // 0x150

	// Methods

	// RVA: 0x2E57C64 Offset: 0x2E57C64 VA: 0x2E57C64
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E57D10 Offset: 0x2E57D10 VA: 0x2E57D10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E58610 Offset: 0x2E58610 VA: 0x2E58610 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2E58A4C Offset: 0x2E58A4C VA: 0x2E58A4C
	public void SetCloseAction(Action closeAction) { }

	// RVA: 0x2E58ABC Offset: 0x2E58ABC VA: 0x2E58ABC
	public void SetRole(bool isNewBie) { }

	// RVA: 0x2E58B28 Offset: 0x2E58B28 VA: 0x2E58B28
	private void InitItem() { }

	// RVA: 0x2E5919C Offset: 0x2E5919C VA: 0x2E5919C
	private void OnClickConfirmBtn() { }

	// RVA: 0x2E593C4 Offset: 0x2E593C4 VA: 0x2E593C4
	private bool GetHaveOwnAvatar(uint avatarId) { }

	// RVA: 0x2E58564 Offset: 0x2E58564 VA: 0x2E58564
	private void EnableNewbiewBtn() { }

	// RVA: 0x2E59464 Offset: 0x2E59464 VA: 0x2E59464 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2E5952C Offset: 0x2E5952C VA: 0x2E5952C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2E595B4 Offset: 0x2E595B4 VA: 0x2E595B4
	public void .ctor() { }

	// RVA: 0x2E59768 Offset: 0x2E59768 VA: 0x2E59768
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E59770 Offset: 0x2E59770 VA: 0x2E59770
	public void <>iFixBaseProxy_OnUIClose() { }
}
