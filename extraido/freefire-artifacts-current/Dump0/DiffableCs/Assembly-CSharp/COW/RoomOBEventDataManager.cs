// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomOBEventDataManager : SingletonModule<RoomOBEventDataManager> // TypeDefIndex: 25027
{

	// Fields
	private Dictionary<byte, RoomOBEventData> m_GlobalEventDataDic; // 0x18
	private Dictionary<byte, RoomOBEventData> m_LocalEventDataDic; // 0x20

	// Methods

	// RVA: 0x4585428 Offset: 0x4585428 VA: 0x4585428 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x45856E0 Offset: 0x45856E0 VA: 0x45856E0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4585780 Offset: 0x4585780 VA: 0x4585780
	public RoomOBEventData GetOBEventDataByID(byte eID) { }

	// RVA: 0x4585870 Offset: 0x4585870 VA: 0x4585870
	public RoomOBEventData GetGlobalEventDataByTypeName(string typeName) { }

	// RVA: 0x4585A44 Offset: 0x4585A44 VA: 0x4585A44
	public Dictionary<byte, RoomOBEventData> GetGlobalObEventDatas() { }

	// RVA: 0x4585AA4 Offset: 0x4585AA4 VA: 0x4585AA4
	public Dictionary<byte, RoomOBEventData> GetLocalObEventDatas() { }

	// RVA: 0x4585B04 Offset: 0x4585B04 VA: 0x4585B04
	public int[] GetPollEventCounts() { }

	// RVA: 0x4585C50 Offset: 0x4585C50 VA: 0x4585C50
	public int[] GetPollDurations() { }

	// RVA: 0x4585D9C Offset: 0x4585D9C VA: 0x4585D9C
	public void .ctor() { }
}
