// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityOperationController : UIBaseController // TypeDefIndex: 15387
{

	// Fields
	protected GameObject m_OperateWhite; // 0xB0
	protected GameObject m_OperateGray; // 0xB8
	protected GameObject m_OperateYellow; // 0xC0
	protected UILabel m_OperateTitle; // 0xC8
	protected GameObject m_OperateGained; // 0xD0
	protected UILabel m_OperateGainedLabel; // 0xD8

	// Methods

	[IDTag(0)]
	// RVA: 0x1975174 Offset: 0x1975174 VA: 0x1975174 Slot: 56
	protected virtual void ResetOperateStatus() { }

	[IDTag(0)]
	// RVA: 0x1975204 Offset: 0x1975204 VA: 0x1975204 Slot: 57
	protected virtual void SetNotStartStatus() { }

	[IDTag(0)]
	// RVA: 0x1975308 Offset: 0x1975308 VA: 0x1975308 Slot: 58
	protected virtual void SetGoToStatus() { }

	[IDTag(0)]
	// RVA: 0x197540C Offset: 0x197540C VA: 0x197540C Slot: 59
	protected virtual void SetUnClaimableStatus() { }

	[IDTag(0)]
	// RVA: 0x1975510 Offset: 0x1975510 VA: 0x1975510 Slot: 60
	protected virtual void SetClaimableStatus() { }

	[IDTag(0)]
	// RVA: 0x19755DC Offset: 0x19755DC VA: 0x19755DC Slot: 61
	protected virtual void SetClaimedStatus() { }

	[IDTag(0)]
	// RVA: 0x1975768 Offset: 0x1975768 VA: 0x1975768 Slot: 62
	protected virtual void SetExpiredStatus() { }

	[IDTag(0)]
	// RVA: 0x197586C Offset: 0x197586C VA: 0x197586C Slot: 63
	protected virtual void SetCompleteStatus() { }

	[IDTag(1)]
	// RVA: 0x19759F8 Offset: 0x19759F8 VA: 0x19759F8 Slot: 64
	protected virtual void ResetOperateStatus(UIActivityOperationController.OperationGo go) { }

	[IDTag(1)]
	// RVA: 0x1975AB8 Offset: 0x1975AB8 VA: 0x1975AB8 Slot: 65
	protected virtual void SetNotStartStatus(UIActivityOperationController.OperationGo go) { }

	[IDTag(1)]
	// RVA: 0x1975BF8 Offset: 0x1975BF8 VA: 0x1975BF8 Slot: 66
	protected virtual void SetGoToStatus(UIActivityOperationController.OperationGo go) { }

	[IDTag(1)]
	// RVA: 0x1975D38 Offset: 0x1975D38 VA: 0x1975D38 Slot: 67
	protected virtual void SetUnClaimableStatus(UIActivityOperationController.OperationGo go) { }

	[IDTag(1)]
	// RVA: 0x1975E78 Offset: 0x1975E78 VA: 0x1975E78 Slot: 68
	protected virtual void SetClaimableStatus(UIActivityOperationController.OperationGo go) { }

	[IDTag(1)]
	// RVA: 0x1975F80 Offset: 0x1975F80 VA: 0x1975F80 Slot: 69
	protected virtual void SetClaimedStatus(UIActivityOperationController.OperationGo go) { }

	[IDTag(1)]
	// RVA: 0x197615C Offset: 0x197615C VA: 0x197615C Slot: 70
	protected virtual void SetExpiredStatus(UIActivityOperationController.OperationGo go) { }

	[IDTag(1)]
	// RVA: 0x197629C Offset: 0x197629C VA: 0x197629C Slot: 71
	protected virtual void SetCompleteStatus(UIActivityOperationController.OperationGo go) { }

	// RVA: 0x19624A4 Offset: 0x19624A4 VA: 0x19624A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected struct OperationGo // TypeDefIndex: 15386
{

	// Fields
	public GameObject gameObject; // 0x0
	public GameObject OperateWhite; // 0x8
	public GameObject OperateGray; // 0x10
	public GameObject OperateYellow; // 0x18
	public UILabel OperateTitle; // 0x20
	public GameObject OperateGained; // 0x28
	public UILabel OperateGainedLabel; // 0x30

	// Methods

	// RVA: 0x19764B4 Offset: 0x19764B4 VA: 0x19764B4
	public void .ctor(GameObject go, GameObject OperateWhite, GameObject OperateGray, GameObject OperateYellow, UILabel OperateTitle, GameObject OperateGained, UILabel OperateGainedLabel) { }
}
