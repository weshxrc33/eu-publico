// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class EditorMiscData // TypeDefIndex: 32973
{

	// Fields
	private readonly List<CustomString> m_CustomStrings; // 0x10
	private readonly List<LEFBKCKAHIG.HLHONDPDBIB> m_EditorErrors; // 0x18
	private const int ERROR_ENTRY_INITIAL_CAPACITY = 100;
	private readonly UGCEditorErrorComparer m_EditorErrorComparor; // 0x20
	private readonly CSVAsyncDataMap<int, LEFBKCKAHIG.HPDEDMJKFKC> m_EditorErrorConfig; // 0x28
	public UGCMergeMeshPreprocess AutoMergeMesh; // 0x30
	public PALOBPICAEP AutoStreamingGenerator; // 0x38
	public UGCResourceEditor ResourceEditor; // 0x40
	public List<string> RefSceneEntityIDList; // 0x48
	public bool DisableAutoMergeMesh; // 0x50
	private Dictionary<string, UGCWhiteListWordRegionControlData> m_UGCWhiteListWordRegionControlData; // 0x58
	private List<string> m_WhiteListLanguages; // 0x60

	// Methods

	// RVA: 0x57BF38C Offset: 0x57BF38C VA: 0x57BF38C
	public void .ctor(CSVAsyncDataMap<int, LEFBKCKAHIG.HPDEDMJKFKC> config) { }

	// RVA: 0x57BF51C Offset: 0x57BF51C VA: 0x57BF51C
	public void AddCustomStringForInstance(EWorkshop.WordFilterType type, string str, string graphID = "", string ID = "") { }

	// RVA: 0x57BFE70 Offset: 0x57BFE70 VA: 0x57BFE70
	public List<CustomString> GetCustomStrings() { }

	// RVA: 0x57BFED0 Offset: 0x57BFED0 VA: 0x57BFED0
	public void MergeFrom(EditorMiscData otherMiscData) { }

	// RVA: 0x57C00AC Offset: 0x57C00AC VA: 0x57C00AC
	public DACLACEBPKN ExportUserDataForCensorship() { }

	// RVA: 0x57BF6D4 Offset: 0x57BF6D4 VA: 0x57BF6D4
	private bool IsStringInWhitelist(string str) { }

	// RVA: 0x57C0428 Offset: 0x57C0428 VA: 0x57C0428
	public void AddErrorEntry(LEFBKCKAHIG.FBICKHGDLIC errorCode, string entityType = "Object", string entityID = "", string graphID = "", string blockID = "", uint itemType = 0, List<string> extraParams) { }

	// RVA: 0x57C0960 Offset: 0x57C0960 VA: 0x57C0960
	public List<LEFBKCKAHIG.HLHONDPDBIB> GetErrorEntries() { }

	// RVA: 0x57C07D4 Offset: 0x57C07D4 VA: 0x57C07D4
	public int HasErrorEntry(LEFBKCKAHIG.FBICKHGDLIC errorCode, string entityType = "Object", string entityID = "", string graphID = "", string blockID = "", uint itemType = 0) { }

	// RVA: 0x57C09C0 Offset: 0x57C09C0 VA: 0x57C09C0
	public LEFBKCKAHIG.HPDEDMJKFKC GetFirstErrorData() { }

	// RVA: 0x57C0E3C Offset: 0x57C0E3C VA: 0x57C0E3C
	public void SortAllErrors() { }

	// RVA: 0x57C0EC8 Offset: 0x57C0EC8 VA: 0x57C0EC8
	public Dictionary<uint, uint> ExportErrorSummary() { }
}
