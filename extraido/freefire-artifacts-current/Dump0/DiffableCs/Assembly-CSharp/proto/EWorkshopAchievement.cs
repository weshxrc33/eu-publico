// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EWorkshopAchievement // TypeDefIndex: 7482
{

	// Methods

	// RVA: 0x3A937CC Offset: 0x3A937CC VA: 0x3A937CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum State // TypeDefIndex: 7479
{

	// Fields
	public int value__; // 0x0
	public const EWorkshopAchievement.State State_UNKNOWN = 0;
	public const EWorkshopAchievement.State State_ENABLED = 1;
	public const EWorkshopAchievement.State State_DISABLED = 2;
	public const EWorkshopAchievement.State State_DELETED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Status // TypeDefIndex: 7480
{

	// Fields
	public int value__; // 0x0
	public const EWorkshopAchievement.Status Status_UNKNOWN = 0;
	public const EWorkshopAchievement.Status Status_OFFLINE = 1;
	public const EWorkshopAchievement.Status Status_PRE_ONLINE = 2;
	public const EWorkshopAchievement.Status Status_ONLINE = 3;
	public const EWorkshopAchievement.Status Status_DELETED = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Result // TypeDefIndex: 7481
{

	// Fields
	public int value__; // 0x0
	public const EWorkshopAchievement.Result Result_UNKNOWN = 0;
	public const EWorkshopAchievement.Result Result_OK = 1;
	public const EWorkshopAchievement.Result Result_INVALID_PARAM = 2;
	public const EWorkshopAchievement.Result Result_NOT_FOUND = 3;
	public const EWorkshopAchievement.Result Result_DISABLED = 4;
	public const EWorkshopAchievement.Result Result_NO_PERMISSION = 5;
	public const EWorkshopAchievement.Result Result_INVALID_MATCH = 6;
	public const EWorkshopAchievement.Result Result_CROSS_AUTHOR_DENIED = 7;
	public const EWorkshopAchievement.Result Result_STALE_UPDATE = 8;
}
