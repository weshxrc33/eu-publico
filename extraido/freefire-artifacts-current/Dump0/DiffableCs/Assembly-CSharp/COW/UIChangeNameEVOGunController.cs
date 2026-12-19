// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChangeNameEVOGunController : UIChangeNameBaseController // TypeDefIndex: 16196
{

	// Fields
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0x138
	private SkinOwnAndOpenInfo m_SkinOwnAndOpenInfo; // 0x140
	private WeaponSkinStat m_WeaponSkinStat; // 0x148
	private bool m_HasRequestedRename; // 0x150
	private float m_NextCanConfirmTime; // 0x154
	private readonly ulong m_ConfirmCD; // 0x158

	// Methods

	// RVA: 0x1C7FB14 Offset: 0x1C7FB14 VA: 0x1C7FB14
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C7FBB8 Offset: 0x1C7FBB8 VA: 0x1C7FBB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C7FF20 Offset: 0x1C7FF20 VA: 0x1C7FF20 Slot: 14
	protected override void Awake() { }

	// RVA: 0x1C7FFB8 Offset: 0x1C7FFB8 VA: 0x1C7FFB8 Slot: 80
	protected override void RefreshBtnView(bool isShowEnable) { }

	// RVA: 0x1C8007C Offset: 0x1C8007C VA: 0x1C8007C Slot: 81
	protected override bool CheckNicknameValid(string newName) { }

	// RVA: 0x1C7FD7C Offset: 0x1C7FD7C VA: 0x1C7FD7C
	private void InitView() { }

	// RVA: 0x1C801D4 Offset: 0x1C801D4 VA: 0x1C801D4
	public void RefreshViewData(SkinOwnAndOpenInfo info) { }

	// RVA: 0x1C8040C Offset: 0x1C8040C VA: 0x1C8040C
	private void OnConfirmBtnClick() { }

	// RVA: 0x1C80734 Offset: 0x1C80734 VA: 0x1C80734
	private void ChangeWeaponSkinStat(string newName) { }

	// RVA: 0x1C80884 Offset: 0x1C80884 VA: 0x1C80884
	private void OnReSetBtnClick() { }

	// RVA: 0x1C80914 Offset: 0x1C80914 VA: 0x1C80914 Slot: 82
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C80B78 Offset: 0x1C80B78 VA: 0x1C80B78 Slot: 83
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C80C10 Offset: 0x1C80C10 VA: 0x1C80C10
	public void .ctor() { }

	// RVA: 0x1C80C30 Offset: 0x1C80C30 VA: 0x1C80C30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C80C34 Offset: 0x1C80C34 VA: 0x1C80C34
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x1C80C3C Offset: 0x1C80C3C VA: 0x1C80C3C
	public void <>iFixBaseProxy_RefreshBtnView(bool P0) { }

	// RVA: 0x1C80C9C Offset: 0x1C80C9C VA: 0x1C80C9C
	public bool <>iFixBaseProxy_CheckNicknameValid(string P0) { }

	// RVA: 0x1C80CFC Offset: 0x1C80CFC VA: 0x1C80CFC
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x1C80D00 Offset: 0x1C80D00 VA: 0x1C80D00
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }
}
