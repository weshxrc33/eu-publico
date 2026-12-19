// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudDamageDetailComponent : MonoBehaviour // TypeDefIndex: 21314
{

	// Fields
	public UISprite DamageTypeIcon; // 0x20
	public UISprite SpecialDamageIcon; // 0x28
	private Vector2 m_CachedDamageOffset; // 0x30
	private int m_AnchorLeftOffset; // 0x38
	private int m_AnchorRightOffset; // 0x3C
	private ResourceID m_LastShowDamageIcon; // 0x40
	private VisualInstanceHolder m_AsyncIconHolder; // 0x48

	// Methods

	// RVA: 0x34CA424 Offset: 0x34CA424 VA: 0x34CA424
	private void OnEnable() { }

	// RVA: 0x34CA5C0 Offset: 0x34CA5C0 VA: 0x34CA5C0
	private void OnDisable() { }

	// RVA: 0x34CA620 Offset: 0x34CA620 VA: 0x34CA620
	private void RecycleAsyncIconDeferred() { }

	// RVA: 0x34CA7E4 Offset: 0x34CA7E4 VA: 0x34CA7E4
	private void RecycleAsyncIcon() { }

	// RVA: 0x34CA860 Offset: 0x34CA860 VA: 0x34CA860
	public void SetInfo(int weaponDataID) { }

	// RVA: 0x34CAA54 Offset: 0x34CAA54 VA: 0x34CAA54
	public static void ParseDamageIcon(ref string iconName, ref Color iconColor) { }

	// RVA: 0x34CAB98 Offset: 0x34CAB98 VA: 0x34CAB98
	public void SetDamageIcon(string iconName) { }

	// RVA: 0x34CB01C Offset: 0x34CB01C VA: 0x34CB01C
	public void SetDamageIconColor(Color color) { }

	// RVA: 0x34CB13C Offset: 0x34CB13C VA: 0x34CB13C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x34CB1E8 Offset: 0x34CB1E8 VA: 0x34CB1E8
	private void <SetDamageIcon>b__13_0(GameObject instance) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 21313
{

	// Fields
	public VisualInstanceHolder holder; // 0x10

	// Methods

	// RVA: 0x34CA7DC Offset: 0x34CA7DC VA: 0x34CA7DC
	public void .ctor() { }

	// RVA: 0x34CB2D4 Offset: 0x34CB2D4 VA: 0x34CB2D4
	internal void <RecycleAsyncIconDeferred>b__0() { }
}
