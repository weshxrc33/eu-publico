// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ReportFeedbackData : IEventContext // TypeDefIndex: 26959
{

	// Fields
	public ulong UserID; // 0x10
	public HMGPJFPFGNN PlayerId; // 0x18
	public uint HeadPic; // 0x30
	public string NickName; // 0x38
	public uint MainReason; // 0x40
	public List<uint> SubReason; // 0x48
	public uint CurrentCreditScore; // 0x50
	public bool IsSuccess; // 0x54
	public List<uint> BehaviorRuleIDs; // 0x58
	public int CreditReduceDelta; // 0x60
	public bool IsImportantReport; // 0x64
	public bool IsQuickReport; // 0x65
	public bool QuickReportAutoAssertSuccess; // 0x66

	// Methods

	// RVA: 0x4CC2088 Offset: 0x4CC2088 VA: 0x4CC2088
	public void .ctor() { }
}
