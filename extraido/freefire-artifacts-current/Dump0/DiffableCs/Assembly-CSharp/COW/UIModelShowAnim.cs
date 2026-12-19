// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelShowAnim : UIBaseModel // TypeDefIndex: 27162
{

	// Fields
	private List<FullscreenCgDesc> fullscreen_cgs; // 0x20
	private List<FullscreenItemDesc> fullscreen_items; // 0x28

	// Methods

	// RVA: 0x4D13730 Offset: 0x4D13730 VA: 0x4D13730 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D13790 Offset: 0x4D13790 VA: 0x4D13790 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4D13890 Offset: 0x4D13890 VA: 0x4D13890
	public void SetAnimData(CSGetFullscreenCgRes res) { }

	// RVA: 0x4D1390C Offset: 0x4D1390C VA: 0x4D1390C
	public void SetItemAnimData(CSGetFullscreenItemRes res) { }

	// RVA: 0x4D13988 Offset: 0x4D13988 VA: 0x4D13988
	public void ReplaceAnimDataByAB(CSGetFullscreenABTestRes res) { }

	// RVA: 0x4D142F4 Offset: 0x4D142F4 VA: 0x4D142F4
	public int CheckFullScreenItem(uint itemid) { }

	// RVA: 0x4D14450 Offset: 0x4D14450 VA: 0x4D14450
	public List<FullscreenCgDesc> FullScreenAnimByNavType(UINavigationUtil.UINavigationPageType type) { }

	// RVA: 0x4D14660 Offset: 0x4D14660 VA: 0x4D14660
	public FullscreenCgDesc FullScreenAnimByItemAnimID(uint id) { }

	// RVA: 0x4D14788 Offset: 0x4D14788 VA: 0x4D14788
	public bool NeedDownloadFullScreen_TwoPeopleAnim(FullscreenCgDesc desc) { }

	// RVA: 0x4D14CE0 Offset: 0x4D14CE0 VA: 0x4D14CE0
	public DownloadInfoSpecific GetDownloadInfoSpecific(FullscreenCgDesc desc) { }

	// RVA: 0x4D159A8 Offset: 0x4D159A8 VA: 0x4D159A8
	public void .ctor() { }

	// RVA: 0x4D159B0 Offset: 0x4D159B0 VA: 0x4D159B0
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 27161
{

	// Fields
	public FullscreenABTestDesc desc; // 0x10

	// Methods

	// RVA: 0x4D142AC Offset: 0x4D142AC VA: 0x4D142AC
	public void .ctor() { }

	// RVA: 0x4D159B8 Offset: 0x4D159B8 VA: 0x4D159B8
	internal bool <ReplaceAnimDataByAB>b__0(FullscreenCgDesc Item) { }
}
