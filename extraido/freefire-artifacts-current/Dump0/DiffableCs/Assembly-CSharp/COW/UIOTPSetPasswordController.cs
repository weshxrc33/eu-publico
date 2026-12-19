// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIOTPSetPasswordController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18149
{

	// Fields
	private UIOTPSetPasswordView m_View; // 0xB0
	private UIModelOTP m_ModelOTP; // 0xB8

	// Methods

	// RVA: 0x265905C Offset: 0x265905C VA: 0x265905C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2659108 Offset: 0x2659108 VA: 0x2659108 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2659804 Offset: 0x2659804 VA: 0x2659804 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x265950C Offset: 0x265950C VA: 0x265950C
	private void InitUIData() { }

	// RVA: 0x2659868 Offset: 0x2659868 VA: 0x2659868
	private void OnConfirmBtnClick() { }

	// RVA: 0x2659AA0 Offset: 0x2659AA0 VA: 0x2659AA0
	private void OnInputPasswordChange() { }

	// RVA: 0x2659CB0 Offset: 0x2659CB0 VA: 0x2659CB0
	private void OnInputPasswordSecondChange() { }

	// RVA: 0x2659DD8 Offset: 0x2659DD8 VA: 0x2659DD8
	private void OnPasswordEyeBtnClick() { }

	// RVA: 0x2659ED0 Offset: 0x2659ED0 VA: 0x2659ED0
	private void OnPasswordSecondEyeBtnClick() { }

	// RVA: 0x2659BC8 Offset: 0x2659BC8 VA: 0x2659BC8
	private bool CheckInputNumberCanConfirm() { }

	// RVA: 0x2659A04 Offset: 0x2659A04 VA: 0x2659A04
	private bool CheckPasswordAreSame() { }

	// RVA: 0x2659FC8 Offset: 0x2659FC8 VA: 0x2659FC8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x265A088 Offset: 0x265A088 VA: 0x265A088 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x265A114 Offset: 0x265A114 VA: 0x265A114
	public void .ctor() { }

	// RVA: 0x265A19C Offset: 0x265A19C VA: 0x265A19C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x265A1A4 Offset: 0x265A1A4 VA: 0x265A1A4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
