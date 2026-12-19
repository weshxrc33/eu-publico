// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[ExecuteInEditMode]
[DisallowMultipleComponent]
public class LocComponent : MonoBehaviour // TypeDefIndex: 38824
{

	// Fields
	public string StringID; // 0x20
	public FontWeight FontWeight; // 0x28
	[HideInInspector]
	public bool NoArabic; // 0x2C
	[HideInInspector]
	public bool FixArabicInOtherLang; // 0x2D
	[HideInInspector]
	public bool FixArabicNoRegion; // 0x2E
	[HideInInspector]
	public bool UseArabicAlignment; // 0x2F
	[HideInInspector]
	public LocComponent.Alignment ArabicAlignment; // 0x30
	[HideInInspector]
	public bool ClearStringIDAfterDoLoc; // 0x34
	private bool m_AwakeCalled; // 0x35
	private LocComponent.GlyphPreparationState m_GlyphPreparation; // 0x38
	private UILabel m_UILabel; // 0x40

	// Methods

	// RVA: 0x7165648 Offset: 0x7165648 VA: 0x7165648
	private bool PreparedGlyphConfigurationMatches(LocComponent.GlyphPreparationState state) { }

	// RVA: 0x7165900 Offset: 0x7165900 VA: 0x7165900
	private static void RestoreGlyphPreparationDefaults(UILabel label, LocComponent.GlyphPreparationState state) { }

	// RVA: 0x7165930 Offset: 0x7165930 VA: 0x7165930
	public void InitializeForAsyncGlyphPreparation() { }

	// RVA: 0x71659F8 Offset: 0x71659F8 VA: 0x71659F8
	private void PrepareGlyphConfiguration(LocComponent.GlyphPreparationState state) { }

	// RVA: 0x7165D88 Offset: 0x7165D88 VA: 0x7165D88
	private void Awake() { }

	// RVA: 0x7165ECC Offset: 0x7165ECC VA: 0x7165ECC
	private void FindTarget() { }

	// RVA: 0x7165ED0 Offset: 0x7165ED0 VA: 0x7165ED0
	private void Process() { }

	// RVA: 0x7165CD0 Offset: 0x7165CD0 VA: 0x7165CD0
	public UILabel GetTargetUILabel() { }

	// RVA: 0x7165ED4 Offset: 0x7165ED4 VA: 0x7165ED4
	private void FindTargetUILabel() { }

	// RVA: 0x7166028 Offset: 0x7166028 VA: 0x7166028
	private void ProcessUILabel() { }

	// RVA: 0x7166400 Offset: 0x7166400 VA: 0x7166400
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Alignment // TypeDefIndex: 38821
{

	// Fields
	public int value__; // 0x0
	public const LocComponent.Alignment Automatic = 0;
	public const LocComponent.Alignment Left = 1;
	public const LocComponent.Alignment Center = 2;
	public const LocComponent.Alignment Right = 3;
	public const LocComponent.Alignment Justified = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class GlyphPreparationState // TypeDefIndex: 38822
{

	// Fields
	public bool Prepared; // 0x10
	public bool HasDefaults; // 0x11
	public bool OriginalNeedShape; // 0x12
	public int OriginalShapeLang; // 0x14
	public NGUIText.Alignment OriginalAlignment; // 0x18
	public LocLang Language; // 0x1C
	public LocLang FontLanguage; // 0x20
	public FontWeight FontWeight; // 0x24
	public Font Font; // 0x28
	public bool NoArabic; // 0x30
	public bool FixArabicInOtherLang; // 0x31
	public bool FixArabicNoRegion; // 0x32
	public bool UseArabicAlignment; // 0x33
	public bool FixArabicNameFlag; // 0x34
	public LocComponent.Alignment ArabicAlignment; // 0x38

	// Methods

	// RVA: 0x71659F0 Offset: 0x71659F0 VA: 0x71659F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 38823
{

	// Fields
	public UILabel label; // 0x10
	public LocComponent.GlyphPreparationState state; // 0x18
	public LocComponent <>4__this; // 0x20

	// Methods

	// RVA: 0x7165CC8 Offset: 0x7165CC8 VA: 0x7165CC8
	public void .ctor() { }

	// RVA: 0x7166410 Offset: 0x7166410 VA: 0x7166410
	internal void <PrepareGlyphConfiguration>b__0() { }
}
