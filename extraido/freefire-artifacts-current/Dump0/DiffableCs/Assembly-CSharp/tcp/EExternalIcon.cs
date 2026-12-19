// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EExternalIcon // TypeDefIndex: 2263
{

	// Methods

	// RVA: 0x220E62C Offset: 0x220E62C VA: 0x220E62C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Status // TypeDefIndex: 2261
{

	// Fields
	public int value__; // 0x0
	public const EExternalIcon.Status Status_NONE = 0;
	public const EExternalIcon.Status Status_NOT_IN_USE = 1;
	public const EExternalIcon.Status Status_IN_USE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ShowType // TypeDefIndex: 2262
{

	// Fields
	public int value__; // 0x0
	public const EExternalIcon.ShowType ShowType_NONE = 0;
	public const EExternalIcon.ShowType ShowType_ALL = 1;
	public const EExternalIcon.ShowType ShowType_FRIEND = 2;
}
