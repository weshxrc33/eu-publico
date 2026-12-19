// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EManual // TypeDefIndex: 6844
{

	// Methods

	// RVA: 0x3A8815C Offset: 0x3A8815C VA: 0x3A8815C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum State // TypeDefIndex: 6842
{

	// Fields
	public int value__; // 0x0
	public const EManual.State State_COLLECTING = 0;
	public const EManual.State State_FINISHED = 1;
	public const EManual.State State_AWARDED = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EventType // TypeDefIndex: 6843
{

	// Fields
	public int value__; // 0x0
	public const EManual.EventType EventType_NONE = 0;
	public const EManual.EventType EventType_WEAPON = 1;
	public const EManual.EventType EventType_MAP = 2;
	public const EManual.EventType EventType_SUP = 3;
	public const EManual.EventType EventType_MOV = 4;
	public const EManual.EventType EventType_EVE = 5;
}
