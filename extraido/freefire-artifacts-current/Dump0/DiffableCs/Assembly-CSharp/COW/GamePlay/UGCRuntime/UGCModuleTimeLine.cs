// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCModuleTimeLine : IUGCModuleTimeLine, IUGCModule // TypeDefIndex: 38480
{

	// Fields
	private UGCRuntime m_ugcRuntime; // 0x10
	private Dictionary<string, UGCTimeLine> m_UGCTimeLineMap; // 0x18
	private List<UGCTimeLine> m_UpdateList; // 0x20
	private uint lastTickGameTime; // 0x28
	private bool m_HideUI; // 0x2C
	private readonly Dictionary<string, UGCModuleTimeLine.DirectorState> m_Directors; // 0x30
	private readonly List<string> m_PendingDirectors; // 0x38
	private readonly List<string> m_StartingDirectors; // 0x40

	// Methods

	// RVA: 0x6FFCD88 Offset: 0x6FFCD88 VA: 0x6FFCD88 Slot: 9
	public void Init(object[] args) { }

	// RVA: 0x6FFCDEC Offset: 0x6FFCDEC VA: 0x6FFCDEC Slot: 10
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6FFCE50 Offset: 0x6FFCE50 VA: 0x6FFCE50 Slot: 11
	public void Destroy() { }

	// RVA: 0x6FFD470 Offset: 0x6FFD470 VA: 0x6FFD470
	public UGCModuleTimeLine Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6FFD690 Offset: 0x6FFD690 VA: 0x6FFD690
	private void OnTickEventHandle() { }

	// RVA: 0x6FFE474 Offset: 0x6FFE474 VA: 0x6FFE474
	private void OnAddTimeLineEntity(string entityID) { }

	// RVA: 0x6FFE4D8 Offset: 0x6FFE4D8 VA: 0x6FFE4D8
	private void OnRemoveTimeLineEntity(string entityID) { }

	[IDTag(1)]
	// RVA: 0x6FFE608 Offset: 0x6FFE608 VA: 0x6FFE608 Slot: 4
	public UGCLogicEntity CreateTimeLine(string timeLineDataUUID) { }

	[IDTag(0)]
	// RVA: 0x6FFE67C Offset: 0x6FFE67C VA: 0x6FFE67C
	public UGCLogicEntity CreateTimeLine(string timeLineDataUUID, string boundHudAssetID, string boundHudEntityID) { }

	// RVA: 0x6FFECEC Offset: 0x6FFECEC VA: 0x6FFECEC Slot: 5
	public void SetTrackActor(UGCLogicEntity entity, int trackId, UGCLogicEntity actorEntity, out FDBLGEFGMIB errorCode) { }

	// RVA: 0x6FFF118 Offset: 0x6FFF118 VA: 0x6FFF118 Slot: 6
	public bool Play(string entityID) { }

	// RVA: 0x6FFF224 Offset: 0x6FFF224 VA: 0x6FFF224 Slot: 7
	public bool Pause(string entityID) { }

	// RVA: 0x6FFF30C Offset: 0x6FFF30C VA: 0x6FFF30C Slot: 8
	public bool Reset(string entityID) { }

	// RVA: 0x6FFF3F4 Offset: 0x6FFF3F4 VA: 0x6FFF3F4
	private void OnAddDirectorEntity(string entityID) { }

	// RVA: 0x6FFF694 Offset: 0x6FFF694 VA: 0x6FFF694
	private void OnRemoveDirectorEntity(string entityID) { }

	// RVA: 0x6FFF8FC Offset: 0x6FFF8FC VA: 0x6FFF8FC
	private void OnDirectorRepItemChanged(string entityID, long propID) { }

	// RVA: 0x6FFDE98 Offset: 0x6FFDE98 VA: 0x6FFDE98
	private void StartPendingDirectors() { }

	// RVA: 0x6FFFAAC Offset: 0x6FFFAAC VA: 0x6FFFAAC
	private string GetDirectorHud(string directorEntityID, out string hudAssetID) { }

	// RVA: 0x6FFF7E4 Offset: 0x6FFF7E4 VA: 0x6FFF7E4
	private void StopDirector(string directorEntityID, UGCModuleTimeLine.DirectorState state) { }

	// RVA: 0x6FFD1C8 Offset: 0x6FFD1C8 VA: 0x6FFD1C8
	private void DestroyDirectors(UGCEntityDataStore dataStore) { }

	// RVA: 0x6FFFC60 Offset: 0x6FFFC60 VA: 0x6FFFC60
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DirectorState // TypeDefIndex: 38478
{

	// Fields
	public string TimeLineEntityID; // 0x10
	public Action<long, UGCSimpleValue> OnRepItemChanged; // 0x18

	// Methods

	// RVA: 0x6FFF68C Offset: 0x6FFF68C VA: 0x6FFF68C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 38479
{

	// Fields
	public UGCModuleTimeLine <>4__this; // 0x10
	public string entityID; // 0x18

	// Methods

	// RVA: 0x6FFF684 Offset: 0x6FFF684 VA: 0x6FFF684
	public void .ctor() { }

	// RVA: 0x6FFFE0C Offset: 0x6FFFE0C VA: 0x6FFFE0C
	internal void <OnAddDirectorEntity>b__0(long propID, UGCSimpleValue value) { }
}
