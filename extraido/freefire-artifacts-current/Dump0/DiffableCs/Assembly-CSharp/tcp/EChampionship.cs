// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EChampionship // TypeDefIndex: 1614
{

	// Methods

	// RVA: 0x2200D9C Offset: 0x2200D9C VA: 0x2200D9C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1612
{

	// Fields
	public int value__; // 0x0
	public const EChampionship.Proto Proto_NONE = 0;
	public const EChampionship.Proto Proto_REQUEST_JOIN_NTF = 1;
	public const EChampionship.Proto Proto_CONFIRM_ADD_NTF = 2;
	public const EChampionship.Proto Proto_REMOVE_MEMBER_NTF = 3;
	public const EChampionship.Proto Proto_INVITE_NTF = 4;
	public const EChampionship.Proto Proto_APPROVE_INVITATION_NTF = 5;
	public const EChampionship.Proto Proto_DISMISS_NTF = 6;
	public const EChampionship.Proto Proto_MATCH_END_NTF = 7;
	public const EChampionship.Proto Proto_FAKE_SUBMIT_NTF = 8;
	public const EChampionship.Proto Proto_DECLINE_INVITATION_NTF = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1613
{

	// Fields
	public int value__; // 0x0
	public const EChampionship.ErrCode ErrCode_SUSS = 0;
}
