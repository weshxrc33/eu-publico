// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChangeNameFriendAliasController : UIChangeNameBaseController // TypeDefIndex: 16197
{

	// Fields
	private UIModelFriends m_ModelFriends; // 0x138
	private ulong m_ID; // 0x140

	// Methods

	// RVA: 0x1C80D04 Offset: 0x1C80D04 VA: 0x1C80D04
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C80DA8 Offset: 0x1C80DA8 VA: 0x1C80DA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C810C0 Offset: 0x1C810C0 VA: 0x1C810C0 Slot: 14
	protected override void Awake() { }

	// RVA: 0x1C81158 Offset: 0x1C81158 VA: 0x1C81158 Slot: 80
	protected override void RefreshBtnView(bool isShowEnable) { }

	// RVA: 0x1C8121C Offset: 0x1C8121C VA: 0x1C8121C Slot: 81
	protected override bool CheckNicknameValid(string newName) { }

	// RVA: 0x1C80F1C Offset: 0x1C80F1C VA: 0x1C80F1C
	private void InitView() { }

	// RVA: 0x1C81394 Offset: 0x1C81394 VA: 0x1C81394
	public void RefreshViewData(ulong friend_ID) { }

	// RVA: 0x1C813F8 Offset: 0x1C813F8 VA: 0x1C813F8
	private void RefreshInputNewNameView() { }

	// RVA: 0x1C81574 Offset: 0x1C81574 VA: 0x1C81574
	private void OnConfirmBtnClick() { }

	// RVA: 0x1C8166C Offset: 0x1C8166C VA: 0x1C8166C Slot: 82
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C81764 Offset: 0x1C81764 VA: 0x1C81764 Slot: 83
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C817FC Offset: 0x1C817FC VA: 0x1C817FC
	public void .ctor() { }

	// RVA: 0x1C81814 Offset: 0x1C81814 VA: 0x1C81814
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C81818 Offset: 0x1C81818 VA: 0x1C81818
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x1C81820 Offset: 0x1C81820 VA: 0x1C81820
	public void <>iFixBaseProxy_RefreshBtnView(bool P0) { }

	// RVA: 0x1C81880 Offset: 0x1C81880 VA: 0x1C81880
	public bool <>iFixBaseProxy_CheckNicknameValid(string P0) { }

	// RVA: 0x1C818E0 Offset: 0x1C818E0 VA: 0x1C818E0
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x1C818E4 Offset: 0x1C818E4 VA: 0x1C818E4
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }
}
