// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMilestoneCorePlayController : UIMilestone_BaseCorePlayController, IBigEventTemplateIdentifier // TypeDefIndex: 14985
{

	// Fields
	private UIMilestoneCorePlayView m_View; // 0xC0
	private GameObject m_SpineGo; // 0xC8
	private uint m_DelayKey; // 0xD0
	private int m_BackgroundIndex; // 0xD4
	private string[] m_BackgroundCdns; // 0xD8
	private UINetworkTextureExt[] m_CoreBackgroundTextures; // 0xE0
	private int m_CoreBackgroundIndex; // 0xE8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xEC

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17F86E8 Offset: 0x17F86E8 VA: 0x17F86E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x17F8794 Offset: 0x17F8794 VA: 0x17F8794 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17F8B10 Offset: 0x17F8B10 VA: 0x17F8B10 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x17F911C Offset: 0x17F911C VA: 0x17F911C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17F9318 Offset: 0x17F9318 VA: 0x17F9318 Slot: 58
	public override float PlayFirstInAnim() { }

	// RVA: 0x17F9370 Offset: 0x17F9370 VA: 0x17F9370 Slot: 56
	public override float PlayEnterAnim() { }

	// RVA: 0x17F9478 Offset: 0x17F9478 VA: 0x17F9478 Slot: 57
	public override void InitSetting() { }

	// RVA: 0x17F94CC Offset: 0x17F94CC VA: 0x17F94CC
	private void SetCoreBackgroundCdn(string cdnUrl) { }

	// RVA: 0x17F970C Offset: 0x17F970C VA: 0x17F970C
	private void StartBackgroundTransition(int newIndex) { }

	// RVA: 0x17F9D34 Offset: 0x17F9D34 VA: 0x17F9D34 Slot: 59
	public override void InitInfo() { }

	// RVA: 0x17F9DA0 Offset: 0x17F9DA0 VA: 0x17F9DA0 Slot: 60
	public override bool PlayMileageAccAnim(uint mileage, Action callback) { }

	// RVA: 0x17FA09C Offset: 0x17FA09C VA: 0x17FA09C Slot: 61
	public override bool SkipAnim() { }

	// RVA: 0x17FA1D0 Offset: 0x17FA1D0 VA: 0x17FA1D0 Slot: 62
	public override void RefershRegionBackground() { }

	// RVA: 0x17FA4BC Offset: 0x17FA4BC VA: 0x17FA4BC Slot: 64
	public EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17FA514 Offset: 0x17FA514 VA: 0x17FA514 Slot: 63
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17FA51C Offset: 0x17FA51C VA: 0x17FA51C
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17F8C34 Offset: 0x17F8C34 VA: 0x17F8C34 Slot: 65
	public void OnTemplateUIInit() { }

	// RVA: 0x17FA264 Offset: 0x17FA264 VA: 0x17FA264
	private string GetStageCdnUrl(int stageIndex) { }

	// RVA: 0x17F9C30 Offset: 0x17F9C30 VA: 0x17F9C30
	private float GetStageDuration(int stageIndex) { }

	// RVA: 0x17FA524 Offset: 0x17FA524 VA: 0x17FA524
	public void .ctor() { }

	// RVA: 0x17FA6D0 Offset: 0x17FA6D0 VA: 0x17FA6D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17FA6D4 Offset: 0x17FA6D4 VA: 0x17FA6D4
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x17FA6DC Offset: 0x17FA6DC VA: 0x17FA6DC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 14981
{

	// Fields
	public UIMilestoneCorePlayController <>4__this; // 0x10
	public int nextIndex; // 0x18

	// Methods

	// RVA: 0x17F9704 Offset: 0x17F9704 VA: 0x17F9704
	public void .ctor() { }

	// RVA: 0x17FA6E0 Offset: 0x17FA6E0 VA: 0x17FA6E0
	internal void <SetCoreBackgroundCdn>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 14982
{

	// Fields
	public UINetworkTextureExt preCoreBackground; // 0x10

	// Methods

	// RVA: 0x17F9C28 Offset: 0x17F9C28 VA: 0x17F9C28
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_1 // TypeDefIndex: 14983
{

	// Fields
	public TweenAlpha alphaTween; // 0x10
	public UIMilestoneCorePlayController.<>c__DisplayClass15_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x17F9D2C Offset: 0x17F9D2C VA: 0x17F9D2C
	public void .ctor() { }

	// RVA: 0x17FA700 Offset: 0x17FA700 VA: 0x17FA700
	internal void <StartBackgroundTransition>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 14984
{

	// Fields
	public UIMilestoneCorePlayController <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x17FA094 Offset: 0x17FA094 VA: 0x17FA094
	public void .ctor() { }

	// RVA: 0x17FA788 Offset: 0x17FA788 VA: 0x17FA788
	internal void <PlayMileageAccAnim>b__0() { }
}
