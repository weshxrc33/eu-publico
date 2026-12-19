// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UIHeroicMarkHistoryItemCtrl : MonoBehaviour // TypeDefIndex: 21041
{

	// Fields
	public UILabel IconLabel; // 0x20
	public UISprite IconBg; // 0x28
	public UISprite SIcon; // 0x30
	public UILabel Desc; // 0x38
	public UILabel HistoryDate; // 0x40
	[Tooltip("Keep the small emblem artwork when refreshing this prefab item.")]
	public bool UseSmallIcon; // 0x48
	[Tooltip("Hide the tier caption on the compact history cards.")]
	public bool HideDescription; // 0x49
	[Tooltip("Optional loop effect anchor. Leave empty to disable the loop.")]
	public Transform LoopRoot; // 0x50
	[Tooltip("UI-authored scale for the loop effect on this icon.")]
	[Min(0.001)]
	public float LoopEffectScale; // 0x58
	[Tooltip("Use the LoopRoot position and scale authored in the UI prefab.")]
	public bool UseLoopRootTransform; // 0x5C
	private GameObject m_LoopEffect; // 0x60
	private bool m_LoopIsBR; // 0x68
	private int m_LoopTier; // 0x6C
	private static readonly string[] TierNameKeys; // 0x0
	private static readonly string[] RuleKeys; // 0x8
	private static readonly object[] MarkIconNames; // 0x10
	private static readonly Color LockedIconColor; // 0x18

	// Properties
	public static string Empty { get; }

	// Methods

	// RVA: 0x339B7AC Offset: 0x339B7AC VA: 0x339B7AC
	public void SetHistoryData(bool isBR, int tier, long count, bool known, bool locked, Nullable<double> seasonStartTime, bool history, bool smallIcon = false, bool preserveLayout = false, bool showLoopWithoutCount = false) { }

	// RVA: 0x339C0F4 Offset: 0x339C0F4 VA: 0x339C0F4
	private void RefreshLoopEffect(bool isBR, int tier, bool show) { }

	// RVA: 0x339C5AC Offset: 0x339C5AC VA: 0x339C5AC
	private void ClearLoopEffect() { }

	// RVA: 0x339C3A4 Offset: 0x339C3A4 VA: 0x339C3A4
	public static string GetTierName(int tier) { }

	// RVA: 0x339C49C Offset: 0x339C49C VA: 0x339C49C
	public static string GetEmptyHeroicEmblemName() { }

	// RVA: 0x339C62C Offset: 0x339C62C VA: 0x339C62C
	public static string get_Empty() { }

	// RVA: 0x339C6D0 Offset: 0x339C6D0 VA: 0x339C6D0
	public static string Rule(int tier) { }

	// RVA: 0x339C7C8 Offset: 0x339C7C8 VA: 0x339C7C8
	public static string FormatSeasonPeriod(Nullable<double> startTime, Nullable<double> endTime) { }

	// RVA: 0x339C9A4 Offset: 0x339C9A4 VA: 0x339C9A4
	public static Rect GetHistoryMarkArea(Rect panel, int markCount, bool hasSecondRank) { }

	// RVA: 0x339CA78 Offset: 0x339CA78 VA: 0x339CA78
	public static float GetHistoryMarkSlotX(Rect area, int markCount, int index) { }

	// RVA: 0x339CB40 Offset: 0x339CB40 VA: 0x339CB40
	public static float GetHistoryMarkScale(Rect area, int markCount, float cellWidth) { }

	// RVA: 0x339BB74 Offset: 0x339BB74 VA: 0x339BB74
	public static void SetHistoryIcon(UISprite icon, UISprite modeIcon, bool isBR, int tier, bool locked, bool smallIcon = false, bool preserveLayout = false) { }

	// RVA: 0x339CC24 Offset: 0x339CC24 VA: 0x339CC24
	public void .ctor() { }

	// RVA: 0x339CC40 Offset: 0x339CC40 VA: 0x339CC40
	private static void .cctor() { }
}
