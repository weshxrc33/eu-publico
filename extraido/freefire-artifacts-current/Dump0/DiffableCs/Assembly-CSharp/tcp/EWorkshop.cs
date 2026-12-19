// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EWorkshop // TypeDefIndex: 2467
{

	// Methods

	// RVA: 0x2317730 Offset: 0x2317730 VA: 0x2317730
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2465
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.Proto Proto_NONE = 0;
	public const EWorkshop.Proto Proto_FREE_ROOM_TIMES_CHANGE_NTF = 1;
	public const EWorkshop.Proto Proto_SUBMIT_WORKSHOP_MATCHSTATS_NTF = 2;
	public const EWorkshop.Proto Proto_SLOT_REVIEWING_FINISHED = 3;
	public const EWorkshop.Proto Proto_VIP_UPDATE = 4;
	public const EWorkshop.Proto Proto_RESOURCE_STORE = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2466
{

	// Fields
	public int value__; // 0x0
	public const EWorkshop.ErrCode ErrCode_SUSS = 0;
}
