// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCTypeMap : IUGCTypeMap // TypeDefIndex: 38560
{

	// Fields
	public static readonly FNGEONIPDOK TypeMapping; // 0x0
	private const long Type_Object = 0;
	private const string TypeName_Object = "Object";
	private JIFCJJNJCAO typeTree; // 0x10
	private Dictionary<string, long> typeName2ID; // 0x18
	private Dictionary<long, KBLOFKHCFEF> typeMap; // 0x20
	private UGCTypeMapCyclePool cyclePool; // 0x28
	private Dictionary<long, UGCComponentProp> propID2PropsDesc; // 0x30
	private Dictionary<int, UGCComponentProp> syncID2PropsDesc; // 0x38
	private Dictionary<long, List<UGCComponentProp>> componentProps; // 0x40
	private Dictionary<long, BFONPJJLDNE> componentTypeMap; // 0x48

	// Methods

	// RVA: 0x7084028 Offset: 0x7084028 VA: 0x7084028
	public UGCTypeMap Create(JIFCJJNJCAO typeTreeBytes) { }

	// RVA: 0x7084358 Offset: 0x7084358 VA: 0x7084358
	private void _ParseTypeTree() { }

	// RVA: 0x7084B40 Offset: 0x7084B40 VA: 0x7084B40 Slot: 4
	public void InitCustomTypeMap(JIFCJJNJCAO customTypeMap) { }

	// RVA: 0x70852AC Offset: 0x70852AC VA: 0x70852AC Slot: 5
	public long TypeNameToID(string typeName) { }

	// RVA: 0x7085370 Offset: 0x7085370 VA: 0x7085370 Slot: 25
	public bool IsCustomType(long typeID) { }

	// RVA: 0x70853E4 Offset: 0x70853E4 VA: 0x70853E4 Slot: 6
	public string TypeIDToName(long typeID) { }

	// RVA: 0x70855FC Offset: 0x70855FC VA: 0x70855FC Slot: 7
	public Tuple2<KBLOFKHCFEF, bool> FindType(long typeID) { }

	// RVA: 0x7085750 Offset: 0x7085750 VA: 0x7085750 Slot: 26
	public BFONPJJLDNE FindComponent(long typeID) { }

	// RVA: 0x708581C Offset: 0x708581C VA: 0x708581C Slot: 8
	public Tuple2<KBLOFKHCFEF, bool> FindTypeByName(string typeName) { }

	// RVA: 0x7085924 Offset: 0x7085924 VA: 0x7085924 Slot: 10
	public bool IsSubclassOfByName(string targetBaseTypeName, string typeName) { }

	// RVA: 0x7085A18 Offset: 0x7085A18 VA: 0x7085A18 Slot: 9
	public bool IsSubClassOf(long targetBaseTypeID, long typeID) { }

	// RVA: 0x7085B64 Offset: 0x7085B64 VA: 0x7085B64
	private List<long> _InternalGetType2ObjectBaseTypes(List<long> result, KBLOFKHCFEF targetType) { }

	// RVA: 0x7085D30 Offset: 0x7085D30 VA: 0x7085D30 Slot: 11
	public List<long> GetType2ObjectBaseTypes(long targetTypeID) { }

	// RVA: 0x7085E38 Offset: 0x7085E38 VA: 0x7085E38 Slot: 12
	public List<long> ExpandTypeID2Components(long typeID) { }

	// RVA: 0x7085E9C Offset: 0x7085E9C VA: 0x7085E9C Slot: 13
	public bool ContainsDeclare(int declare, BIKLMDGKLJI keyword) { }

	// RVA: 0x7085F1C Offset: 0x7085F1C VA: 0x7085F1C Slot: 14
	public Tuple2<long, bool> GetEnumConstType(long targetTypeID) { }

	// RVA: 0x7086074 Offset: 0x7086074 VA: 0x7086074 Slot: 15
	public bool IsEnumConstType(long enumTypeID, long targetTypeID) { }

	// RVA: 0x7086130 Offset: 0x7086130 VA: 0x7086130 Slot: 16
	public bool IsTypeAccept(long hostTypeID, long targetTypeID) { }

	// RVA: 0x708622C Offset: 0x708622C VA: 0x708622C Slot: 17
	public UGCComponentProp GetComponentProp(long propID) { }

	// RVA: 0x70862F8 Offset: 0x70862F8 VA: 0x70862F8 Slot: 18
	public List<UGCComponentProp> GetComponentProps(long cmpTypeID) { }

	// RVA: 0x70863C4 Offset: 0x70863C4 VA: 0x70863C4 Slot: 19
	public ECmpPropAccessType GetPropAccessType(long propID) { }

	// RVA: 0x70865C4 Offset: 0x70865C4 VA: 0x70865C4 Slot: 20
	public long GetPropType(long propID) { }

	// RVA: 0x70866A4 Offset: 0x70866A4 VA: 0x70866A4 Slot: 21
	public long GetPropOwnerComponentID(long propID) { }

	// RVA: 0x708678C Offset: 0x708678C VA: 0x708678C Slot: 22
	public long ConvertSyncID2PropID(int syncID) { }

	// RVA: 0x7086890 Offset: 0x7086890 VA: 0x7086890 Slot: 23
	public bool IsReadOnly(long propID) { }

	// RVA: 0x7086964 Offset: 0x7086964 VA: 0x7086964 Slot: 24
	public bool IsObservable(long propID) { }

	// RVA: 0x70864EC Offset: 0x70864EC VA: 0x70864EC
	public static bool IsTRSPropID(long propID) { }

	// RVA: 0x7086A38 Offset: 0x7086A38 VA: 0x7086A38
	public static bool IsTRSVector3PropID(long propID) { }

	// RVA: 0x7086CF0 Offset: 0x7086CF0 VA: 0x7086CF0
	public static bool IsTRSVector3PropID_NotOnlyServer(long propID) { }

	// RVA: 0x7086D64 Offset: 0x7086D64 VA: 0x7086D64
	public static bool IsTRSVector3PropID_OnlyServer(long propID) { }

	// RVA: 0x7086BA0 Offset: 0x7086BA0 VA: 0x7086BA0
	public static bool IsTRSQuaternionPropID(long propID) { }

	// RVA: 0x7086DD4 Offset: 0x7086DD4 VA: 0x7086DD4
	public static bool IsTRSQuaternionPropID_NotOnlyServer(long propID) { }

	// RVA: 0x7086E38 Offset: 0x7086E38 VA: 0x7086E38
	public static bool IsTRSQuaternionPropID_OnlyServer(long propID) { }

	// RVA: 0x7086E9C Offset: 0x7086E9C VA: 0x7086E9C Slot: 27
	public bool IsEntityType(long typeID) { }

	// RVA: 0x7086F24 Offset: 0x7086F24 VA: 0x7086F24 Slot: 28
	public UGCComponentProp GetComPropByName(long componentType, string propName) { }

	// RVA: 0x70870F8 Offset: 0x70870F8 VA: 0x70870F8 Slot: 29
	public long GetComPropIDByName(long componentType, string propName) { }

	// RVA: 0x7087188 Offset: 0x7087188 VA: 0x7087188
	public void .ctor() { }

	// RVA: 0x7087190 Offset: 0x7087190 VA: 0x7087190
	private static void .cctor() { }
}
