// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ECustomEvent // TypeDefIndex: 6917
{

	// Methods

	// RVA: 0x3A89744 Offset: 0x3A89744 VA: 0x3A89744
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EventState // TypeDefIndex: 6916
{

	// Fields
	public int value__; // 0x0
	public const ECustomEvent.EventState EventState_NONE = 0;
	public const ECustomEvent.EventState EventState_WARMUP = 1;
	public const ECustomEvent.EventState EventState_PROCESS = 2;
	public const ECustomEvent.EventState EventState_SETTLE = 3;
	public const ECustomEvent.EventState EventState_SPAN = 4;
	public const ECustomEvent.EventState EventState_ICON = 5;
}
