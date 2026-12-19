// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTimelineEditorDefine // TypeDefIndex: 33143
{

	// Fields
	public const float PerUnitWidth = 100;
	public const int PROPID_LOCAL_POSITION = -97005;
	public const int PROPID_LOCAL_ROTATION = -97007;
	public const int PROPID_LOCAL_SCALE = -97008;
	public const int TIMELINE_TIME_ID = 1;
	public const int TIMELINE_DURATION_ID = 2;
	public static Color INCREASE_TIME_COLOR; // 0x0
	public static Color DECREASE_TIME_COLOR; // 0x10
	public static Color SIDE_BAR_SELECTED_COLOR; // 0x20

	// Methods

	// RVA: 0x5899B84 Offset: 0x5899B84 VA: 0x5899B84
	public void .ctor() { }

	// RVA: 0x5899B8C Offset: 0x5899B8C VA: 0x5899B8C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ClipLoopType // TypeDefIndex: 33139
{

	// Fields
	public int value__; // 0x0
	public const UGCTimelineEditorDefine.ClipLoopType None = 0;
	public const UGCTimelineEditorDefine.ClipLoopType Once = 1;
	public const UGCTimelineEditorDefine.ClipLoopType Hold = 2;
	public const UGCTimelineEditorDefine.ClipLoopType Loop = 3;
	public const UGCTimelineEditorDefine.ClipLoopType LoopForever = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAvatarType // TypeDefIndex: 33140
{

	// Fields
	public int value__; // 0x0
	public const UGCTimelineEditorDefine.EAvatarType Female = 1;
	public const UGCTimelineEditorDefine.EAvatarType Male = 2;
	public const UGCTimelineEditorDefine.EAvatarType Pet = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RelationType // TypeDefIndex: 33141
{

	// Fields
	public int value__; // 0x0
	public const UGCTimelineEditorDefine.RelationType MainTrack = 1;
	public const UGCTimelineEditorDefine.RelationType ChildTrack = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum KeyFrameType // TypeDefIndex: 33142
{

	// Fields
	public int value__; // 0x0
	public const UGCTimelineEditorDefine.KeyFrameType Key = 1;
	public const UGCTimelineEditorDefine.KeyFrameType Clip = 2;
}
