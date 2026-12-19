// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EManual // TypeDefIndex: 1964
{

	// Methods

	// RVA: 0x220A514 Offset: 0x220A514 VA: 0x220A514
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1962
{

	// Fields
	public int value__; // 0x0
	public const EManual.Proto Proto_NONE = 0;
	public const EManual.Proto Proto_WEAPON_REWARD_UPDATE_NTF = 1;
	public const EManual.Proto Proto_MAP_REWARD_UPDATE_NTF = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1963
{

	// Fields
	public int value__; // 0x0
	public const EManual.ErrCode ErrCode_SUSS = 0;
}
