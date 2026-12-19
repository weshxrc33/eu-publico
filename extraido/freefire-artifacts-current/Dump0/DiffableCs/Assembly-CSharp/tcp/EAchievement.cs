// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EAchievement // TypeDefIndex: 1568
{

	// Methods

	// RVA: 0x22005F0 Offset: 0x22005F0 VA: 0x22005F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1566
{

	// Fields
	public int value__; // 0x0
	public const EAchievement.Proto Proto_NONE = 0;
	public const EAchievement.Proto Proto_WEAPON_EXP_UPDATE_NTF = 1;
	public const EAchievement.Proto Proto_ACHIEVEMENT_UPDATE_NTF = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1567
{

	// Fields
	public int value__; // 0x0
	public const EAchievement.ErrCode ErrCode_SUSS = 0;
}
