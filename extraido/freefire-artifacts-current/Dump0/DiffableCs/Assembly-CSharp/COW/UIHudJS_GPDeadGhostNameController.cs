// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudJS_GPDeadGhostNameController : UIHudNameBaseController // TypeDefIndex: 17231
{

	// Fields
	private UIHudJS_GPDeadGhostNameView m_View; // 0x108
	private LevelObjectJSGhost m_Ghost; // 0x110

	// Properties
	public LevelObjectJSGhost BoundGhost { get; }

	// Methods

	// RVA: 0x215311C Offset: 0x215311C VA: 0x215311C
	public static ResourceID GetResourceID() { }

	// RVA: 0x21531D0 Offset: 0x21531D0 VA: 0x21531D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2153378 Offset: 0x2153378 VA: 0x2153378
	public void BindGhost(LevelObjectJSGhost ghost) { }

	// RVA: 0x2153730 Offset: 0x2153730 VA: 0x2153730
	public void UnBindGhost() { }

	// RVA: 0x21537AC Offset: 0x21537AC VA: 0x21537AC
	public LevelObjectJSGhost get_BoundGhost() { }

	// RVA: 0x215380C Offset: 0x215380C VA: 0x215380C Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x2153868 Offset: 0x2153868 VA: 0x2153868 Slot: 63
	protected override bool NeedShowOutScreenAllow() { }

	// RVA: 0x21538C4 Offset: 0x21538C4 VA: 0x21538C4 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x21539DC Offset: 0x21539DC VA: 0x21539DC
	private void CachedTransformHideOffscreen() { }

	// RVA: 0x2153A60 Offset: 0x2153A60 VA: 0x2153A60 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x2153B70 Offset: 0x2153B70 VA: 0x2153B70
	public static bool ShouldBindGhost(LevelObjectJSGhost ghost) { }

	// RVA: 0x2153948 Offset: 0x2153948 VA: 0x2153948
	public static bool ShouldShowHud(LevelObjectJSGhost ghost) { }

	// RVA: 0x2153404 Offset: 0x2153404 VA: 0x2153404
	private void RefreshTeamIndex() { }

	// RVA: 0x2153E1C Offset: 0x2153E1C VA: 0x2153E1C
	public void .ctor() { }

	// RVA: 0x2153E24 Offset: 0x2153E24 VA: 0x2153E24
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2153E2C Offset: 0x2153E2C VA: 0x2153E2C
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x2153E34 Offset: 0x2153E34 VA: 0x2153E34
	public bool <>iFixBaseProxy_NeedShowOutScreenAllow() { }

	// RVA: 0x2153E3C Offset: 0x2153E3C VA: 0x2153E3C
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x2153E44 Offset: 0x2153E44 VA: 0x2153E44
	public Vector3 <>iFixBaseProxy_TargetPosition() { }
}
