// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EAnnouncement // TypeDefIndex: 8192
{

	// Methods

	// RVA: 0x3BA9764 Offset: 0x3BA9764 VA: 0x3BA9764
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum NavigationType // TypeDefIndex: 8184
{

	// Fields
	public int value__; // 0x0
	public const EAnnouncement.NavigationType NavigationType_NONE = 0;
	public const EAnnouncement.NavigationType NavigationType_PROFILE = 1;
	public const EAnnouncement.NavigationType NavigationType_GROUP = 2;
	public const EAnnouncement.NavigationType NavigationType_MALL = 3;
	public const EAnnouncement.NavigationType NavigationType_VAULT = 4;
	public const EAnnouncement.NavigationType NavigationType_CLAN = 5;
	public const EAnnouncement.NavigationType NavigationType_RECHARGE = 6;
	public const EAnnouncement.NavigationType NavigationType_ACTIVITY = 7;
	public const EAnnouncement.NavigationType NavigationType_FRIENDS = 8;
	public const EAnnouncement.NavigationType NavigationType_LOADOUTS = 9;
	public const EAnnouncement.NavigationType NavigationType_SETTING = 10;
	public const EAnnouncement.NavigationType NavigationType_TUTORIAL = 11;
	public const EAnnouncement.NavigationType NavigationType_MONTHCARD = 12;
	public const EAnnouncement.NavigationType NavigationType_AVATARPROFILE = 13;
	public const EAnnouncement.NavigationType NavigationType_ELITEPASS_MAIN = 114;
	public const EAnnouncement.NavigationType NavigationType_ELITEPASS_CHALLENGE = 214;
	public const EAnnouncement.NavigationType NavigationType_GACHA = 15;
	public const EAnnouncement.NavigationType NavigationType_INGAME_DROP = 23;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BroadcastSwitchType // TypeDefIndex: 8185
{

	// Fields
	public int value__; // 0x0
	public const EAnnouncement.BroadcastSwitchType BroadcastSwitchType_NONE = 0;
	public const EAnnouncement.BroadcastSwitchType BroadcastSwitchType_MAIN = 1;
	public const EAnnouncement.BroadcastSwitchType BroadcastSwitchType_SILENCE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Platform // TypeDefIndex: 8186
{

	// Fields
	public int value__; // 0x0
	public const EAnnouncement.Platform Platform_GENERAL = 0;
	public const EAnnouncement.Platform Platform_IOS = 1;
	public const EAnnouncement.Platform Platform_GOOGLEPLAY = 2;
	public const EAnnouncement.Platform Platform_HUAWEI = 3;
	public const EAnnouncement.Platform Platform_XIAOMI = 4;
	public const EAnnouncement.Platform Platform_TRIAL = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Os // TypeDefIndex: 8187
{

	// Fields
	public int value__; // 0x0
	public const EAnnouncement.Os Os_DEFAULT = 0;
	public const EAnnouncement.Os Os_IOS = 1;
	public const EAnnouncement.Os Os_ANDROID = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AndroidChannel // TypeDefIndex: 8188
{

	// Fields
	public int value__; // 0x0
	public const EAnnouncement.AndroidChannel AndroidChannel_DEFAULT = 0;
	public const EAnnouncement.AndroidChannel AndroidChannel_GOOGLEPLAY = 1;
	public const EAnnouncement.AndroidChannel AndroidChannel_HUAWEI = 2;
	public const EAnnouncement.AndroidChannel AndroidChannel_XIAOMI = 3;
	public const EAnnouncement.AndroidChannel AndroidChannel_TRIAL = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PhoneQuality // TypeDefIndex: 8189
{

	// Fields
	public int value__; // 0x0
	public const EAnnouncement.PhoneQuality PhoneQuality_DEFAULT = 0;
	public const EAnnouncement.PhoneQuality PhoneQuality_WHITELIST = 1;
	public const EAnnouncement.PhoneQuality PhoneQuality_HIGH = 2;
	public const EAnnouncement.PhoneQuality PhoneQuality_MID = 3;
	public const EAnnouncement.PhoneQuality PhoneQuality_LOW = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AboutMax // TypeDefIndex: 8190
{

	// Fields
	public int value__; // 0x0
	public const EAnnouncement.AboutMax AboutMax_ALL = 0;
	public const EAnnouncement.AboutMax AboutMax_NOTMAX = 1;
	public const EAnnouncement.AboutMax AboutMax_MAX = 2;
	public const EAnnouncement.AboutMax AboutMax_FFI = 3;
	public const EAnnouncement.AboutMax AboutMax_HPE = 4;
	public const EAnnouncement.AboutMax AboutMax_FFVN = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum UserType // TypeDefIndex: 8191
{

	// Fields
	public int value__; // 0x0
	public const EAnnouncement.UserType UserType_DEFAULT = 0;
	public const EAnnouncement.UserType UserType_VETERAN = 1;
}
