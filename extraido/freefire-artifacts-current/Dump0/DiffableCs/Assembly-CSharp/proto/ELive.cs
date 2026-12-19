// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ELive // TypeDefIndex: 6841
{

	// Methods

	// RVA: 0x3A88154 Offset: 0x3A88154 VA: 0x3A88154
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum FollowerType // TypeDefIndex: 6839
{

	// Fields
	public int value__; // 0x0
	public const ELive.FollowerType FollowerType_NONE = 0;
	public const ELive.FollowerType FollowerType_YES = 1;
	public const ELive.FollowerType FollowerType_NO = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VideoType // TypeDefIndex: 6840
{

	// Fields
	public int value__; // 0x0
	public const ELive.VideoType VideoType_NONE = 0;
	public const ELive.VideoType VideoType_HOTEST = 1;
	public const ELive.VideoType VideoType_LIVE_NOW = 2;
	public const ELive.VideoType VideoType_EXPLORE = 3;
	public const ELive.VideoType VideoType_TUTORIAL = 4;
	public const ELive.VideoType VideoType_ALL = 100;
	public const ELive.VideoType VideoType_NEWEST = 101;
	public const ELive.VideoType VideoType_POPULAR = 102;
	public const ELive.VideoType VideoType_OTHER = 103;
}
