// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EMatchmaking // TypeDefIndex: 6557
{

	// Methods

	// RVA: 0x3985ACC Offset: 0x3985ACC VA: 0x3985ACC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ChangeMatchInfoEvent // TypeDefIndex: 6555
{

	// Fields
	public int value__; // 0x0
	public const EMatchmaking.ChangeMatchInfoEvent ChangeMatchInfoEvent_NONE = 0;
	public const EMatchmaking.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSELOADOUTS = 1;
	public const EMatchmaking.ChangeMatchInfoEvent ChangeMatchInfoEvent_EQUIPSKILLS = 2;
	public const EMatchmaking.ChangeMatchInfoEvent ChangeMatchInfoEvent_SELECTPET = 3;
	public const EMatchmaking.ChangeMatchInfoEvent ChangeMatchInfoEvent_SELECTPETSKILL = 4;
	public const EMatchmaking.ChangeMatchInfoEvent ChangeMatchInfoEvent_SELECTPROFILE = 5;
	public const EMatchmaking.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSELOADOUTV2 = 6;
	public const EMatchmaking.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHANGECREDITSCORE = 7;
	public const EMatchmaking.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSETITLE = 8;
	public const EMatchmaking.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECLOTHES = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BehaviorLogReason // TypeDefIndex: 6556
{

	// Fields
	public int value__; // 0x0
	public const EMatchmaking.BehaviorLogReason BehaviorLogReason_NONE = 0;
	public const EMatchmaking.BehaviorLogReason BehaviorLogReason_WHITELIST = 1;
	public const EMatchmaking.BehaviorLogReason BehaviorLogReason_SAMPLING = 2;
}
