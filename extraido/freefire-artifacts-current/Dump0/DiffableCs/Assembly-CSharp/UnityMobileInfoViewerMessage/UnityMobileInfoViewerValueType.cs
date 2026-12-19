// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class UnityMobileInfoViewerValueType // TypeDefIndex: 6380
{

	// Fields
	[ProtoMember(1)]
	public UnityMobileInfoViewerValueType.ValueType typeValue; // 0x10

	// Methods

	// RVA: 0x3982450 Offset: 0x3982450 VA: 0x3982450
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ValueType // TypeDefIndex: 6379
{

	// Fields
	public int value__; // 0x0
	public const UnityMobileInfoViewerValueType.ValueType Void = 0;
	public const UnityMobileInfoViewerValueType.ValueType ValueStart = 1;
	public const UnityMobileInfoViewerValueType.ValueType Bounds = 2;
	public const UnityMobileInfoViewerValueType.ValueType Vector2 = 3;
	public const UnityMobileInfoViewerValueType.ValueType Vector3 = 4;
	public const UnityMobileInfoViewerValueType.ValueType Vector4 = 5;
	public const UnityMobileInfoViewerValueType.ValueType Color = 6;
	public const UnityMobileInfoViewerValueType.ValueType Rect = 7;
	public const UnityMobileInfoViewerValueType.ValueType BoundsInt = 8;
	public const UnityMobileInfoViewerValueType.ValueType RectInt = 9;
	public const UnityMobileInfoViewerValueType.ValueType Vector2Int = 10;
	public const UnityMobileInfoViewerValueType.ValueType Vector3Int = 11;
	public const UnityMobileInfoViewerValueType.ValueType Double = 12;
	public const UnityMobileInfoViewerValueType.ValueType Float = 13;
	public const UnityMobileInfoViewerValueType.ValueType Int = 14;
	public const UnityMobileInfoViewerValueType.ValueType Long = 15;
	public const UnityMobileInfoViewerValueType.ValueType Uint = 16;
	public const UnityMobileInfoViewerValueType.ValueType Ulong = 17;
	public const UnityMobileInfoViewerValueType.ValueType Bool = 18;
	public const UnityMobileInfoViewerValueType.ValueType Quaternion = 19;
	public const UnityMobileInfoViewerValueType.ValueType ValueEnd = 20;
	public const UnityMobileInfoViewerValueType.ValueType String = 21;
	public const UnityMobileInfoViewerValueType.ValueType Dictionary = 22;
	public const UnityMobileInfoViewerValueType.ValueType List = 23;
	public const UnityMobileInfoViewerValueType.ValueType Object = 24;
	public const UnityMobileInfoViewerValueType.ValueType Null = 25;
	public const UnityMobileInfoViewerValueType.ValueType Enum = 26;
	public const UnityMobileInfoViewerValueType.ValueType Unknow = 100;
}
