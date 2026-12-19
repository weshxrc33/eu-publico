// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AtlasIconCDNResource : BaseIconCDNResource // TypeDefIndex: 24579
{

	// Fields
	public GameObject AtlasGO; // 0xA0
	public UIAtlas AtlasCom; // 0xA8
	public string SpriteName; // 0xB0
	public Object NeedAddAtlasGo; // 0xB8
	protected ObjectPool<AtlasIconCDNResource> OwnedPool; // 0xC0
	private bool m_NotifyDownloadFailure; // 0xC8
	[CompilerGenerated]
	private ulong <RegistrationVersion>k__BackingField; // 0xD0

	// Properties
	internal ulong RegistrationVersion { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4458790 Offset: 0x4458790 VA: 0x4458790
	internal ulong get_RegistrationVersion() { }

	[CompilerGenerated]
	// RVA: 0x4458798 Offset: 0x4458798 VA: 0x4458798
	private void set_RegistrationVersion(ulong value) { }

	// RVA: 0x44587A0 Offset: 0x44587A0 VA: 0x44587A0 Slot: 7
	public override void OnAllocated() { }

	// RVA: 0x4458BE0 Offset: 0x4458BE0 VA: 0x4458BE0 Slot: 11
	public override void OnAlphaStateSet(bool value) { }

	// RVA: 0x4458DE4 Offset: 0x4458DE4 VA: 0x4458DE4 Slot: 8
	public override void OnCollected() { }

	// RVA: 0x4458EF4 Offset: 0x4458EF4 VA: 0x4458EF4 Slot: 10
	public override void ReturnToPool() { }

	// RVA: 0x4459094 Offset: 0x4459094 VA: 0x4459094 Slot: 18
	protected override void OnTextureDownloadFailed() { }

	// RVA: 0x44593DC Offset: 0x44593DC VA: 0x44593DC Slot: 19
	protected override void OnTextureLoaded() { }

	// RVA: 0x44597F8 Offset: 0x44597F8 VA: 0x44597F8
	public void RegisterInsGoAtlasDownload(ResourceID resID, ObjectPool<AtlasIconCDNResource> objectPool, Action<bool> onTextureDownloadedCallback, bool notifyFailure = false) { }

	// RVA: 0x445A788 Offset: 0x445A788 VA: 0x445A788 Slot: 15
	protected override void OnNormalTextureInfoDownloadFailed(CDNDownloadFailedInfo info) { }

	// RVA: 0x445AA44 Offset: 0x445AA44 VA: 0x445AA44 Slot: 16
	protected override void OnAlphaTextureInfoDownloadFailed(CDNDownloadFailedInfo info) { }

	// RVA: 0x445AD00 Offset: 0x445AD00 VA: 0x445AD00
	public void .ctor() { }

	// RVA: 0x445AD30 Offset: 0x445AD30 VA: 0x445AD30
	public void <>iFixBaseProxy_OnAllocated() { }

	// RVA: 0x445AD94 Offset: 0x445AD94 VA: 0x445AD94
	public void <>iFixBaseProxy_OnAlphaStateSet(bool P0) { }

	// RVA: 0x445AE4C Offset: 0x445AE4C VA: 0x445AE4C
	public void <>iFixBaseProxy_OnCollected() { }

	// RVA: 0x445AE54 Offset: 0x445AE54 VA: 0x445AE54
	public void <>iFixBaseProxy_ReturnToPool() { }

	// RVA: 0x445AE58 Offset: 0x445AE58 VA: 0x445AE58
	public void <>iFixBaseProxy_OnTextureDownloadFailed() { }

	// RVA: 0x445AF00 Offset: 0x445AF00 VA: 0x445AF00
	public void <>iFixBaseProxy_OnTextureLoaded() { }

	// RVA: 0x445AFA8 Offset: 0x445AFA8 VA: 0x445AFA8
	public void <>iFixBaseProxy_OnNormalTextureInfoDownloadFailed(CDNDownloadFailedInfo P0) { }

	// RVA: 0x445AFAC Offset: 0x445AFAC VA: 0x445AFAC
	public void <>iFixBaseProxy_OnAlphaTextureInfoDownloadFailed(CDNDownloadFailedInfo P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 24578
{

	// Fields
	public AtlasIconCDNResource <>4__this; // 0x10
	public ulong registrationVersion; // 0x18

	// Methods

	// RVA: 0x4459E44 Offset: 0x4459E44 VA: 0x4459E44
	public void .ctor() { }

	// RVA: 0x445AFB0 Offset: 0x445AFB0 VA: 0x445AFB0
	internal void <RegisterInsGoAtlasDownload>b__0(ResultTextureInfo info) { }

	// RVA: 0x445B010 Offset: 0x445B010 VA: 0x445B010
	internal void <RegisterInsGoAtlasDownload>b__1(CDNDownloadFailedInfo info) { }

	// RVA: 0x445B070 Offset: 0x445B070 VA: 0x445B070
	internal void <RegisterInsGoAtlasDownload>b__2(ResultTextureInfo info) { }

	// RVA: 0x445B0D0 Offset: 0x445B0D0 VA: 0x445B0D0
	internal void <RegisterInsGoAtlasDownload>b__3(CDNDownloadFailedInfo info) { }
}
