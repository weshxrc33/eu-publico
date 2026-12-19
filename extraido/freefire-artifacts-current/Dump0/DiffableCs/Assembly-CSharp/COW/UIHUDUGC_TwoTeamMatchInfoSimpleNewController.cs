// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_TwoTeamMatchInfoSimpleNewController : UIHUDUGC_InternalHudController // TypeDefIndex: 19693
{

	// Fields
	private UIHUDUGC_TwoTeamMatchInfoSimpleNewView m_View; // 0xC8
	private UGCTwoTeamMatchInfoSimpleHudV2RepItem m_ViewData; // 0xD0
	private string m_DefaultAliveSpriteName; // 0xD8
	private string m_DefaultDeadSpriteName; // 0xE0

	// Methods

	// RVA: 0x2CEF068 Offset: 0x2CEF068 VA: 0x2CEF068
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CEF114 Offset: 0x2CEF114 VA: 0x2CEF114 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CEF300 Offset: 0x2CEF300 VA: 0x2CEF300 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2CEF380 Offset: 0x2CEF380 VA: 0x2CEF380 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2CEF7B0 Offset: 0x2CEF7B0 VA: 0x2CEF7B0 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2CEF840 Offset: 0x2CEF840 VA: 0x2CEF840
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2CEF8B0 Offset: 0x2CEF8B0 VA: 0x2CEF8B0
	private void OnLeftScoreChanged(int cur) { }

	// RVA: 0x2CEF950 Offset: 0x2CEF950 VA: 0x2CEF950
	private void OnRightScoreChanged(int cur) { }

	// RVA: 0x2CEF9F0 Offset: 0x2CEF9F0 VA: 0x2CEF9F0
	private void OnLeftAliveCountChanged(int cur) { }

	// RVA: 0x2CEFA90 Offset: 0x2CEFA90 VA: 0x2CEFA90
	private void OnRightAliveCountChanged(int cur) { }

	// RVA: 0x2CEFB30 Offset: 0x2CEFB30 VA: 0x2CEFB30
	private void OnLeftDeadCountChanged(int cur) { }

	// RVA: 0x2CEFBD0 Offset: 0x2CEFBD0 VA: 0x2CEFBD0
	private void OnRightDeadCountChanged(int cur) { }

	// RVA: 0x2CEFC70 Offset: 0x2CEFC70 VA: 0x2CEFC70
	private void OnLeftAliveIconChanged(string cur) { }

	// RVA: 0x2CEFF00 Offset: 0x2CEFF00 VA: 0x2CEFF00
	private void OnRightAliveIconChanged(string cur) { }

	// RVA: 0x2CEFF7C Offset: 0x2CEFF7C VA: 0x2CEFF7C
	private void OnLeftDeadIconChanged(string cur) { }

	// RVA: 0x2CEFFF8 Offset: 0x2CEFFF8 VA: 0x2CEFFF8
	private void OnRightDeadIconChanged(string cur) { }

	// RVA: 0x2CEFCEC Offset: 0x2CEFCEC VA: 0x2CEFCEC
	private void UpdateIcon(UISprite target, string iconResIdOrUUID, string defaultSpriteName) { }

	// RVA: 0x2CF007C Offset: 0x2CF007C VA: 0x2CF007C
	public void .ctor() { }

	// RVA: 0x2CF0084 Offset: 0x2CF0084 VA: 0x2CF0084
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2CF008C Offset: 0x2CF008C VA: 0x2CF008C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2CF0094 Offset: 0x2CF0094 VA: 0x2CF0094
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2CF009C Offset: 0x2CF009C VA: 0x2CF009C
	public void <>iFixBaseProxy_DestroyEntity() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 19692
{

	// Fields
	public UISprite target; // 0x10
	public string defaultSpriteName; // 0x18

	// Methods

	// RVA: 0x2CF0074 Offset: 0x2CF0074 VA: 0x2CF0074
	public void .ctor() { }

	// RVA: 0x2CF00A4 Offset: 0x2CF00A4 VA: 0x2CF00A4
	internal void <UpdateIcon>b__0(UGCResourceUIAtlas atlas, string spriteName) { }
}
