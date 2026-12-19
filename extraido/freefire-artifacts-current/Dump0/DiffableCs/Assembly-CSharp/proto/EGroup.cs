// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EGroup // TypeDefIndex: 6554
{

	// Methods

	// RVA: 0x3985AC4 Offset: 0x3985AC4 VA: 0x3985AC4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum StatusChangeReason // TypeDefIndex: 6551
{

	// Fields
	public int value__; // 0x0
	public const EGroup.StatusChangeReason StatusChangeReason_NONE = 0;
	public const EGroup.StatusChangeReason StatusChangeReason_STARTMATCH = 1;
	public const EGroup.StatusChangeReason StatusChangeReason_ENDMATCH = 2;
	public const EGroup.StatusChangeReason StatusChangeReason_DROPMATCH = 3;
	public const EGroup.StatusChangeReason StatusChangeReason_MATCHMAKINGTIMEOUT = 4;
	public const EGroup.StatusChangeReason StatusChangeReason_JOINROOM = 5;
	public const EGroup.StatusChangeReason StatusChangeReason_EMULATOR = 6;
	public const EGroup.StatusChangeReason StatusChangeReason_UPDATEINGAMEITEMS = 7;
	public const EGroup.StatusChangeReason StatusChangeReason_LEAVEROOM = 8;
	public const EGroup.StatusChangeReason StatusChangeReason_ROOMMATCHMAKINGTIMEOUT = 9;
	public const EGroup.StatusChangeReason StatusChangeReason_ROOMMATCHMAKINGFAILED = 10;
	public const EGroup.StatusChangeReason StatusChangeReason_STARTSPECTATE = 11;
	public const EGroup.StatusChangeReason StatusChangeReason_ENDSPECTATE = 12;
	public const EGroup.StatusChangeReason StatusChangeReason_START_GAMEMASTER = 13;
	public const EGroup.StatusChangeReason StatusChangeReason_END_GAMEMASTER = 14;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ChangeMatchInfoEvent // TypeDefIndex: 6552
{

	// Fields
	public int value__; // 0x0
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_NONE = 0;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_ENDMATCH = 1;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSELOADOUTS = 2;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEPVEWEAPON = 3;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEEMOTE = 4;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_ANTIADDICTIONBAN = 5;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECLOTHES = 6;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_ACCOUNTHACKERTAG = 7;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_EQUIPSKILLS = 8;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_SELECTPET = 9;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_UPGRADEPET = 10;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_RENAMEPET = 11;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_SELECTPETSKIN = 12;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_SELECTPETSKILL = 13;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_SELECTPROFILE = 14;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSESLOTS = 15;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSESHOWS = 16;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEBANNER = 17;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEPIN = 18;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEHEADPIC = 19;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEGAMEBAGSHOW = 20;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSERANDOMSLOTS = 21;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_UPGRADEPVETALENTS = 22;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_ROOMCARD = 23;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSELEADERBOARDTITLE = 24;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHANGEEVOGUNSKINPROPERTY = 25;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSETITLE = 26;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_WORKSHOPTOKEN = 27;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHANGECREDITSCORE = 28;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_INGAMEITEMCHANGE = 29;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONACTIONS = 30;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEQUICKMSG = 31;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONSKILLSKINS = 32;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSELOADOUTV2 = 33;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_UPDATEOCCUPATION = 34;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONFINALSHOTS = 35;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEWEAPONSKINCUSTOMS = 36;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_SEVENTHBDISTRIBUTOR = 37;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_SEVENTHBDISCOUNTWEAPONID = 38;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_BOOYAHDAY24BDIMENSIONTITLE = 39;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_GLOOWORLD = 40;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_SUBMITMATCHSTATS = 41;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_WORKSHOPVIP = 42;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONLOADINGCARD = 43;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONSUPEREMOTE = 44;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHANGEAFKPUNISHENDTIME = 45;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHANGEHIPPOEQUIP = 46;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_PermanentWeaponSkins = 47;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_EIGHTHB = 48;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHANGEBADGE = 49;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_RANDOMSKINS = 50;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_SF50BCAREERINFO = 51;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHAMPIONSHIPINFO = 52;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHAMPIONSHIPMEMBERCHANGE = 53;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_FLAME25BLOADINGCARDINFO = 54;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONFINISHMOVE = 55;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_UPDATECOLLECTIONCUSTOMS = 56;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_UPDATEPRESETS = 57;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_ACCOUNTEMULATORTAG = 58;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_SASYSLOADINGCARDINFO = 59;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_UPDATELWHONORINFO = 60;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_JSSYSINFO = 61;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONMVPINFOBOARD = 62;
	public const EGroup.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONMVPHEADSIGN = 63;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum InviteResponse // TypeDefIndex: 6553
{

	// Fields
	public int value__; // 0x0
	public const EGroup.InviteResponse InviteResponse_None = 0;
	public const EGroup.InviteResponse InviteResponse_Accept = 1;
	public const EGroup.InviteResponse InviteResponse_Refuse = 2;
}
