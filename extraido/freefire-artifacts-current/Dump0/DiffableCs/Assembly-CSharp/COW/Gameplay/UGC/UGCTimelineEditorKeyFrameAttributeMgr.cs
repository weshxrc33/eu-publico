// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTimelineEditorKeyFrameAttributeMgr // TypeDefIndex: 33153
{

	// Fields
	private Dictionary<string, GAMJHMNCFKN> m_TimelineArgumentConfigs; // 0x10
	private Dictionary<string, KOEJEEJJFMK> m_TimelineEntityAttributeConfigs; // 0x18
	private Dictionary<string, Dictionary<long, ItemEditAttributeUIData_V2>> m_TimelineArgumentHideUIConfigs; // 0x20

	// Methods

	// RVA: 0x58A13D0 Offset: 0x58A13D0 VA: 0x58A13D0
	public void Clear() { }

	[IDTag(1)]
	// RVA: 0x58A14A8 Offset: 0x58A14A8 VA: 0x58A14A8
	public void LoadDataFromJsonData() { }

	[IDTag(0)]
	// RVA: 0x58A1644 Offset: 0x58A1644 VA: 0x58A1644
	private void LoadDataFromJsonData(JsonData jObjRoot) { }

	// RVA: 0x58A1CD8 Offset: 0x58A1CD8 VA: 0x58A1CD8
	private GAMJHMNCFKN CreateTimelineAttributeConfig(string entityType, string locKey, Dictionary<long, ItemEditAttributeUIData_V2> attributeConfigItems, Dictionary<long, List<ItemEditAttributeUIData_V2>> relatedItems) { }

	// RVA: 0x58A18F4 Offset: 0x58A18F4 VA: 0x58A18F4
	private void LoadAttributesProcess(string entityType, JsonData jAttributeObj, ref Dictionary<long, ItemEditAttributeUIData_V2> uiDataDic, ref Dictionary<long, List<ItemEditAttributeUIData_V2>> uiRelatedDataDic, ref Dictionary<long, ItemEditAttributeUIData_V2> hideConfig) { }

	// RVA: 0x58A2014 Offset: 0x58A2014 VA: 0x58A2014
	public KOEJEEJJFMK AddTimelineItemAttribute(string entityType, Dictionary<long, ItemEditAttributeUIData_V2> attributeConfigItems, Dictionary<long, List<ItemEditAttributeUIData_V2>> relatedItems) { }

	// RVA: 0x58A213C Offset: 0x58A213C VA: 0x58A213C
	public bool TryGetTimelineAttributeUIDataList(string entityType, out KOEJEEJJFMK config) { }

	// RVA: 0x58A21F0 Offset: 0x58A21F0 VA: 0x58A21F0
	public bool TryGetTimelineArgumentUIDataList(string clipName, out GAMJHMNCFKN config) { }

	// RVA: 0x58A2300 Offset: 0x58A2300 VA: 0x58A2300
	public bool TryGetTimelineArgumentHideUIDataList(string clipName, out Dictionary<long, ItemEditAttributeUIData_V2> map) { }

	// RVA: 0x58A23EC Offset: 0x58A23EC VA: 0x58A23EC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x58A2520 Offset: 0x58A2520 VA: 0x58A2520
	private void <LoadDataFromJsonData>b__4_0(uint tid, bool ret, Object ffRes) { }
}
