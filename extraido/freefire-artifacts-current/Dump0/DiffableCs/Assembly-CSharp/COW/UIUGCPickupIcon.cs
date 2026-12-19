// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public sealed class UIUGCPickupIcon : MonoBehaviour // TypeDefIndex: 24603
{

	// Fields
	private UISprite m_Sprite; // 0x20
	private Func<string> m_GetIcon; // 0x28
	private ResourceID m_Fallback; // 0x30
	private bool m_Async; // 0x34
	private bool m_SetSpriteName; // 0x35
	private bool m_Dirty; // 0x36
	private string m_Icon; // 0x38
	private int m_Version; // 0x40
	private uint m_Ticket; // 0x44
	private UGCResourceUIAtlas m_AtlasResource; // 0x48

	// Methods

	// RVA: 0x4466360 Offset: 0x4466360 VA: 0x4466360
	public static void Bind(UISprite sprite, Func<string> getIcon, ResourceID fallback, bool asyncLoad, bool setSpriteName = false) { }

	// RVA: 0x4466B20 Offset: 0x4466B20 VA: 0x4466B20
	public static void Unbind(UISprite sprite) { }

	// RVA: 0x446655C Offset: 0x446655C VA: 0x446655C
	private void Clear() { }

	// RVA: 0x4466D74 Offset: 0x4466D74 VA: 0x4466D74
	private void CancelFallback() { }

	// RVA: 0x4466C4C Offset: 0x4466C4C VA: 0x4466C4C
	private void Invalidate() { }

	// RVA: 0x4466ED8 Offset: 0x4466ED8 VA: 0x4466ED8
	private void OnDisable() { }

	// RVA: 0x4466F44 Offset: 0x4466F44 VA: 0x4466F44
	private void OnEnable() { }

	// RVA: 0x4466FA4 Offset: 0x4466FA4 VA: 0x4466FA4
	private void OnDestroy() { }

	// RVA: 0x4467004 Offset: 0x4467004 VA: 0x4467004
	private void Update() { }

	// RVA: 0x44670A8 Offset: 0x44670A8 VA: 0x44670A8
	private bool IsCurrent(int version, string icon) { }

	// RVA: 0x446667C Offset: 0x446667C VA: 0x446667C
	private void Refresh() { }

	// RVA: 0x446722C Offset: 0x446722C VA: 0x446722C
	private bool Apply(UIAtlas atlas, string spriteName) { }

	// RVA: 0x4467384 Offset: 0x4467384 VA: 0x4467384
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 24601
{

	// Fields
	public UIUGCPickupIcon <>4__this; // 0x10
	public int version; // 0x18
	public string icon; // 0x20

	// Methods

	// RVA: 0x446721C Offset: 0x446721C VA: 0x446721C
	public void .ctor() { }

	// RVA: 0x446738C Offset: 0x446738C VA: 0x446738C
	internal void <Refresh>b__0(UIAtlas atlas, string spriteName) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_1 // TypeDefIndex: 24602
{

	// Fields
	public string spriteName; // 0x10
	public UIUGCPickupIcon.<>c__DisplayClass20_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4467224 Offset: 0x4467224 VA: 0x4467224
	public void .ctor() { }

	// RVA: 0x44673F4 Offset: 0x44673F4 VA: 0x44673F4
	internal void <Refresh>b__1(bool success, UGCResourceUIAtlas resource) { }
}
