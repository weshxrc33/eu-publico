// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class RejectReasonDataManager : SingletonModule<RejectReasonDataManager> // TypeDefIndex: 27596
{

	// Fields
	private Dictionary<uint, RejectReasonData> m_Data; // 0x18
	private RejectReasonData m_TimeOutRejectData; // 0x20
	private RejectReasonData m_InGameRejectData; // 0x28

	// Methods

	// RVA: 0x4E6E6DC Offset: 0x4E6E6DC VA: 0x4E6E6DC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4E6E7F8 Offset: 0x4E6E7F8 VA: 0x4E6E7F8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4E6E854 Offset: 0x4E6E854 VA: 0x4E6E854
	public RejectReasonData GetRejectReasonData(uint id) { }

	// RVA: 0x4E6E910 Offset: 0x4E6E910 VA: 0x4E6E910
	public List<RejectReasonData> GetAllData() { }

	// RVA: 0x4E6E9B4 Offset: 0x4E6E9B4 VA: 0x4E6E9B4
	public RejectReasonData GetTimeOutRejectData() { }

	// RVA: 0x4E6EBCC Offset: 0x4E6EBCC VA: 0x4E6EBCC
	public RejectReasonData GetInGameRejectData() { }

	// RVA: 0x4E6EDA4 Offset: 0x4E6EDA4 VA: 0x4E6EDA4
	public void .ctor() { }
}
