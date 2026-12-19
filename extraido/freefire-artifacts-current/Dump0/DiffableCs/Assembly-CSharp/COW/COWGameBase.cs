// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class COWGameBase : BaseGame // TypeDefIndex: 13520
{

	// Methods

	// RVA: 0x5A95284 Offset: 0x5A95284 VA: 0x5A95284
	public static bool IsMatchGame() { }

	// RVA: 0x5A953C8 Offset: 0x5A953C8 VA: 0x5A953C8 Slot: 9
	protected override void OnAwake() { }

	// RVA: 0x5A9554C Offset: 0x5A9554C VA: 0x5A9554C Slot: 14
	protected override void OnDestroy() { }

	// RVA: 0x5A955F4 Offset: 0x5A955F4 VA: 0x5A955F4
	protected void AdJustUMAGarbgeRate() { }

	// RVA: 0x5A9588C Offset: 0x5A9588C VA: 0x5A9588C Slot: 4
	protected override bool GetNeedUseOptEventDispatcher() { }

	// RVA: 0x5A95940 Offset: 0x5A95940 VA: 0x5A95940
	protected void .ctor() { }

	// RVA: 0x5A959C8 Offset: 0x5A959C8 VA: 0x5A959C8
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x5A959D0 Offset: 0x5A959D0 VA: 0x5A959D0
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x5A959D8 Offset: 0x5A959D8 VA: 0x5A959D8
	public bool <>iFixBaseProxy_GetNeedUseOptEventDispatcher() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GameType // TypeDefIndex: 13516
{

	// Fields
	public int value__; // 0x0
	public const COWGameBase.GameType FrontEndGame = 0;
	public const COWGameBase.GameType MultiPlayerGame = 1;
	public const COWGameBase.GameType SinglePlayerGame = 2;
	public const COWGameBase.GameType TutorialGame = 3;
	public const COWGameBase.GameType HotUpdaterGame = 4;
	public const COWGameBase.GameType SceneEdit = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GameSubType // TypeDefIndex: 13517
{

	// Fields
	public int value__; // 0x0
	public const COWGameBase.GameSubType None = 0;
	public const COWGameBase.GameSubType WaitingGame = 1;
	public const COWGameBase.GameSubType BattleGame = 2;
	public const COWGameBase.GameSubType SceneEditGame = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GameModeType // TypeDefIndex: 13518
{

	// Fields
	public int value__; // 0x0
	public const COWGameBase.GameModeType All = 0;
	public const COWGameBase.GameModeType PVP = 1;
	public const COWGameBase.GameModeType PVE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GameMode // TypeDefIndex: 13519
{

	// Fields
	public uint value__; // 0x0
	public const COWGameBase.GameMode GameModeNone = 0;
	public const COWGameBase.GameMode GameModeBattleRoyale = 1;
	public const COWGameBase.GameMode GameModeSpeedRoyale = 2;
	public const COWGameBase.GameMode GameModeFateRoyale = 3;
	public const COWGameBase.GameMode GameModeSpeedRoyaleZombie = 4;
	public const COWGameBase.GameMode GameModeBattleRoyaleZombie = 7;
	public const COWGameBase.GameMode GameModePurge = 12;
	public const COWGameBase.GameMode GameModeSnowMan = 25;
	public const COWGameBase.GameMode GameModeReborn = 13;
	public const COWGameBase.GameMode GameModeCS = 15;
	public const COWGameBase.GameMode GameModeTK = 22;
	public const COWGameBase.GameMode GameModeTDM = 24;
	public const COWGameBase.GameMode GameModeTraining = 23;
	public const COWGameBase.GameMode GameModeWerewolves = 37;
	public const COWGameBase.GameMode GameModeReaper = 30;
	public const COWGameBase.GameMode GameModeGiant = 29;
	public const COWGameBase.GameMode GameModeTutorialBR = 40;
	public const COWGameBase.GameMode GameModeTutorialCS = 41;
	public const COWGameBase.GameMode GameModeHardCoreCS = 52;
	public const COWGameBase.GameMode GameModeSingerB = 56;
	public const COWGameBase.GameMode GameModeInfection = 58;
	public const COWGameBase.GameMode GameModeFootball = 64;
	public const COWGameBase.GameMode GameModeMetropolis = 79;
	public const COWGameBase.GameMode GameModeFPPCS = 82;
	public const COWGameBase.GameMode GameModeSOCIAL = 62;
	public const COWGameBase.GameMode GameModeHippoCrisis = 88;
	public const COWGameBase.GameMode GameModeHippoCrisisTutorial = 89;
}
