// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EChampionship // TypeDefIndex: 6849
{

	// Methods

	// RVA: 0x3A88164 Offset: 0x3A88164 VA: 0x3A88164
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MemberType // TypeDefIndex: 6845
{

	// Fields
	public int value__; // 0x0
	public const EChampionship.MemberType MemberType_NONE = 0;
	public const EChampionship.MemberType MemberType_NORMAL_MEMBER = 1;
	public const EChampionship.MemberType MemberType_CAPTAIN = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TeamUserChangeType // TypeDefIndex: 6846
{

	// Fields
	public int value__; // 0x0
	public const EChampionship.TeamUserChangeType TeamUserChangeType_NONE = 0;
	public const EChampionship.TeamUserChangeType TeamUserChangeType_REQUEST = 1;
	public const EChampionship.TeamUserChangeType TeamUserChangeType_APPROVE_APPLICATION = 2;
	public const EChampionship.TeamUserChangeType TeamUserChangeType_INVITE = 3;
	public const EChampionship.TeamUserChangeType TeamUserChangeType_APPROVE_INVITATION = 4;
	public const EChampionship.TeamUserChangeType TeamUserChangeType_REMOVE = 5;
	public const EChampionship.TeamUserChangeType TeamUserChangeType_QUIT = 6;
	public const EChampionship.TeamUserChangeType TeamUserChangeType_AUTO_QUIT = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ChampionshipPhase // TypeDefIndex: 6847
{

	// Fields
	public int value__; // 0x0
	public const EChampionship.ChampionshipPhase ChampionshipPhase_NONE = 0;
	public const EChampionship.ChampionshipPhase ChampionshipPhase_TRIAL = 1;
	public const EChampionship.ChampionshipPhase ChampionshipPhase_FINAL = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TeamScaleType // TypeDefIndex: 6848
{

	// Fields
	public int value__; // 0x0
	public const EChampionship.TeamScaleType TeamScaleType_NONE = 0;
	public const EChampionship.TeamScaleType TeamScaleType_SOLO = 1;
	public const EChampionship.TeamScaleType TeamScaleType_TRIO = 2;
	public const EChampionship.TeamScaleType TeamScaleType_QUINTET = 3;
}
