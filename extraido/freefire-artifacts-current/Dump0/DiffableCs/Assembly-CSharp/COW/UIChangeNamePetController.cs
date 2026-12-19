// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChangeNamePetController : UIChangeNameBaseController // TypeDefIndex: 16198
{

	// Fields
	private UIModelPet m_ModelPet; // 0x138
	private PetInfo m_PetData; // 0x140
	private PetRenameCostData m_CostData; // 0x148
	private bool m_HasRequestedRename; // 0x150
	private bool isFree; // 0x151

	// Methods

	// RVA: 0x1C818E8 Offset: 0x1C818E8 VA: 0x1C818E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C8198C Offset: 0x1C8198C VA: 0x1C8198C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C820E0 Offset: 0x1C820E0 VA: 0x1C820E0 Slot: 72
	public override void EnterByReturn() { }

	// RVA: 0x1C8219C Offset: 0x1C8219C VA: 0x1C8219C Slot: 14
	protected override void Awake() { }

	// RVA: 0x1C82234 Offset: 0x1C82234 VA: 0x1C82234 Slot: 80
	protected override void RefreshBtnView(bool isShowEnable) { }

	// RVA: 0x1C822F8 Offset: 0x1C822F8 VA: 0x1C822F8 Slot: 81
	protected override bool CheckNicknameValid(string newName) { }

	// RVA: 0x1C81B00 Offset: 0x1C81B00 VA: 0x1C81B00
	private void InitView() { }

	// RVA: 0x1C82480 Offset: 0x1C82480 VA: 0x1C82480
	private void RefreshInputNewName(string curName) { }

	// RVA: 0x1C81CA4 Offset: 0x1C81CA4 VA: 0x1C81CA4
	private void RefreshViewData() { }

	// RVA: 0x1C82590 Offset: 0x1C82590 VA: 0x1C82590
	private void OnDiamondBtnClick() { }

	// RVA: 0x1C82838 Offset: 0x1C82838 VA: 0x1C82838 Slot: 82
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C82B80 Offset: 0x1C82B80 VA: 0x1C82B80 Slot: 83
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C82C18 Offset: 0x1C82C18 VA: 0x1C82C18
	public void .ctor() { }

	// RVA: 0x1C82C30 Offset: 0x1C82C30 VA: 0x1C82C30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C82C34 Offset: 0x1C82C34 VA: 0x1C82C34
	public void <>iFixBaseProxy_EnterByReturn() { }

	// RVA: 0x1C82C3C Offset: 0x1C82C3C VA: 0x1C82C3C
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x1C82C44 Offset: 0x1C82C44 VA: 0x1C82C44
	public void <>iFixBaseProxy_RefreshBtnView(bool P0) { }

	// RVA: 0x1C82CA4 Offset: 0x1C82CA4 VA: 0x1C82CA4
	public bool <>iFixBaseProxy_CheckNicknameValid(string P0) { }

	// RVA: 0x1C82D04 Offset: 0x1C82D04 VA: 0x1C82D04
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x1C82D08 Offset: 0x1C82D08 VA: 0x1C82D08
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }
}
