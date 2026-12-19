// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityContentAnnouncementController : UIActivityContentController // TypeDefIndex: 15311
{

	// Fields
	private UIActivityContentAnnouncementView m_View; // 0xB0
	private UIActivityContentAnnouncementController.Data m_SelectInfo; // 0xB8
	private CommunityWebsiteData m_websiteData; // 0xC0

	// Methods

	// RVA: 0x19311C4 Offset: 0x19311C4 VA: 0x19311C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1931268 Offset: 0x1931268 VA: 0x1931268 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1931930 Offset: 0x1931930 VA: 0x1931930 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x193198C Offset: 0x193198C VA: 0x193198C Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x1931EA4 Offset: 0x1931EA4 VA: 0x1931EA4
	private void OnOperate() { }

	// RVA: 0x1931FBC Offset: 0x1931FBC VA: 0x1931FBC
	private void OpenCommunityWebsite(bool facebook = false, bool offical = false) { }

	// RVA: 0x19315DC Offset: 0x19315DC VA: 0x19315DC
	private CommunityWebsiteData GetCommunityWebsiteData() { }

	// RVA: 0x19321D0 Offset: 0x19321D0 VA: 0x19321D0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19322E0 Offset: 0x19322E0 VA: 0x19322E0
	private void <OnUIInit>b__5_0() { }

	[CompilerGenerated]
	// RVA: 0x19322EC Offset: 0x19322EC VA: 0x19322EC
	private void <OnUIInit>b__5_1() { }

	// RVA: 0x19322F8 Offset: 0x19322F8 VA: 0x19322F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1932300 Offset: 0x1932300 VA: 0x1932300
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1932308 Offset: 0x1932308 VA: 0x1932308
	public void <>iFixBaseProxy_SetData(object P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 15309
{

	// Fields
	public string introduction; // 0x10
	public uint goPos; // 0x18
	public string subGoPos; // 0x20
	public bool prefersExternal; // 0x28
	public string image_url; // 0x30
	public uint NetworkTextureEndTime; // 0x38

	// Methods

	// RVA: 0x1931E14 Offset: 0x1931E14 VA: 0x1931E14
	public void .ctor(string introduction, uint goPos, string subGoPos, bool prefersExternal, string image_url, uint networkTextureEndTime) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 15310
{

	// Fields
	public ActivityGroupDesc groupDesc; // 0x10

	// Methods

	// RVA: 0x1931E0C Offset: 0x1931E0C VA: 0x1931E0C
	public void .ctor() { }

	// RVA: 0x19323C0 Offset: 0x19323C0 VA: 0x19323C0
	internal bool <SetData>b__0(AdvertDesc e) { }
}
