// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChangeNamePlanController : UIChangeNameBaseController // TypeDefIndex: 16199
{

	// Fields
	private UIModelLoadout m_ModelLoadout; // 0x138
	[CompilerGenerated]
	private int <CurrentPlanIndex>k__BackingField; // 0x140

	// Properties
	public int CurrentPlanIndex { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1C82D0C Offset: 0x1C82D0C VA: 0x1C82D0C
	public int get_CurrentPlanIndex() { }

	[CompilerGenerated]
	// RVA: 0x1C82D14 Offset: 0x1C82D14 VA: 0x1C82D14
	public void set_CurrentPlanIndex(int value) { }

	// RVA: 0x1C82D1C Offset: 0x1C82D1C VA: 0x1C82D1C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C82DC0 Offset: 0x1C82DC0 VA: 0x1C82DC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C830D4 Offset: 0x1C830D4 VA: 0x1C830D4 Slot: 14
	protected override void Awake() { }

	// RVA: 0x1C8316C Offset: 0x1C8316C VA: 0x1C8316C Slot: 80
	protected override void RefreshBtnView(bool isShowEnable) { }

	// RVA: 0x1C83210 Offset: 0x1C83210 VA: 0x1C83210 Slot: 81
	protected override bool CheckNicknameValid(string newName) { }

	// RVA: 0x1C82F30 Offset: 0x1C82F30 VA: 0x1C82F30
	private void InitView() { }

	// RVA: 0x1C8373C Offset: 0x1C8373C VA: 0x1C8373C
	public void RefreshViewData() { }

	// RVA: 0x1C83874 Offset: 0x1C83874 VA: 0x1C83874
	private void OnConfirmBtnClick() { }

	// RVA: 0x1C83A78 Offset: 0x1C83A78 VA: 0x1C83A78 Slot: 82
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C83B58 Offset: 0x1C83B58 VA: 0x1C83B58 Slot: 83
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C83BF4 Offset: 0x1C83BF4 VA: 0x1C83BF4
	public void .ctor() { }

	// RVA: 0x1C83BFC Offset: 0x1C83BFC VA: 0x1C83BFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C83C04 Offset: 0x1C83C04 VA: 0x1C83C04
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x1C83C0C Offset: 0x1C83C0C VA: 0x1C83C0C
	public void <>iFixBaseProxy_RefreshBtnView(bool P0) { }

	// RVA: 0x1C83C14 Offset: 0x1C83C14 VA: 0x1C83C14
	public bool <>iFixBaseProxy_CheckNicknameValid(string P0) { }

	// RVA: 0x1C83C1C Offset: 0x1C83C1C VA: 0x1C83C1C
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x1C83C24 Offset: 0x1C83C24 VA: 0x1C83C24
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }
}
