// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAccountManagementItemController : UIBaseController // TypeDefIndex: 19712
{

	// Fields
	private UIAccountManagementItemView m_View; // 0xB0
	private AccountPlatform m_Platform; // 0xB8
	private bool m_IsMainPlatform; // 0xBC
	private bool m_IsBind; // 0xBD

	// Properties
	public AccountPlatform Platform { get; }

	// Methods

	// RVA: 0x2D01DF8 Offset: 0x2D01DF8 VA: 0x2D01DF8
	public AccountPlatform get_Platform() { }

	// RVA: 0x2D01E58 Offset: 0x2D01E58 VA: 0x2D01E58
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D01F04 Offset: 0x2D01F04 VA: 0x2D01F04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D02240 Offset: 0x2D02240 VA: 0x2D02240 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D022A4 Offset: 0x2D022A4 VA: 0x2D022A4
	public void SetViewData(AccountPlatform platform) { }

	// RVA: 0x2D023FC Offset: 0x2D023FC VA: 0x2D023FC
	public void RefreshBindData() { }

	// RVA: 0x2D026C0 Offset: 0x2D026C0 VA: 0x2D026C0
	private void OnBindBtnClick() { }

	// RVA: 0x2D02840 Offset: 0x2D02840 VA: 0x2D02840
	private void OnUnBindBtnClick() { }

	// RVA: 0x2D02C78 Offset: 0x2D02C78 VA: 0x2D02C78
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2D02D00 Offset: 0x2D02D00 VA: 0x2D02D00
	private void <OnUnBindBtnClick>b__12_0() { }

	// RVA: 0x2D02D84 Offset: 0x2D02D84 VA: 0x2D02D84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D02D8C Offset: 0x2D02D8C VA: 0x2D02D8C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
