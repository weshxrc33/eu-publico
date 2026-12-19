// Dll : Assembly-CSharp.dll
// Namespace: message
[ProtoContract]
public class LEFBKCKAHIG // TypeDefIndex: 2604
{

	// Methods

	// RVA: 0x241E5BC Offset: 0x241E5BC VA: 0x241E5BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class HPDEDMJKFKC : CSVBaseData, IGetId // TypeDefIndex: 2600
{

	// Fields
	[ProtoMember(1)]
	public LEFBKCKAHIG.FBICKHGDLIC FBICKHGDLIC; // 0x10
	[ProtoMember(2)]
	public LEFBKCKAHIG.PKMGPOLLDOM BCLBLKBPEOO; // 0x14
	[ProtoMember(3)]
	public uint GPNBPDDBPFE; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string MICPPKMBBBP; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string LFAIGJFKKLN; // 0x28

	// Methods

	// RVA: 0x241E5C4 Offset: 0x241E5C4 VA: 0x241E5C4 Slot: 14
	public uint GetId() { }

	// RVA: 0x241E5CC Offset: 0x241E5CC VA: 0x241E5CC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x241E5D4 Offset: 0x241E5D4 VA: 0x241E5D4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x241E5DC Offset: 0x241E5DC VA: 0x241E5DC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x241E650 Offset: 0x241E650 VA: 0x241E650 Slot: 4
	public override void ParseData(long KPOPBJOJPNH, int JDAPHEGDHMJ, string[] KMAMJAHLPND, string[] DNJCBDACOCH) { }

	// RVA: 0x241E8F8 Offset: 0x241E8F8 VA: 0x241E8F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class HLHONDPDBIB // TypeDefIndex: 2601
{

	// Fields
	[ProtoMember(1)]
	public LEFBKCKAHIG.FBICKHGDLIC FBICKHGDLIC; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string NHELICKJIAD; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string ILDBOMMKFKA; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string FEKIBBIFFBG; // 0x28
	[ProtoMember(5)]
	public uint NMINLIKHJMM; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string JPJLGIIKMHE; // 0x38
	[ProtoMember(7)]
	public List<string> IDKCIMOHBML; // 0x40

	// Methods

	// RVA: 0x241E990 Offset: 0x241E990 VA: 0x241E990
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum FBICKHGDLIC // TypeDefIndex: 2602
{

	// Fields
	public int value__; // 0x0
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Unknown = 0;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Reserved_MaxValue = 100000000;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Map_InsufficientSpawnPoints = 100000001;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Map_InsufficientTargetPoints = 100000002;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Map_InsufficientMustModeItems = 100000003;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Map_CostExceedLimit = 100000004;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Map_ObjectExceedLimit = 100000005;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Map_InsufficientAllTeamSpawnPointsNum = 100000006;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Map_InsufficientSingleTeamSpawnPoints = 100000007;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Map_InsufficientSingleTeamSpawnPointsNum = 100000008;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Map_RuntimeDataTooLager = 100000009;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_MissingReference = 100200001;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_TypeMismatch = 100200002;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_VariableOutOfScope = 100200003;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_ExceedLimit = 100200004;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_ReturnOutOfScope = 100200005;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_ReturnWithoutValueOutOfScope = 100200006;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_ReturnWithValueOutOfScope = 100200007;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_InvalidEvent = 100200008;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_ForbbidenEmptySlot = 100200009;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_EntityPropertyObsolete = 100200010;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_EntityTypeObsolete = 100200011;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_EventObsolete = 100200012;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_FuncObsolete = 100200013;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_EnumObsolete = 100200014;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_CLAPIInGSGraph = 100200015;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_GSAPIInCLGraph = 100200016;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_IncorrectAttachEntity = 100200017;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Graph_InlegalProperty = 100200018;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Hud_InterfaceExceedLimit = 100300001;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Hud_ControlExceedLimit = 100300002;
	public const LEFBKCKAHIG.FBICKHGDLIC ErrorCode_Attribute_ValidName = 100400001;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PKMGPOLLDOM // TypeDefIndex: 2603
{

	// Fields
	public int value__; // 0x0
	public const LEFBKCKAHIG.PKMGPOLLDOM ErrorSeverity_None = 0;
	public const LEFBKCKAHIG.PKMGPOLLDOM ErrorSeverity_Panic = 1;
	public const LEFBKCKAHIG.PKMGPOLLDOM ErrorSeverity_Error = 2;
	public const LEFBKCKAHIG.PKMGPOLLDOM ErrorSeverity_Warning = 3;
}
