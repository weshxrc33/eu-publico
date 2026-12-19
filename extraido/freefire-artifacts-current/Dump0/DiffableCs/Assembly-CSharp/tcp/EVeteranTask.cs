// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EVeteranTask // TypeDefIndex: 1607
{

	// Methods

	// RVA: 0x2200C10 Offset: 0x2200C10 VA: 0x2200C10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1605
{

	// Fields
	public int value__; // 0x0
	public const EVeteranTask.Proto Proto_NONE = 0;
	public const EVeteranTask.Proto Proto_UPDATE_NTF = 1;
	public const EVeteranTask.Proto Proto_FIRST_GAME_NTF = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1606
{

	// Fields
	public int value__; // 0x0
	public const EVeteranTask.ErrCode ErrCode_SUSS = 0;
}
