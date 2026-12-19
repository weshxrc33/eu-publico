// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIClanBaseItemController : UIEasyListItemController // TypeDefIndex: 20039
{

	// Fields
	protected UIButton BtnShowDeatil; // 0xC8
	protected UISprite SelectLine; // 0xD0
	protected UIWidget ClanItemInfoContainer; // 0xD8
	protected UISprite ClanPosition; // 0xE0
	protected UIButton BtnClanPosition; // 0xE8
	protected UILabel AccountState; // 0xF0
	protected UILabel InGameAccountState; // 0xF8
	protected UILabel InGameTime; // 0x100
	protected Transform AccountInfoContainer; // 0x108
	protected object m_Data; // 0x110
	protected UIBaseProfileInfoController m_BaseProfile; // 0x118
	protected string m_ClanPosition; // 0x120
	protected uint COLOR_ONLINE; // 0x128
	protected uint COLOR_OFFLINE; // 0x12C
	protected uint COLOR_INGAME; // 0x130
	protected GameObject BGEven; // 0x138
	protected GameObject BGOdd; // 0x140

	// Methods

	// RVA: 0x2ECBF48 Offset: 0x2ECBF48 VA: 0x2ECBF48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2ECF104 Offset: 0x2ECF104 VA: 0x2ECF104
	protected void OnBtnShowDetailClick() { }

	// RVA: 0x2ECFC40 Offset: 0x2ECFC40 VA: 0x2ECFC40 Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x2ECFCA4 Offset: 0x2ECFCA4 VA: 0x2ECFCA4
	private void OnPopMenuClick(object obj) { }

	// RVA: 0x2ED05A0 Offset: 0x2ED05A0 VA: 0x2ED05A0 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2ED06A4 Offset: 0x2ED06A4 VA: 0x2ED06A4 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2ED07A8 Offset: 0x2ED07A8 VA: 0x2ED07A8
	private void OnClanPositionClick() { }

	// RVA: 0x2ECC3D4 Offset: 0x2ECC3D4 VA: 0x2ECC3D4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2ED0880 Offset: 0x2ED0880 VA: 0x2ED0880
	private float GetAlpha(EPresence.AccountPresence status) { }

	// RVA: 0x2ECD60C Offset: 0x2ECD60C VA: 0x2ECD60C
	public void .ctor() { }

	// RVA: 0x2ED08FC Offset: 0x2ED08FC VA: 0x2ED08FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2ED0904 Offset: 0x2ED0904 VA: 0x2ED0904
	public void <>iFixBaseProxy_OnItemBtnClick() { }

	// RVA: 0x2ED090C Offset: 0x2ED090C VA: 0x2ED090C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x2ED0914 Offset: 0x2ED0914 VA: 0x2ED0914
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 20038
{

	// Fields
	public EClanOperation op; // 0x10
	public ClanMember member_data; // 0x18

	// Methods

	// RVA: 0x2ED0598 Offset: 0x2ED0598 VA: 0x2ED0598
	public void .ctor() { }

	// RVA: 0x2ED091C Offset: 0x2ED091C VA: 0x2ED091C
	internal void <OnPopMenuClick>b__0() { }
}
