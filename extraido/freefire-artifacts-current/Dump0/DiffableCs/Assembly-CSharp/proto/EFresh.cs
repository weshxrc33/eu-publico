// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EFresh // TypeDefIndex: 7205
{

	// Methods

	// RVA: 0x3A8DE34 Offset: 0x3A8DE34 VA: 0x3A8DE34
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GuideMode // TypeDefIndex: 7201
{

	// Fields
	public int value__; // 0x0
	public const EFresh.GuideMode GuideMode_None = 0;
	public const EFresh.GuideMode GuideMode_FORCE = 1;
	public const EFresh.GuideMode GuideMode_CS = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PresetType // TypeDefIndex: 7202
{

	// Fields
	public int value__; // 0x0
	public const EFresh.PresetType PresetType_None = 0;
	public const EFresh.PresetType PresetType_Newbie = 1;
	public const EFresh.PresetType PresetType_Veteran = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LoadoutPublishStatus // TypeDefIndex: 7203
{

	// Fields
	public int value__; // 0x0
	public const EFresh.LoadoutPublishStatus LoadoutPublishStatus_Delete = 0;
	public const EFresh.LoadoutPublishStatus LoadoutPublishStatus_Unreleased = 1;
	public const EFresh.LoadoutPublishStatus LoadoutPublishStatus_Publish = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum KolConfigOperateType // TypeDefIndex: 7204
{

	// Fields
	public int value__; // 0x0
	public const EFresh.KolConfigOperateType KolConfigOperateType_None = 0;
	public const EFresh.KolConfigOperateType KolConfigOperateType_EDIT = 1;
	public const EFresh.KolConfigOperateType KolConfigOperateType_ADD = 2;
	public const EFresh.KolConfigOperateType KolConfigOperateType_DELETE = 3;
}
