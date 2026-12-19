// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMatchFeedbackChoiceItemBaseController : UIBaseController // TypeDefIndex: 21648
{

	// Fields
	protected bool m_Selected; // 0xAA
	protected uint m_OptionId; // 0xAC
	protected uint m_BelongsQuestionId; // 0xB0
	protected bool m_IsSingle; // 0xB4
	protected UIHudMatchFeedBackItemController parentCtrl; // 0xB8

	// Properties
	public bool IsSelected { get; }
	public uint OptionId { get; }

	// Methods

	// RVA: 0x36E85EC Offset: 0x36E85EC VA: 0x36E85EC
	public bool get_IsSelected() { }

	// RVA: 0x36E864C Offset: 0x36E864C VA: 0x36E864C
	public uint get_OptionId() { }

	// RVA: 0x36E86AC Offset: 0x36E86AC VA: 0x36E86AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36E8710 Offset: 0x36E8710 VA: 0x36E8710 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36E8774 Offset: 0x36E8774 VA: 0x36E8774 Slot: 56
	public virtual void SetUIData(string optionText, string optionText2, uint optionId, uint belongsQuestionId, bool isSingle) { }

	// RVA: 0x36E8818 Offset: 0x36E8818 VA: 0x36E8818 Slot: 57
	public virtual void ChangeSelected(bool selected) { }

	// RVA: 0x36E887C Offset: 0x36E887C VA: 0x36E887C Slot: 58
	public virtual void ChangeExclusive(bool selected) { }

	// RVA: 0x36E88E0 Offset: 0x36E88E0 VA: 0x36E88E0 Slot: 59
	public virtual bool IsFilledOut() { }

	// RVA: 0x36E8940 Offset: 0x36E8940 VA: 0x36E8940 Slot: 60
	public virtual string GetOptionInputText() { }

	// RVA: 0x36E89D0 Offset: 0x36E89D0 VA: 0x36E89D0
	public void .ctor() { }

	// RVA: 0x36E8A58 Offset: 0x36E8A58 VA: 0x36E8A58
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36E8A60 Offset: 0x36E8A60 VA: 0x36E8A60
	public void <>iFixBaseProxy_OnUIDestory() { }
}
