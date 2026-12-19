// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ECloudStorage // TypeDefIndex: 7194
{

	// Methods

	// RVA: 0x3A8DE24 Offset: 0x3A8DE24 VA: 0x3A8DE24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ObjectType // TypeDefIndex: 7190
{

	// Fields
	public int value__; // 0x0
	public const ECloudStorage.ObjectType ObjectType_WORKSHOP_EXPORT_SETTINGS = 0;
	public const ECloudStorage.ObjectType ObjectType_WORKSHOP_PROJECT_SETTINGS = 1;
	public const ECloudStorage.ObjectType ObjectType_MATCH_REPLAY = 2;
	public const ECloudStorage.ObjectType ObjectType_WORKSHOP_OPEN_ATTRIBUTES_EXT = 3;
	public const ECloudStorage.ObjectType ObjectType_WORKSHOP_MAP_COVER = 4;
	public const ECloudStorage.ObjectType ObjectType_CUSTOMIZE_RESOURCE = 5;
	public const ECloudStorage.ObjectType ObjectType_WORKSHOP_MAP_SCREENSHOT = 6;
	public const ECloudStorage.ObjectType ObjectType_CLIENT_DEBUGGER_LOG = 7;
	public const ECloudStorage.ObjectType ObjectType_CLIENT_DEBUGGER_REPLAY = 8;
	public const ECloudStorage.ObjectType ObjectType_UGC_AI_ASSISTANT_DATA = 9;
	public const ECloudStorage.ObjectType ObjectType_WORKSHOP_CUSTOMIZE_RESOURCE_SCREENSHOT = 10;
	public const ECloudStorage.ObjectType ObjectType_LIMITED_EVENT_FLAME25B_DATA = 11;
	[Obsolete]
	public const ECloudStorage.ObjectType ObjectType_MATCH_REVIEW = 12;
	public const ECloudStorage.ObjectType ObjectType_PHOTO_WALL = 13;
	public const ECloudStorage.ObjectType ObjectType_WORKSHOP_CREATOR_FEEDBACK_SCREENSHOT = 14;
	public const ECloudStorage.ObjectType ObjectType_WORKSHOP_CREATOR_FEEDBACK_VIDEO = 15;
	public const ECloudStorage.ObjectType ObjectType_WORKSHOP_CREATOR_FEEDBACK_PROJECT_FILE = 16;
	public const ECloudStorage.ObjectType ObjectType_WORKSHOP_CLIENT_EXPORT_SETTINGS = 17;
	public const ECloudStorage.ObjectType ObjectType_LIMITED_EVENT_SASYS_DATA = 18;
	public const ECloudStorage.ObjectType ObjectType_WORKSHOP_LOADING_IMAGE = 19;
	public const ECloudStorage.ObjectType ObjectType_MAX = 99;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TempDataType // TypeDefIndex: 7191
{

	// Fields
	public int value__; // 0x0
	public const ECloudStorage.TempDataType TempDataType_WORKSHOP = 0;
	public const ECloudStorage.TempDataType TempDataType_CUSTOMIZE_RESOURCE = 1;
	public const ECloudStorage.TempDataType TempDataType_MAP_COVER = 2;
	public const ECloudStorage.TempDataType TempDataType_LIMITED_EVENT_DATA = 3;
	public const ECloudStorage.TempDataType TempDataType_PHOTO_WALL = 4;
	public const ECloudStorage.TempDataType TempDataType_LIMITED_EVENT_SASYS_DATA = 5;
	public const ECloudStorage.TempDataType TempDataType_WORKSHOP_LOADING_IMAGE = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ClientDebuggerType // TypeDefIndex: 7192
{

	// Fields
	public int value__; // 0x0
	public const ECloudStorage.ClientDebuggerType ClientDebuggerType_LOG = 0;
	public const ECloudStorage.ClientDebuggerType ClientDebuggerType_REPLAY = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BucketType // TypeDefIndex: 7193
{

	// Fields
	public int value__; // 0x0
	public const ECloudStorage.BucketType BucketType_DEFAULT = 0;
	public const ECloudStorage.BucketType BucketType_NON_REPORT = 1;
	public const ECloudStorage.BucketType BucketType_TOXIC = 2;
	public const ECloudStorage.BucketType BucketType_AI = 3;
}
