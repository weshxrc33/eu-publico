// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMatchFeedBackInputItemController : UIHudMatchFeedbackChoiceItemBaseController // TypeDefIndex: 21652
{

	// Fields
	private UIHudMatchFeedBackInputItemView m_View; // 0xC0
	private string previousText; // 0xC8

	// Methods

	// RVA: 0x36ECBE8 Offset: 0x36ECBE8 VA: 0x36ECBE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x36ECC94 Offset: 0x36ECC94 VA: 0x36ECC94 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36ECFF4 Offset: 0x36ECFF4 VA: 0x36ECFF4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36ED080 Offset: 0x36ED080 VA: 0x36ED080 Slot: 56
	public override void SetUIData(string optionText, string optionText2, uint optionId, uint belongsQuestionId, bool isSingle) { }

	// RVA: 0x36ED338 Offset: 0x36ED338 VA: 0x36ED338 Slot: 57
	public override void ChangeSelected(bool selected) { }

	// RVA: 0x36ED41C Offset: 0x36ED41C VA: 0x36ED41C Slot: 58
	public override void ChangeExclusive(bool selected) { }

	// RVA: 0x36ED59C Offset: 0x36ED59C VA: 0x36ED59C
	private void OnClickItem() { }

	// RVA: 0x36EDD24 Offset: 0x36EDD24 VA: 0x36EDD24
	private void OnInputFieldChanged() { }

	// RVA: 0x36EDECC Offset: 0x36EDECC VA: 0x36EDECC
	private void OnClearBtnClick() { }

	// RVA: 0x36EDF70 Offset: 0x36EDF70 VA: 0x36EDF70 Slot: 60
	public override string GetOptionInputText() { }

	// RVA: 0x36EDFEC Offset: 0x36EDFEC VA: 0x36EDFEC
	public void .ctor() { }

	// RVA: 0x36EE0B4 Offset: 0x36EE0B4 VA: 0x36EE0B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36EE118 Offset: 0x36EE118 VA: 0x36EE118
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x36EE17C Offset: 0x36EE17C VA: 0x36EE17C
	public void <>iFixBaseProxy_SetUIData(string P0, string P1, uint P2, uint P3, bool P4) { }

	// RVA: 0x36EE220 Offset: 0x36EE220 VA: 0x36EE220
	public void <>iFixBaseProxy_ChangeSelected(bool P0) { }

	// RVA: 0x36EE284 Offset: 0x36EE284 VA: 0x36EE284
	public void <>iFixBaseProxy_ChangeExclusive(bool P0) { }

	// RVA: 0x36EE2E8 Offset: 0x36EE2E8 VA: 0x36EE2E8
	public string <>iFixBaseProxy_GetOptionInputText() { }
}
