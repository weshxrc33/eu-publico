// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EWeaponPower // TypeDefIndex: 2462
{

	// Methods

	// RVA: 0x23175E0 Offset: 0x23175E0 VA: 0x23175E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2460
{

	// Fields
	public int value__; // 0x0
	public const EWeaponPower.Proto Proto_NONE = 0;
	public const EWeaponPower.Proto Proto_WEAPON_POWER_UPDATE_NTF = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2461
{

	// Fields
	public int value__; // 0x0
	public const EWeaponPower.ErrCode ErrCode_SUSS = 0;
}
