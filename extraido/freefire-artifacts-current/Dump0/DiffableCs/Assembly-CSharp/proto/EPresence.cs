// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EPresence // TypeDefIndex: 6539
{

	// Methods

	// RVA: 0x3985AAC Offset: 0x3985AAC VA: 0x3985AAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AccountPresence // TypeDefIndex: 6535
{

	// Fields
	public int value__; // 0x0
	public const EPresence.AccountPresence AccountPresence_NONE = 0;
	public const EPresence.AccountPresence AccountPresence_ONLINE = 1;
	public const EPresence.AccountPresence AccountPresence_INGROUP = 2;
	public const EPresence.AccountPresence AccountPresence_INGAME = 3;
	public const EPresence.AccountPresence AccountPresence_INROOM = 4;
	public const EPresence.AccountPresence AccountPresence_INTRAINING = 5;
	public const EPresence.AccountPresence AccountPresence_INSOCIALAREA = 6;
	public const EPresence.AccountPresence AccountPresence_INMATCHMAKING = 7;
	public const EPresence.AccountPresence AccountPresence_INSPECTATING = 8;
	public const EPresence.AccountPresence AccountPresence_INGAMEMASTER = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AccountSocialStatus // TypeDefIndex: 6536
{

	// Fields
	public int value__; // 0x0
	public const EPresence.AccountSocialStatus AccountSocialStatus_NONE = 0;
	public const EPresence.AccountSocialStatus AccountSocialStatus_OPEN_TO_GROUP = 1;
	public const EPresence.AccountSocialStatus AccountSocialStatus_DO_NOT_DISTURB = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SocialPresence // TypeDefIndex: 6537
{

	// Fields
	public int value__; // 0x0
	public const EPresence.SocialPresence AccountSocialPresence_NONE = 0;
	public const EPresence.SocialPresence AccountSocialPresence_INTRAININGISLAND = 1;
	public const EPresence.SocialPresence AccountSocialPresence_INSOCIALISLAND = 2;
	public const EPresence.SocialPresence AccountSocialPresence_INSOCIALHALL = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AccountCraftLandEditStatus // TypeDefIndex: 6538
{

	// Fields
	public int value__; // 0x0
	public const EPresence.AccountCraftLandEditStatus AccountCraftLandEditStatus_NONE = 0;
	public const EPresence.AccountCraftLandEditStatus AccountCraftLandEditStatus_EDITING = 1;
}
