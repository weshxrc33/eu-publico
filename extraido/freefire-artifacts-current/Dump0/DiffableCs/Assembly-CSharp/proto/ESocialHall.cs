// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ESocialHall // TypeDefIndex: 7452
{

	// Methods

	// RVA: 0x3A9314C Offset: 0x3A9314C VA: 0x3A9314C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EventID // TypeDefIndex: 7449
{

	// Fields
	public int value__; // 0x0
	public const ESocialHall.EventID Event_NONE = 0;
	public const ESocialHall.EventID Event_ARENA = 1;
	public const ESocialHall.EventID Event_DANCE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TitleType // TypeDefIndex: 7450
{

	// Fields
	public int value__; // 0x0
	public const ESocialHall.TitleType TitleType_NONE = 0;
	public const ESocialHall.TitleType TitleType_ARENA = 1;
	public const ESocialHall.TitleType TitleType_DANCE = 2;
	public const ESocialHall.TitleType TitleType_ORIGINAL = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TitleLevel // TypeDefIndex: 7451
{

	// Fields
	public int value__; // 0x0
	public const ESocialHall.TitleLevel TitleLevel_NONE = 0;
	public const ESocialHall.TitleLevel TitleLevel_ONE = 1;
}
