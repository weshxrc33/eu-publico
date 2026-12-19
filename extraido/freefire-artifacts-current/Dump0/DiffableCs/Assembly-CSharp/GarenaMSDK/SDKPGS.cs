// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public class SDKPGS // TypeDefIndex: 39731
{

	// Fields
	private static SDKPGS _I; // 0x0
	private static readonly string kNotSupported; // 0x8

	// Properties
	public virtual bool SupportAchievements { get; }
	public static SDKPGS I { get; }
	public static bool HasInstance { get; }

	// Methods

	// RVA: 0x77891A0 Offset: 0x77891A0 VA: 0x77891A0 Slot: 4
	public virtual bool get_SupportAchievements() { }

	// RVA: 0x778927C Offset: 0x778927C VA: 0x778927C
	public static SDKPGS get_I() { }

	// RVA: 0x778941C Offset: 0x778941C VA: 0x778941C
	public static bool get_HasInstance() { }

	// RVA: 0x7789414 Offset: 0x7789414 VA: 0x7789414
	protected void .ctor() { }

	// RVA: 0x778953C Offset: 0x778953C VA: 0x778953C Slot: 5
	public virtual void OnApplicationQuit() { }

	// RVA: 0x7789618 Offset: 0x7789618 VA: 0x7789618 Slot: 6
	public virtual void ShowAchievements(int requestCode, Action<SDKPGS.ShowAchievementsResult> callback) { }

	// RVA: 0x77897C0 Offset: 0x77897C0 VA: 0x77897C0 Slot: 7
	public virtual void LoadAchievements(bool forceReload, Action<SDKPGS.LoadAchievementsResult> callback) { }

	// RVA: 0x7789968 Offset: 0x7789968 VA: 0x7789968 Slot: 8
	public virtual string UnlockAchievement(string achievementId) { }

	// RVA: 0x7789A9C Offset: 0x7789A9C VA: 0x7789A9C Slot: 9
	public virtual void UnlockAchievementImmediate(string achievementId, Action<SDKPGS.AchievementResult> callback) { }

	// RVA: 0x7789C54 Offset: 0x7789C54 VA: 0x7789C54 Slot: 10
	public virtual string IncrementAchievement(string achievementId, int numSteps) { }

	// RVA: 0x7789D90 Offset: 0x7789D90 VA: 0x7789D90 Slot: 11
	public virtual void IncrementAchievementImmediate(string achievementId, int numSteps, Action<SDKPGS.AchievementResult> callback) { }

	// RVA: 0x7789F58 Offset: 0x7789F58 VA: 0x7789F58 Slot: 12
	public virtual string RevealAchievement(string achievementId) { }

	// RVA: 0x778A08C Offset: 0x778A08C VA: 0x778A08C Slot: 13
	public virtual void RevealAchievementImmediate(string achievementId, Action<SDKPGS.AchievementResult> callback) { }

	// RVA: 0x778A23C Offset: 0x778A23C VA: 0x778A23C Slot: 14
	public virtual string SetAchievementSteps(string achievementId, int numSteps) { }

	// RVA: 0x778A378 Offset: 0x778A378 VA: 0x778A378 Slot: 15
	public virtual void SetAchievementStepsImmediate(string achievementId, int numSteps, Action<SDKPGS.AchievementResult> callback) { }

	// RVA: 0x778A540 Offset: 0x778A540 VA: 0x778A540
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class AchievementType // TypeDefIndex: 39725
{

	// Fields
	public const int Standard = 0;
	public const int Incremental = 1;

	// Methods

	// RVA: 0x778A5C0 Offset: 0x778A5C0 VA: 0x778A5C0
	public static string ToString(int type) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class AchievementState // TypeDefIndex: 39726
{

	// Fields
	public const int Unlocked = 0;
	public const int Revealed = 1;
	public const int Hidden = 2;

	// Methods

	// RVA: 0x778A730 Offset: 0x778A730 VA: 0x778A730
	public static string ToString(int state) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AchievementResult // TypeDefIndex: 39727
{

	// Fields
	public bool success; // 0x10
	public string errorMessage; // 0x18
	public string achievementId; // 0x20
	[Obsolete("Check remarks", true)]
	public bool isUnlocked; // 0x28

	// Methods

	// RVA: 0x7789C4C Offset: 0x7789C4C VA: 0x7789C4C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AchievementInfo // TypeDefIndex: 39728
{

	// Fields
	public string achievementId; // 0x10
	public string name; // 0x18
	public string description; // 0x20
	public int type; // 0x28
	public int state; // 0x2C
	public int currentSteps; // 0x30
	public int totalSteps; // 0x34
	public long xpValue; // 0x38

	// Methods

	// RVA: 0x778A8D4 Offset: 0x778A8D4 VA: 0x778A8D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class LoadAchievementsResult // TypeDefIndex: 39729
{

	// Fields
	public bool success; // 0x10
	public string errorMessage; // 0x18
	public List<SDKPGS.AchievementInfo> achievements; // 0x20
	public bool isStale; // 0x28

	// Methods

	// RVA: 0x7789960 Offset: 0x7789960 VA: 0x7789960
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ShowAchievementsResult // TypeDefIndex: 39730
{

	// Fields
	public bool success; // 0x10
	public string errorMessage; // 0x18

	// Methods

	// RVA: 0x77897B8 Offset: 0x77897B8 VA: 0x77897B8
	public void .ctor() { }
}
