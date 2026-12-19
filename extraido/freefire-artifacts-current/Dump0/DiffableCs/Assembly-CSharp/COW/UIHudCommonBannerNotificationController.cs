// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCommonBannerNotificationController : UIBaseController, IScheduledNotification // TypeDefIndex: 21240
{

	// Fields
	private UIHudCommonBannerNotificationView m_View; // 0xB0
	private UIHudCommonBannerNotificationViewData m_ViewData; // 0xB8
	private UIHudCommonBannerNotificationShowRefrence m_ShowRefrence; // 0xC0
	private uint m_ResUId; // 0xC8
	private uint m_EffectUId; // 0xCC
	private string m_DefaultIconSprite; // 0xD0
	private Nullable<Color> m_DefaultIconColor; // 0xD8
	private Vector3 m_DefaultContentRootPosition; // 0xEC

	// Methods

	// RVA: 0x3479CAC Offset: 0x3479CAC VA: 0x3479CAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3479D60 Offset: 0x3479D60 VA: 0x3479D60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3479F20 Offset: 0x3479F20 VA: 0x3479F20 Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x347A414 Offset: 0x347A414 VA: 0x347A414 Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x347A7DC Offset: 0x347A7DC VA: 0x347A7DC
	public void .ctor() { }

	// RVA: 0x347A864 Offset: 0x347A864 VA: 0x347A864
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 21238
{

	// Fields
	public UIHudCommonBannerNotificationViewData data; // 0x10
	public UIHudCommonBannerNotificationController <>4__this; // 0x18
	public EntityVisualEffectManager vfxManager; // 0x20

	// Methods

	// RVA: 0x347A7D4 Offset: 0x347A7D4 VA: 0x347A7D4
	public void .ctor() { }

	// RVA: 0x347A86C Offset: 0x347A86C VA: 0x347A86C
	internal void <Play>b__0(uint uniqueID, ResourceID vfxResID, GameObject obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_1 // TypeDefIndex: 21239
{

	// Fields
	public Transform effectMountNode; // 0x10

	// Methods

	// RVA: 0x347B020 Offset: 0x347B020 VA: 0x347B020
	public void .ctor() { }

	// RVA: 0x347B028 Offset: 0x347B028 VA: 0x347B028
	internal void <Play>b__1(uint effectUniqueID, ResourceID effectResID, GameObject effectObj) { }
}
