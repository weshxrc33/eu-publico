// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
internal class UGCTimeLine : HHCIHIABELJ, IUGCTimeLine // TypeDefIndex: 38482
{

	// Fields
	private UGCResourceTimeLine m_UGCResource; // 0x50
	private CGIAJEFBIAM m_UGCTimelineData; // 0x58
	private UGCRuntime m_ugcRuntime; // 0x60
	private UGCTimeLineActorLib m_ActorLib; // 0x68
	private List<IUGCTimelineTrack> m_Tracks; // 0x70
	private bool m_IsPlay; // 0x78
	private float m_PlayProgress; // 0x7C
	private float m_LastPlayProgress; // 0x80
	private readonly Dictionary<string, string> m_BoundHuds; // 0x88

	// Methods

	// RVA: 0x6FFFE30 Offset: 0x6FFFE30 VA: 0x6FFFE30
	public UGCRuntime GetUGCRuntime() { }

	// RVA: 0x6FFFE90 Offset: 0x6FFFE90 VA: 0x6FFFE90 Slot: 25
	public UGCTimeLineActorLib GetActorLib() { }

	// RVA: 0x6FFE940 Offset: 0x6FFE940 VA: 0x6FFE940
	public void .ctor(UGCRuntime ugcRuntime, UGCEntityDataStore ds, string entityID) { }

	// RVA: 0x6FFFEF0 Offset: 0x6FFFEF0 VA: 0x6FFFEF0 Slot: 14
	public override void Destroy() { }

	// RVA: 0x6FFEB78 Offset: 0x6FFEB78 VA: 0x6FFEB78 Slot: 16
	public void LoadResourceByUUID(string resUUID) { }

	// RVA: 0x70001B4 Offset: 0x70001B4 VA: 0x70001B4
	public void LoadResourceByPB(CGIAJEFBIAM res) { }

	// RVA: 0x70003C4 Offset: 0x70003C4 VA: 0x70003C4
	private void LoadResComplete(UGCResourceTimeLine res) { }

	// RVA: 0x700022C Offset: 0x700022C VA: 0x700022C
	private void InitTimeline() { }

	// RVA: 0x7000A84 Offset: 0x7000A84 VA: 0x7000A84
	private IUGCTimelineTrack CreateTimeLineTrack(GAEAOKPPCHL trackTypeID) { }

	// RVA: 0x700045C Offset: 0x700045C VA: 0x700045C
	private List<IUGCTimelineTrack> AddTimeLineTrack(FKJIPCNKEHP trackItemRes, IUGCTimelineTrack parentTrack) { }

	// RVA: 0x7000E14 Offset: 0x7000E14 VA: 0x7000E14
	public List<IUGCTimelineTrack> AddTimeLineTrackByPB(FKJIPCNKEHP trackItemRes, int parentTrackId = 0) { }

	// RVA: 0x7001068 Offset: 0x7001068 VA: 0x7001068
	public void RemoveTimeLineTrack(int trackId) { }

	// RVA: 0x7001F60 Offset: 0x7001F60 VA: 0x7001F60
	public void UpdataTimeLineTrackRes(int trackId, FKJIPCNKEHP trackItemRes) { }

	// RVA: 0x6FFDD8C Offset: 0x6FFDD8C VA: 0x6FFDD8C Slot: 20
	public bool IsPlaying() { }

	// RVA: 0x7002588 Offset: 0x7002588 VA: 0x7002588 Slot: 9
	public override void Play() { }

	// RVA: 0x7002790 Offset: 0x7002790 VA: 0x7002790 Slot: 10
	public override void Pause() { }

	// RVA: 0x7002998 Offset: 0x7002998 VA: 0x7002998 Slot: 8
	public override void Reset() { }

	// RVA: 0x7002B08 Offset: 0x7002B08 VA: 0x7002B08 Slot: 12
	public override void Update(float deltaTime) { }

	// RVA: 0x7002C40 Offset: 0x7002C40 VA: 0x7002C40
	private void UpdateLogically() { }

	// RVA: 0x7002D40 Offset: 0x7002D40 VA: 0x7002D40
	private void UpdateLogicallyTrack(IUGCTimelineTrack track) { }

	// RVA: 0x7002530 Offset: 0x7002530 VA: 0x7002530 Slot: 22
	public float GetProgress() { }

	// RVA: 0x70034FC Offset: 0x70034FC VA: 0x70034FC Slot: 23
	public float GetLastPlayProgress() { }

	// RVA: 0x700355C Offset: 0x700355C VA: 0x700355C
	public float GetLength() { }

	// RVA: 0x7002A10 Offset: 0x7002A10 VA: 0x7002A10 Slot: 24
	public void GotoProgress(float progress) { }

	// RVA: 0x6FFEEA4 Offset: 0x6FFEEA4 VA: 0x6FFEEA4
	public bool SetTrackActor(int trackId, BBJHNANHKOG slotData) { }

	// RVA: 0x70035D4 Offset: 0x70035D4 VA: 0x70035D4
	public void DisableTrack(int trackId, bool disable) { }

	// RVA: 0x7003700 Offset: 0x7003700 VA: 0x7003700
	public IUGCTimelineTrack GetTrack(int trackId) { }

	// RVA: 0x7003920 Offset: 0x7003920 VA: 0x7003920
	public List<IUGCTimelineTrack> GetTrackList() { }

	// RVA: 0x7003980 Offset: 0x7003980 VA: 0x7003980
	public void UpdateAgainTrack(int trackId) { }

	// RVA: 0x6FFDDEC Offset: 0x6FFDDEC VA: 0x6FFDDEC
	public bool IsHideUI() { }

	// RVA: 0x6FFEA94 Offset: 0x6FFEA94 VA: 0x6FFEA94
	public void BindHud(string hudAssetID, string hudEntityID) { }

	// RVA: 0x70009B0 Offset: 0x70009B0 VA: 0x70009B0
	private void InitUITimeline() { }

	// RVA: 0x7003B34 Offset: 0x7003B34 VA: 0x7003B34
	private bool GetBoundHud(string hudAssetID, out string hudEntityID) { }

	[CompilerGenerated]
	// RVA: 0x7003C5C Offset: 0x7003C5C VA: 0x7003C5C
	private void <LoadResourceByUUID>b__12_0(bool succ, UGCResourceTimeLine resObj) { }

	// RVA: 0x7003CA4 Offset: 0x7003CA4 VA: 0x7003CA4
	public void <>iFixBaseProxy_Destroy() { }

	// RVA: 0x7003CAC Offset: 0x7003CAC VA: 0x7003CAC
	public void <>iFixBaseProxy_Play() { }

	// RVA: 0x7003CB4 Offset: 0x7003CB4 VA: 0x7003CB4
	public void <>iFixBaseProxy_Pause() { }

	// RVA: 0x7003CBC Offset: 0x7003CBC VA: 0x7003CBC
	public void <>iFixBaseProxy_Reset() { }

	// RVA: 0x7003CC4 Offset: 0x7003CC4 VA: 0x7003CC4
	public void <>iFixBaseProxy_Update(float P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 38481
{

	// Fields
	public static readonly UGCTimeLine.<>c <>9; // 0x0
	public static Comparison<int> <>9__19_0; // 0x8

	// Methods

	// RVA: 0x7003CCC Offset: 0x7003CCC VA: 0x7003CCC
	private static void .cctor() { }

	// RVA: 0x7003D30 Offset: 0x7003D30 VA: 0x7003D30
	public void .ctor() { }

	// RVA: 0x7003D38 Offset: 0x7003D38 VA: 0x7003D38
	internal int <RemoveTimeLineTrack>b__19_0(int a, int b) { }
}
