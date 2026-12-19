// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class AdminAbuseSecondConfirmUtility // TypeDefIndex: 15675
{

	// Fields
	public const string PlaceholderText = "excute this command?";
	private const string RewardSpecifiedKey = "T_55_D_ADMINABUSE_CONFIRM1";
	private const string RewardAllKey = "T_55_D_ADMINABUSE_CONFIRM2";
	private const string RewardRandomKey = "T_56_D_ADMINABUSE_CONFIRM2";
	private const string BuffAllKey = "T_55_D_ADMINABUSE_CONFIRM3";
	private const string BombAllKey = "T_55_D_ADMINABUSE_CONFIRM7";
	private const string BountySelfKey = "T_55_D_ADMINABUSE_CONFIRM9";
	private const string PreferenceKeyPrefix = "AdminAbuse.SecondConfirm.v1.";

	// Methods

	// RVA: 0x1A42CA0 Offset: 0x1A42CA0 VA: 0x1A42CA0
	public static bool RequiresGameplayConfirmation(FNOPAFHGCEC context) { }

	// RVA: 0x1A42D28 Offset: 0x1A42D28 VA: 0x1A42D28
	public static AdminAbuseSecondConfirmRequest CreateGameplayRequest(AFDNBPBJHOH manager, FNOPAFHGCEC context, Action<GDCEBPEOFIK> completed) { }

	// RVA: 0x1A43698 Offset: 0x1A43698 VA: 0x1A43698
	private static string ResolveSpecifiedTargetName(FNOPAFHGCEC context) { }

	// RVA: 0x1A43954 Offset: 0x1A43954 VA: 0x1A43954
	public static AdminAbuseSecondConfirmRequest CreateLocalizedRequest(EAdminAbuseSecondConfirmGroup group, string locKey, Func<GDCEBPEOFIK> dispatch, Action<GDCEBPEOFIK> completed) { }

	// RVA: 0x1A43A54 Offset: 0x1A43A54 VA: 0x1A43A54
	public static string ResolveText(AdminAbuseSecondConfirmRequest request) { }

	// RVA: 0x1A43B34 Offset: 0x1A43B34 VA: 0x1A43B34
	public static bool ShouldSkip(EAdminAbuseSecondConfirmGroup group) { }

	// RVA: 0x1A43D44 Offset: 0x1A43D44 VA: 0x1A43D44
	public static void SaveSkipToday(EAdminAbuseSecondConfirmGroup group) { }

	// RVA: 0x1A43E70 Offset: 0x1A43E70 VA: 0x1A43E70
	public static int ResetAllSkipToday() { }

	// RVA: 0x1A43C38 Offset: 0x1A43C38 VA: 0x1A43C38
	public static string GetPreferenceKey(EAdminAbuseSecondConfirmGroup group, ulong userID) { }

	// RVA: 0x1A42AC8 Offset: 0x1A42AC8 VA: 0x1A42AC8
	public static FNOPAFHGCEC CloneContext(FNOPAFHGCEC context) { }

	// RVA: 0x1A440F8 Offset: 0x1A440F8 VA: 0x1A440F8
	private static object ClonePayload(object payload) { }

	// RVA: 0x1A43248 Offset: 0x1A43248 VA: 0x1A43248
	private static string BuildDescription(AFDNBPBJHOH manager, FNOPAFHGCEC context) { }

	// RVA: 0x1A44754 Offset: 0x1A44754 VA: 0x1A44754
	private static string BuildBuffDescription(AFDNBPBJHOH manager, object payload, bool shape) { }

	// RVA: 0x1A44AD8 Offset: 0x1A44AD8 VA: 0x1A44AD8
	internal static string BuildRewardDescription(AFDNBPBJHOH manager, BKLMBMIGMEN param) { }

	// RVA: 0x1A45048 Offset: 0x1A45048 VA: 0x1A45048
	private static string BuildBountyDescription(AFDNBPBJHOH manager, GFLHPPAOCBD param) { }

	// RVA: 0x1A44ED0 Offset: 0x1A44ED0 VA: 0x1A44ED0
	private static string BuildPickupDescription(EDEJFBNBFFB param) { }

	// RVA: 0x1A45584 Offset: 0x1A45584 VA: 0x1A45584
	private static string GetSharedItemName(int itemId) { }

	// RVA: 0x1A4569C Offset: 0x1A4569C VA: 0x1A4569C
	private static string GetInGameItemName(int itemId) { }

	// RVA: 0x1A43844 Offset: 0x1A43844 VA: 0x1A43844
	private static string FormatDuration(int durationSec) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 15674
{

	// Fields
	public FNOPAFHGCEC snapshot; // 0x10

	// Methods

	// RVA: 0x1A43240 Offset: 0x1A43240 VA: 0x1A43240
	public void .ctor() { }

	// RVA: 0x1A457B4 Offset: 0x1A457B4 VA: 0x1A457B4
	internal GDCEBPEOFIK <CreateGameplayRequest>b__0() { }
}
