// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCModuleArchTypeMgr : IUGCModule, IUGCModuleArchTypeMgr // TypeDefIndex: 38513
{

	// Fields
	private UGCRuntime ugcRuntime; // 0x10
	private Dictionary<string, ArchType> archTypeMap; // 0x18
	private ArchType archTypeHandler; // 0x20
	private List<ArchType> archTypeFilterHandler; // 0x28
	private Dictionary<long, List<long>> abbrArchType2expArchTypeCache; // 0x30
	private Dictionary<string, long[]> m_cachedArchTypeToComponents; // 0x38

	// Methods

	// RVA: 0x7015DF8 Offset: 0x7015DF8 VA: 0x7015DF8
	public UGCModuleArchTypeMgr Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x7015F90 Offset: 0x7015F90 VA: 0x7015F90 Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x7015FF4 Offset: 0x7015FF4 VA: 0x7015FF4 Slot: 6
	public void Destroy() { }

	// RVA: 0x7016084 Offset: 0x7016084 VA: 0x7016084 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x70160E8 Offset: 0x70160E8 VA: 0x70160E8
	private Tuple2<ArchType, bool> _GetArchTypeByID(string archTypeID) { }

	// RVA: 0x7016204 Offset: 0x7016204 VA: 0x7016204 Slot: 10
	public long[] GetExpandComponentsID(long[] typeIDs) { }

	// RVA: 0x70165C4 Offset: 0x70165C4 VA: 0x70165C4
	public List<long> GetExpandComponentsIDByCache(long[] typeIDs) { }

	// RVA: 0x7016870 Offset: 0x7016870 VA: 0x7016870 Slot: 7
	public string GetArchTypeIDByComponents(long[] typeIDs) { }

	// RVA: 0x7016AB8 Offset: 0x7016AB8 VA: 0x7016AB8 Slot: 8
	public Tuple2<string[], bool> GetArchTypesByFilter(UGCArchTypeFilter filter) { }

	// RVA: 0x70171C8 Offset: 0x70171C8 VA: 0x70171C8
	private List<long> ParseArchTypeID(string archTypeID) { }

	// RVA: 0x7017668 Offset: 0x7017668 VA: 0x7017668 Slot: 9
	public long[] GetArchTypeComponents(string archTypeID) { }

	[IDTag(0)]
	// RVA: 0x7017848 Offset: 0x7017848 VA: 0x7017848 Slot: 11
	public bool ArchTypeHas(string archTypeID, long typeID) { }

	[IDTag(1)]
	// RVA: 0x701791C Offset: 0x701791C VA: 0x701791C Slot: 12
	public bool ArchTypeHas(string archTypeID, long[] typeIDs) { }

	[IDTag(0)]
	// RVA: 0x70179F0 Offset: 0x70179F0 VA: 0x70179F0 Slot: 13
	public bool ArchTypeNot(string archTypeID, long typeID) { }

	[IDTag(1)]
	// RVA: 0x7017AC4 Offset: 0x7017AC4 VA: 0x7017AC4 Slot: 14
	public bool ArchTypeNot(string archTypeID, long[] typeIDs) { }

	// RVA: 0x7017B98 Offset: 0x7017B98 VA: 0x7017B98 Slot: 15
	public bool ArchTypeAny(string archTypeID, long[] typeIDs) { }

	// RVA: 0x7017C6C Offset: 0x7017C6C VA: 0x7017C6C Slot: 16
	public string ArchTypeAddComponents(string archTypeID, long[] typeIDs) { }

	// RVA: 0x7017F78 Offset: 0x7017F78 VA: 0x7017F78 Slot: 17
	public string ArchTypeRemoveComponents(string archTypeID, long[] typeIDs) { }

	// RVA: 0x70181C4 Offset: 0x70181C4 VA: 0x70181C4
	public void .ctor() { }
}
