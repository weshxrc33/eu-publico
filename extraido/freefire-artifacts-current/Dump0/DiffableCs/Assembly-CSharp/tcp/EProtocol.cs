// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EProtocol // TypeDefIndex: 2242
{

	// Methods

	// RVA: 0x220E60C Offset: 0x220E60C VA: 0x220E60C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2240
{

	// Fields
	public int value__; // 0x0
	public const EProtocol.Proto Proto_NONE = 0;
	public const EProtocol.Proto INIT = 1;
	public const EProtocol.Proto HEARTBEAT = 2;
	public const EProtocol.Proto MATCHMAKING = 3;
	public const EProtocol.Proto STATS = 4;
	public const EProtocol.Proto GROUP = 5;
	public const EProtocol.Proto FRIEND = 6;
	public const EProtocol.Proto MAIL = 7;
	public const EProtocol.Proto INVENTORY = 8;
	public const EProtocol.Proto BACKPACK = 9;
	public const EProtocol.Proto ACTIVITY = 10;
	public const EProtocol.Proto ACCOUNT = 11;
	public const EProtocol.Proto CLAN = 12;
	public const EProtocol.Proto PROFILE = 13;
	public const EProtocol.Proto ROOM = 14;
	public const EProtocol.Proto PRESENCE = 15;
	public const EProtocol.Proto ELITEPASS = 16;
	public const EProtocol.Proto RECONNECTION = 17;
	public const EProtocol.Proto CHANNEL = 18;
	public const EProtocol.Proto STORE = 19;
	public const EProtocol.Proto PET = 21;
	public const EProtocol.Proto MANUAL = 22;
	public const EProtocol.Proto CHAMPIONSHIP = 23;
	public const EProtocol.Proto ANTIADDICTION = 24;
	public const EProtocol.Proto FRESH = 25;
	public const EProtocol.Proto LINKAGE = 26;
	public const EProtocol.Proto ATTENDANCE = 27;
	public const EProtocol.Proto LIMITEDEVENT = 28;
	public const EProtocol.Proto FFANTI = 29;
	public const EProtocol.Proto CHAT = 30;
	public const EProtocol.Proto CUP = 31;
	public const EProtocol.Proto VIPCARD = 32;
	public const EProtocol.Proto CREDITSCORE = 34;
	public const EProtocol.Proto GAMESERVERMANAGER = 35;
	public const EProtocol.Proto MINIGAME = 36;
	public const EProtocol.Proto WORKSHOP = 37;
	public const EProtocol.Proto CUSTOMEVENT = 38;
	public const EProtocol.Proto ACHIEVEMENT = 39;
	public const EProtocol.Proto GIN = 40;
	public const EProtocol.Proto WEAPONPOWER = 41;
	public const EProtocol.Proto CSRANKINGMATCH = 42;
	public const EProtocol.Proto BRRANKINGMATCH = 43;
	public const EProtocol.Proto OCCUPATION = 44;
	public const EProtocol.Proto MODESTATS = 45;
	public const EProtocol.Proto HIPPOINVENTORY = 46;
	public const EProtocol.Proto PRIME = 47;
	public const EProtocol.Proto TEAMTOPUP = 48;
	public const EProtocol.Proto RELAYMART = 49;
	public const EProtocol.Proto REMATCH = 50;
	public const EProtocol.Proto GOOGLE_PLAY = 51;
	public const EProtocol.Proto LBS = 52;
	public const EProtocol.Proto SHAREDGACHA = 53;
	public const EProtocol.Proto ESPORTS = 54;
	public const EProtocol.Proto SOCIALHALL = 55;
	public const EProtocol.Proto GAMEMASTER = 56;
	public const EProtocol.Proto INITRANDOMMIN = 101;
	public const EProtocol.Proto INITRANDOMMAX = 150;
	public const EProtocol.Proto HEARTBEATRANDOMMIN = 151;
	public const EProtocol.Proto HEARTBEATRANDOMMAX = 255;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ProtoSize // TypeDefIndex: 2241
{

	// Fields
	public int value__; // 0x0
	public const EProtocol.ProtoSize ProtoSize_NONE = 0;
	public const EProtocol.ProtoSize MAXPACKETSIZE = 20480;
	public const EProtocol.ProtoSize MAXMTPPACKETSIZE = 10240;
	public const EProtocol.ProtoSize MAXUGCDEBUGPACKETSIZE = 2621440;
}
