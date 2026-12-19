// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SparkPetManager // TypeDefIndex: 15936
{

	// Fields
	public const uint SparkPetOptionalReDefId = 603;
	public static HashSet<uint> AsyncLoadSparkPetTickets; // 0x0

	// Methods

	// RVA: 0x1B50954 Offset: 0x1B50954 VA: 0x1B50954
	public static UISparkPetAvatar CreateUISparkPetAvatar() { }

	// RVA: 0x1B50A78 Offset: 0x1B50A78 VA: 0x1B50A78
	public static uint CreateSparkPetAvatar(uint sparkPetID = 0, uint stageID = 0, Action<uint, UISparkPetAvatar, uint> sparkPetAvatarCreatedCallback, ESparkAvatarType eSparkAvatarType = 0, ESparkAvatarOrigin eSparkAvatarOrigin = 0, uint[] appearanceItemIds, EFriend.SparkState sparkState = 1, bool showBeSummonedAnim = false, bool skipSelfDyeAutoApply = false, uint colorID = 1) { }

	// RVA: 0x1B51448 Offset: 0x1B51448 VA: 0x1B51448
	private static void OnAsyncLoadSparkPetGameObjectFailed(Action<uint, UISparkPetAvatar, uint> sparkPetAvatarCreatedCallback, ESparkAvatarType eSparkAvatarType = 1) { }

	// RVA: 0x1B51600 Offset: 0x1B51600 VA: 0x1B51600
	private static void OnSparkPetGameObjectCreated(uint ticket, GameObject petGo, SparkPetConfig sparkPetConfig, Action<uint, UISparkPetAvatar, uint> sparkPetAvatarCreatedCallback, ESparkAvatarType eSparkAvatarType, ESparkAvatarOrigin eSparkAvatarOrigin, uint[] appearanceItemIds, EFriend.SparkState sparkState = 1, bool showBeSummonedAnim = false, bool skipSelfDyeAutoApply = false, uint colorID = 1) { }

	// RVA: 0x1B51808 Offset: 0x1B51808 VA: 0x1B51808
	public static void SetSelfSparkPetDyeColor(uint colorID) { }

	// RVA: 0x1B51950 Offset: 0x1B51950 VA: 0x1B51950
	public static bool IsSparkPetResABReady() { }

	// RVA: 0x1B514CC Offset: 0x1B514CC VA: 0x1B514CC
	public static bool IsSparkPetMinResABReady(uint sparkPetID = 0, uint stageID = 0) { }

	// RVA: 0x1B519F8 Offset: 0x1B519F8 VA: 0x1B519F8
	public static void CancelAllAsyncLoads() { }

	// RVA: 0x1B51C88 Offset: 0x1B51C88 VA: 0x1B51C88
	public static void CancelAsyncLoad(uint ticket) { }

	// RVA: 0x1B51E9C Offset: 0x1B51E9C VA: 0x1B51E9C
	public void .ctor() { }

	// RVA: 0x1B51EA4 Offset: 0x1B51EA4 VA: 0x1B51EA4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 15935
{

	// Fields
	public uint stageID; // 0x10
	public ESparkAvatarType eSparkAvatarType; // 0x14
	public Action<uint, UISparkPetAvatar, uint> sparkPetAvatarCreatedCallback; // 0x18
	public SparkPetConfig sparkPetConfig; // 0x20
	public ESparkAvatarOrigin eSparkAvatarOrigin; // 0x28
	public uint[] appearanceItemIds; // 0x30
	public EFriend.SparkState sparkState; // 0x38
	public bool showBeSummonedAnim; // 0x3C
	public bool skipSelfDyeAutoApply; // 0x3D
	public uint colorID; // 0x40

	// Methods

	// RVA: 0x1B51440 Offset: 0x1B51440 VA: 0x1B51440
	public void .ctor() { }

	// RVA: 0x1B51F38 Offset: 0x1B51F38 VA: 0x1B51F38
	internal void <CreateSparkPetAvatar>b__0(uint tkt, bool succeeded, Object obj) { }
}
