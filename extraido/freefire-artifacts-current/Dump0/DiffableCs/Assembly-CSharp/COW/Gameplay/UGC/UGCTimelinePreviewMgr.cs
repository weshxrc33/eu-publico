// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTimelinePreviewMgr // TypeDefIndex: 33166
{

	// Fields
	private UGCRuntime m_UGCRuntime; // 0x10
	private Dictionary<string, IUGCTimelinePreviewEntity> m_previewEntityMap; // 0x18
	private Dictionary<int, IUGCTimelinePreviewTrack> m_previewTrackMap; // 0x20
	private UGCTimeLine m_UGCTimeLine; // 0x28

	// Properties
	public UGCRuntime UGCRuntime { get; }

	// Methods

	// RVA: 0x58A52F4 Offset: 0x58A52F4 VA: 0x58A52F4
	public UGCRuntime get_UGCRuntime() { }

	// RVA: 0x58A5354 Offset: 0x58A5354 VA: 0x58A5354
	public bool Init() { }

	// RVA: 0x58A54B8 Offset: 0x58A54B8 VA: 0x58A54B8
	public void Destroy() { }

	// RVA: 0x58A5988 Offset: 0x58A5988 VA: 0x58A5988
	public void CreatePreviewEntity(string entityId, string slotName) { }

	// RVA: 0x58A5DA0 Offset: 0x58A5DA0 VA: 0x58A5DA0
	public void CreatePreviewEntityByTimelineData(CGIAJEFBIAM data) { }

	// RVA: 0x58A5F3C Offset: 0x58A5F3C VA: 0x58A5F3C
	public void RemovePreviewEntity(string entityId, string slotName) { }

	// RVA: 0x58A60DC Offset: 0x58A60DC VA: 0x58A60DC
	public bool ExistPreviewEntity(string entityId) { }

	// RVA: 0x58A2AB4 Offset: 0x58A2AB4 VA: 0x58A2AB4
	public IUGCTimelinePreviewEntity GetPreviewEntity(string entityId) { }

	// RVA: 0x58A6184 Offset: 0x58A6184 VA: 0x58A6184
	public IUGCValue GetPreviewRepItemData(string entityId, long propId) { }

	// RVA: 0x58A62EC Offset: 0x58A62EC VA: 0x58A62EC
	private void AddTimeLinePrevieTrack(IUGCTimelineTrack track) { }

	// RVA: 0x58A6618 Offset: 0x58A6618 VA: 0x58A6618
	private void RemoveTimeLinePrevieTrack(int trackId) { }

	// RVA: 0x58A6A7C Offset: 0x58A6A7C VA: 0x58A6A7C
	public void StartPreview(CGIAJEFBIAM data) { }

	// RVA: 0x58A553C Offset: 0x58A553C VA: 0x58A553C
	public void EndPreview() { }

	// RVA: 0x58A6FB4 Offset: 0x58A6FB4 VA: 0x58A6FB4
	public void AddTimeLineTrack(FKJIPCNKEHP trackItemRes, int parentTrackId) { }

	// RVA: 0x58A7154 Offset: 0x58A7154 VA: 0x58A7154
	public void RemoveTimeLineTrack(int trackId) { }

	// RVA: 0x58A71F4 Offset: 0x58A71F4 VA: 0x58A71F4
	public void UpdataTimeLineTrackRes(int trackId, FKJIPCNKEHP trackItemRes) { }

	// RVA: 0x58A7290 Offset: 0x58A7290 VA: 0x58A7290
	public bool IsPlaying() { }

	// RVA: 0x58A7304 Offset: 0x58A7304 VA: 0x58A7304
	public bool Play() { }

	// RVA: 0x58A7394 Offset: 0x58A7394 VA: 0x58A7394
	public bool Pause() { }

	// RVA: 0x58A7424 Offset: 0x58A7424 VA: 0x58A7424
	public bool Reset() { }

	// RVA: 0x58A74B4 Offset: 0x58A74B4 VA: 0x58A74B4
	public bool GotoPlayStop(float progress) { }

	// RVA: 0x58A77F4 Offset: 0x58A77F4 VA: 0x58A77F4
	public void Update(float deltaTime) { }

	// RVA: 0x58A6CB8 Offset: 0x58A6CB8 VA: 0x58A6CB8
	public void UpdateAgain(int trackId = 0) { }

	// RVA: 0x58A2A44 Offset: 0x58A2A44 VA: 0x58A2A44
	public float GetProgress() { }

	// RVA: 0x58A7894 Offset: 0x58A7894 VA: 0x58A7894
	public void RegisterRepItemChangeEvent(string entityID, Action<long, UGCSimpleValue> handler) { }

	// RVA: 0x58A792C Offset: 0x58A792C VA: 0x58A792C
	public void UnRegisterRepItemChangeEvent(string entityID, Action<long, UGCSimpleValue> handler) { }

	// RVA: 0x58A79C4 Offset: 0x58A79C4 VA: 0x58A79C4
	public void DisableTrack(int trackId, bool disable) { }

	// RVA: 0x58A7A50 Offset: 0x58A7A50 VA: 0x58A7A50
	public void .ctor() { }
}
