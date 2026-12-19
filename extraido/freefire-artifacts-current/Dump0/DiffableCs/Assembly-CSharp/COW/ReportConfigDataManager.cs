// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class ReportConfigDataManager : SingletonModule<ReportConfigDataManager> // TypeDefIndex: 24988
{

	// Fields
	private List<GameModeReportConfigData> m_GameModeReportList; // 0x18
	private List<ReportMainTypeConfigData> m_ReportMainTypeList; // 0x20
	private List<ReportProfileConfigData> m_ReportProfileList; // 0x28

	// Methods

	// RVA: 0x4579A30 Offset: 0x4579A30 VA: 0x4579A30 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4579BD0 Offset: 0x4579BD0 VA: 0x4579BD0 Slot: 8
	protected override void OnCleanup() { }

	[IDTag(0)]
	// RVA: 0x4579CF0 Offset: 0x4579CF0 VA: 0x4579CF0
	public List<uint> GetReportMainTypes(uint gameMode, uint matchMode, uint groupMode) { }

	[IDTag(1)]
	// RVA: 0x457A2E0 Offset: 0x457A2E0 VA: 0x457A2E0
	public List<uint> GetReportMainTypes() { }

	// RVA: 0x457A884 Offset: 0x457A884 VA: 0x457A884
	public List<uint> GetReportTypeByMainType(uint type) { }

	// RVA: 0x457ACA0 Offset: 0x457ACA0 VA: 0x457ACA0
	public uint GetReportMainTypeByReportType(uint reportType) { }

	// RVA: 0x457AEF0 Offset: 0x457AEF0 VA: 0x457AEF0
	public List<uint> GetReportMainTypeInLobbyByType(uint type) { }

	// RVA: 0x457B30C Offset: 0x457B30C VA: 0x457B30C
	public void .ctor() { }
}
