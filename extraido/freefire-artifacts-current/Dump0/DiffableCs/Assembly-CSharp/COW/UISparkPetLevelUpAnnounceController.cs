// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISparkPetLevelUpAnnounceController : UIPopupWindowController // TypeDefIndex: 19188
{

	// Fields
	private UIModelSparkPet m_ModelSparkPet; // 0xF0
	private UISparkPetLevelUpAnnounceView m_View; // 0xF8
	private List<SparkLevelAwardDesc> m_LevelAwardList; // 0x100
	private Action m_CloseCallback; // 0x108

	// Methods

	// RVA: 0x2A9387C Offset: 0x2A9387C VA: 0x2A9387C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A93930 Offset: 0x2A93930 VA: 0x2A93930 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A93CE0 Offset: 0x2A93CE0 VA: 0x2A93CE0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2A93D44 Offset: 0x2A93D44 VA: 0x2A93D44 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2A93DDC Offset: 0x2A93DDC VA: 0x2A93DDC
	public void SetCloseCallback(Action callback) { }

	// RVA: 0x2A93E4C Offset: 0x2A93E4C VA: 0x2A93E4C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2A93BC0 Offset: 0x2A93BC0 VA: 0x2A93BC0
	private void PrepareDataList() { }

	// RVA: 0x2A93EB0 Offset: 0x2A93EB0 VA: 0x2A93EB0
	public void SetViewData(SparkLevelAwardDesc curLevelAwardDesc, SparkLevelAwardDesc nextLevelAwardDesc) { }

	// RVA: 0x2A93FC8 Offset: 0x2A93FC8 VA: 0x2A93FC8
	private void RefreshSparkPetCDN() { }

	// RVA: 0x2A94260 Offset: 0x2A94260 VA: 0x2A94260
	private void RefreshAward(SparkLevelAwardDesc awardDesc) { }

	// RVA: 0x2A94350 Offset: 0x2A94350 VA: 0x2A94350
	private void RefreshNextLevelLabel(SparkLevelAwardDesc nextAwardDesc) { }

	// RVA: 0x2A94700 Offset: 0x2A94700 VA: 0x2A94700
	public void .ctor() { }

	// RVA: 0x2A94708 Offset: 0x2A94708 VA: 0x2A94708
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A94710 Offset: 0x2A94710 VA: 0x2A94710
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2A94718 Offset: 0x2A94718 VA: 0x2A94718
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2A94720 Offset: 0x2A94720 VA: 0x2A94720
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
