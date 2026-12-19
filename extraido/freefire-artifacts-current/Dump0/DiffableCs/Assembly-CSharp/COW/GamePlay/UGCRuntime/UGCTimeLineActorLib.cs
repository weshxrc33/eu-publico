// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCTimeLineActorLib // TypeDefIndex: 38483
{

	// Fields
	private CGIAJEFBIAM m_res; // 0x10
	private UGCRuntime m_ugcRuntime; // 0x18
	private Dictionary<string, UGCLogicEntity> m_ActorMap; // 0x20
	private Dictionary<int, UGCLogicEntity> m_TrackActorCustomMap; // 0x28
	private Dictionary<string, UGCLogicEntity> m_WidgetActorMap; // 0x30
	private HashSet<string> m_MissingWidgetSlots; // 0x38
	private UGCTimeLineHudLookup m_HudLookup; // 0x40

	// Methods

	// RVA: 0x7003D60 Offset: 0x7003D60 VA: 0x7003D60
	public void .ctor() { }

	// RVA: 0x7003F64 Offset: 0x7003F64 VA: 0x7003F64
	public bool Init(CGIAJEFBIAM res, UGCRuntime ugcRuntime) { }

	// RVA: 0x7004000 Offset: 0x7004000 VA: 0x7004000
	public void Destroy() { }

	// RVA: 0x7004128 Offset: 0x7004128 VA: 0x7004128
	private BBJHNANHKOG GetResSlotData(string slotName) { }

	[IDTag(1)]
	// RVA: 0x70042F4 Offset: 0x70042F4 VA: 0x70042F4
	public void ClearActorCache(UGCTimelineEntityTrack track) { }

	[IDTag(0)]
	// RVA: 0x70044AC Offset: 0x70044AC VA: 0x70044AC
	public void ClearActorCache(string slotName) { }

	// RVA: 0x7004650 Offset: 0x7004650 VA: 0x7004650
	public UGCLogicEntity GetActor(UGCTimelineEntityTrack track) { }

	// RVA: 0x70047A4 Offset: 0x70047A4 VA: 0x70047A4
	public UGCLogicEntity GetActorBySlotName(string slotName) { }

	// RVA: 0x7004EF4 Offset: 0x7004EF4 VA: 0x7004EF4
	public void SetTrackActor(IUGCTimelineTrack track, BBJHNANHKOG slotData) { }

	// RVA: 0x7004D68 Offset: 0x7004D68 VA: 0x7004D68
	private UGCLogicEntity GetUGCLogicEntity(string entityId) { }

	// RVA: 0x7004DE8 Offset: 0x7004DE8 VA: 0x7004DE8
	private UGCLogicEntity GetCurrentSkyBoxEntity() { }

	// RVA: 0x7003E48 Offset: 0x7003E48 VA: 0x7003E48
	private void InitWidgetCache() { }

	// RVA: 0x70040A0 Offset: 0x70040A0 VA: 0x70040A0
	private void DestroyWidgetCache() { }

	// RVA: 0x7005360 Offset: 0x7005360 VA: 0x7005360
	public void SetHudLookup(UGCTimeLineHudLookup hudLookup) { }

	// RVA: 0x7004580 Offset: 0x7004580 VA: 0x7004580
	private void ClearWidgetSlotCache(string slotName) { }

	// RVA: 0x70053D0 Offset: 0x70053D0 VA: 0x70053D0
	public static string GetHudAssetIDFromWidgetFileID(string widgetFileID) { }

	// RVA: 0x7005228 Offset: 0x7005228 VA: 0x7005228
	private bool IsHudWidgetTrack(IUGCTimelineTrack track) { }

	// RVA: 0x7004944 Offset: 0x7004944 VA: 0x7004944
	private bool TryGetCachedWidget(string slotName, out UGCLogicEntity actor) { }

	// RVA: 0x7004ACC Offset: 0x7004ACC VA: 0x7004ACC
	private UGCLogicEntity GetWidgetActor(BBJHNANHKOG slotData) { }

	// RVA: 0x70054A0 Offset: 0x70054A0 VA: 0x70054A0
	private void MarkWidgetMissing(string slotName, string reason) { }
}
