// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ERankingTask // TypeDefIndex: 7200
{

	// Methods

	// RVA: 0x3A8DE2C Offset: 0x3A8DE2C VA: 0x3A8DE2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PreConditionType // TypeDefIndex: 7195
{

	// Fields
	public int value__; // 0x0
	public const ERankingTask.PreConditionType PreConditionType_NONE = 0;
	public const ERankingTask.PreConditionType PreConditionType_DAMAGE = 1;
	public const ERankingTask.PreConditionType PreConditionType_KILLS = 2;
	public const ERankingTask.PreConditionType PreConditionType_ASSIST_AND_KILLS = 3;
	public const ERankingTask.PreConditionType PreConditionType_SURVIVAL_TIME = 4;
	public const ERankingTask.PreConditionType PreConditionType_MAP = 5;
	public const ERankingTask.PreConditionType PreConditionType_RANKING_PERCENTILE = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ConditionType // TypeDefIndex: 7196
{

	// Fields
	public int value__; // 0x0
	public const ERankingTask.ConditionType ConditionType_NONE = 0;
	public const ERankingTask.ConditionType ConditionType_SURVIVAL_TIME = 1;
	public const ERankingTask.ConditionType ConditionType_FINISH_ROUNDS_TIMES = 2;
	public const ERankingTask.ConditionType ConditionType_DAMAGE = 3;
	public const ERankingTask.ConditionType ConditionType_ASSIST_AND_KILLS = 4;
	public const ERankingTask.ConditionType ConditionType_KILLS = 5;
	public const ERankingTask.ConditionType ConditionType_RP_PROTECT = 6;
	public const ERankingTask.ConditionType ConditionType_BR_SHOP_COST = 7;
	public const ERankingTask.ConditionType ConditionType_CS_SHOP_COST = 8;
	public const ERankingTask.ConditionType ConditionType_MOVING_DISTANCE = 9;
	public const ERankingTask.ConditionType ConditionType_HEAL = 10;
	public const ERankingTask.ConditionType ConditionType_USE_GRENADE = 11;
	public const ERankingTask.ConditionType ConditionType_WINS = 12;
	public const ERankingTask.ConditionType ConditionType_POSITIVE_PLAY = 13;
	public const ERankingTask.ConditionType ConditionType_RANKING_PERCENTILE_TIMES = 14;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum State // TypeDefIndex: 7197
{

	// Fields
	public int value__; // 0x0
	public const ERankingTask.State State_RECEIVED = 0;
	public const ERankingTask.State State_FINISHED = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Type // TypeDefIndex: 7198
{

	// Fields
	public int value__; // 0x0
	public const ERankingTask.Type Type_DAILY = 0;
	public const ERankingTask.Type Type_SPECIAL = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SpecialTaskEvent // TypeDefIndex: 7199
{

	// Fields
	public int value__; // 0x0
	public const ERankingTask.SpecialTaskEvent Event_TRIGGER = 0;
	public const ERankingTask.SpecialTaskEvent Event_FINISH = 1;
}
