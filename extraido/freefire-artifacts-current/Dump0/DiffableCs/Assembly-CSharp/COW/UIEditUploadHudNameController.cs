// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEditUploadHudNameController : UIChangeNameBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20417
{

	// Fields
	private UIModelKolHud m_ModelKolHud; // 0x138
	private int m_EditPlanIndex; // 0x140
	private string m_DefaultName; // 0x148

	// Methods

	// RVA: 0x3080B4C Offset: 0x3080B4C VA: 0x3080B4C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3080BF8 Offset: 0x3080BF8 VA: 0x3080BF8 Slot: 14
	protected override void Awake() { }

	// RVA: 0x3080C98 Offset: 0x3080C98 VA: 0x3080C98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3081048 Offset: 0x3081048 VA: 0x3081048 Slot: 80
	protected override void RefreshBtnView(bool isShowEnable) { }

	// RVA: 0x3080E9C Offset: 0x3080E9C VA: 0x3080E9C
	private void InitView() { }

	// RVA: 0x3081118 Offset: 0x3081118 VA: 0x3081118 Slot: 81
	protected override bool CheckNicknameValid(string newName) { }

	// RVA: 0x30812A4 Offset: 0x30812A4 VA: 0x30812A4
	private void OnConfirmBtnClick() { }

	// RVA: 0x308146C Offset: 0x308146C VA: 0x308146C
	public void SetEditNameIndex(uint index) { }

	// RVA: 0x3081700 Offset: 0x3081700 VA: 0x3081700
	public void .ctor() { }

	// RVA: 0x308176C Offset: 0x308176C VA: 0x308176C
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x3081774 Offset: 0x3081774 VA: 0x3081774
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x308177C Offset: 0x308177C VA: 0x308177C
	public void <>iFixBaseProxy_RefreshBtnView(bool P0) { }

	// RVA: 0x3081784 Offset: 0x3081784 VA: 0x3081784
	public bool <>iFixBaseProxy_CheckNicknameValid(string P0) { }
}
