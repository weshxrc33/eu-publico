// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EMiniGame // TypeDefIndex: 6981
{

	// Methods

	// RVA: 0x3A89784 Offset: 0x3A89784 VA: 0x3A89784
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MiniGame // TypeDefIndex: 6970
{

	// Fields
	public int value__; // 0x0
	public const EMiniGame.MiniGame MiniGame_NONE = 0;
	public const EMiniGame.MiniGame MiniGame_BOOYAH_CHESS = 1;
	public const EMiniGame.MiniGame MiniGame_MONOPOLY = 2;
	public const EMiniGame.MiniGame MiniGame_BOOYAHGO = 3;
	public const EMiniGame.MiniGame MiniGame_WinterFestStrategy = 4;
	public const EMiniGame.MiniGame MiniGame_FFWSMANAGER = 5;
	public const EMiniGame.MiniGame MiniGame_RAMPAGE4B = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum HexagonStatus // TypeDefIndex: 6971
{

	// Fields
	public int value__; // 0x0
	public const EMiniGame.HexagonStatus HexagonStatus_NONE = 0;
	public const EMiniGame.HexagonStatus HexagonStatus_PLAYER = 1;
	public const EMiniGame.HexagonStatus HexagonStatus_ENEMY = 2;
	public const EMiniGame.HexagonStatus HexagonStatus_CHEST = 3;
	public const EMiniGame.HexagonStatus HexagonStatus_BOOYAH = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GameStatus // TypeDefIndex: 6972
{

	// Fields
	public int value__; // 0x0
	public const EMiniGame.GameStatus GameStatus_NONE = 0;
	public const EMiniGame.GameStatus GameStatus_INGAME = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MonopolyNodeType // TypeDefIndex: 6973
{

	// Fields
	public int value__; // 0x0
	public const EMiniGame.MonopolyNodeType MonopolyNodeType_NONE = 0;
	public const EMiniGame.MonopolyNodeType MonopolyNodeType_BOX = 1;
	public const EMiniGame.MonopolyNodeType MonopolyNodeType_DICE = 2;
	public const EMiniGame.MonopolyNodeType MonopolyNodeType_FORWWARD = 3;
	public const EMiniGame.MonopolyNodeType MonopolyNodeType_BACKWARD = 4;
	public const EMiniGame.MonopolyNodeType MonopolyNodeType_BUFF = 5;
	public const EMiniGame.MonopolyNodeType MonopolyNodeType_TOKEN = 6;
	public const EMiniGame.MonopolyNodeType MonopolyNodeType_EVENT = 7;
	public const EMiniGame.MonopolyNodeType MonopolyNodeType_START = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MonopolyEventResultType // TypeDefIndex: 6974
{

	// Fields
	public int value__; // 0x0
	public const EMiniGame.MonopolyEventResultType MonopolyEventResultType_NONE = 0;
	public const EMiniGame.MonopolyEventResultType MonopolyEventResultType_TOKEN = 1;
	public const EMiniGame.MonopolyEventResultType MonopolyEventResultType_ACTIVITY = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MonopolyPlayerStatus // TypeDefIndex: 6975
{

	// Fields
	public int value__; // 0x0
	public const EMiniGame.MonopolyPlayerStatus MonopolyPlayerStatus_NONE = 0;
	public const EMiniGame.MonopolyPlayerStatus MonopolyPlayerStatus_WAITINGEVENT = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BooyahgoNodeType // TypeDefIndex: 6976
{

	// Fields
	public int value__; // 0x0
	public const EMiniGame.BooyahgoNodeType BooyahgoNodeType_NONE = 0;
	public const EMiniGame.BooyahgoNodeType BooyahgoNodeType_BOX = 1;
	public const EMiniGame.BooyahgoNodeType BooyahgoNodeType_DICE = 2;
	public const EMiniGame.BooyahgoNodeType BooyahgoNodeType_FORWARD = 3;
	public const EMiniGame.BooyahgoNodeType BooyahgoNodeType_TRAP = 4;
	public const EMiniGame.BooyahgoNodeType BooyahgoNodeType_BUFF = 5;
	public const EMiniGame.BooyahgoNodeType BooyahgoNodeType_TOKEN = 6;
	public const EMiniGame.BooyahgoNodeType BooyahgoNodeType_START = 7;
	public const EMiniGame.BooyahgoNodeType BooyahgoNodeType_SKULLKING = 8;
	public const EMiniGame.BooyahgoNodeType BooyahgoNodeType_END = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BuildingType // TypeDefIndex: 6977
{

	// Fields
	public int value__; // 0x0
	public const EMiniGame.BuildingType BuildingType_NONE = 0;
	public const EMiniGame.BuildingType BuildingType_ALLOY = 1;
	public const EMiniGame.BuildingType BuildingType_BATTERY = 2;
	public const EMiniGame.BuildingType BuildingType_CRYSTAL = 3;
	public const EMiniGame.BuildingType BuildingType_PLASTIC = 4;
	public const EMiniGame.BuildingType BuildingType_MAIN = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum FFWS03ManagerStageType // TypeDefIndex: 6978
{

	// Fields
	public int value__; // 0x0
	public const EMiniGame.FFWS03ManagerStageType FFWS03ManagerStageType_NONE = 0;
	public const EMiniGame.FFWS03ManagerStageType FFWS03ManagerStageType_HIGHEST_LEVEL_COUNT = 1;
	public const EMiniGame.FFWS03ManagerStageType FFWS03ManagerStageType_MATCH_SCORE = 2;
	public const EMiniGame.FFWS03ManagerStageType FFWS03ManagerStageType_TEAM_KILL_COUNT = 3;
	public const EMiniGame.FFWS03ManagerStageType FFWS03ManagerStageType_BOOYAH_COUNT = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum FFWS03ManagerMatchID // TypeDefIndex: 6979
{

	// Fields
	public int value__; // 0x0
	public const EMiniGame.FFWS03ManagerMatchID FFWS03ManagerMatchID_NONE = 0;
	public const EMiniGame.FFWS03ManagerMatchID FFWS03ManagerMatchID_AUDITION = 1;
	public const EMiniGame.FFWS03ManagerMatchID FFWS03ManagerMatchID_QUALIFIER = 2;
	public const EMiniGame.FFWS03ManagerMatchID FFWS03ManagerMatchID_UNLIMITED = 3;
	public const EMiniGame.FFWS03ManagerMatchID FFWS03ManagerMatchID_FINAL = 4;
	public const EMiniGame.FFWS03ManagerMatchID FFWS03ManagerMatchID_TEAM_TRAINING = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum FFWS03ManagerMatchType // TypeDefIndex: 6980
{

	// Fields
	public int value__; // 0x0
	public const EMiniGame.FFWS03ManagerMatchType FFWS03ManagerMatchType_NONE = 0;
	public const EMiniGame.FFWS03ManagerMatchType FFWS03ManagerMatchType_SWORD = 1;
	public const EMiniGame.FFWS03ManagerMatchType FFWS03ManagerMatchType_POLICY = 2;
}
