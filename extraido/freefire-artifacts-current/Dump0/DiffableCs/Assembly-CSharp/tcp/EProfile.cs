// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EProfile // TypeDefIndex: 2067
{

	// Methods

	// RVA: 0x220BDBC Offset: 0x220BDBC VA: 0x220BDBC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2065
{

	// Fields
	public int value__; // 0x0
	public const EProfile.Proto Proto_NONE = 0;
	public const EProfile.Proto Proto_NEW_PROFILE_NTF = 1;
	public const EProfile.Proto Proto_NEW_SKILL_NTF = 2;
	public const EProfile.Proto Proto_PROFILE_CHANGE_NTF = 3;
	public const EProfile.Proto Proto_AWARD_GAME_LINK_NTF = 5;
	public const EProfile.Proto Proto_PROFICIENCY_CHANGE_NTF = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2066
{

	// Fields
	public int value__; // 0x0
	public const EProfile.ErrCode ErrCode_SUSS = 0;
}
