// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EStore // TypeDefIndex: 2235
{

	// Methods

	// RVA: 0x220E4A0 Offset: 0x220E4A0 VA: 0x220E4A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2233
{

	// Fields
	public int value__; // 0x0
	public const EStore.Proto Proto_NONE = 0;
	public const EStore.Proto Proto_IAP_PURCHASE_DONE = 1;
	public const EStore.Proto Proto_PBW_PURCHASE_DONE = 2;
	public const EStore.Proto Proto_IAP_INFO_CHANGE = 3;
	public const EStore.Proto Proto_PBW_INFO_PAY_LEVEL = 4;
	public const EStore.Proto Proto_RECEIVE_GIFT = 5;
	public const EStore.Proto Proto_MYSTERYSHOP_TASK_UPDATE = 6;
	public const EStore.Proto Proto_NEWBIE_TOPUP_PURCHASE_DONE = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2234
{

	// Fields
	public int value__; // 0x0
	public const EStore.ErrCode ErrCode_SUSS = 0;
}
