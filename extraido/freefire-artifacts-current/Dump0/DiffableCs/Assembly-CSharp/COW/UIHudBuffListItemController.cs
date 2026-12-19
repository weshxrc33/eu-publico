// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBuffListItemController : UIBaseController // TypeDefIndex: 21189
{

	// Fields
	private UIHudBuffListItemView m_View; // 0xB0
	public BountyPickupStatus BountyStatus; // 0xB8
	private float m_TotalLife; // 0xBC
	private float m_CurrentLife; // 0xC0
	[CompilerGenerated]
	private HLLNCFBFMKG <BuffBevTypeID>k__BackingField; // 0xC4

	// Properties
	public HLLNCFBFMKG BuffBevTypeID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x344A090 Offset: 0x344A090 VA: 0x344A090
	public HLLNCFBFMKG get_BuffBevTypeID() { }

	[CompilerGenerated]
	// RVA: 0x344A098 Offset: 0x344A098 VA: 0x344A098
	public void set_BuffBevTypeID(HLLNCFBFMKG value) { }

	// RVA: 0x344A0A0 Offset: 0x344A0A0 VA: 0x344A0A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x344A14C Offset: 0x344A14C VA: 0x344A14C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3449E30 Offset: 0x3449E30 VA: 0x3449E30
	public void SetUIData(EKPHLHBPONG bevData) { }

	// RVA: 0x344A2E8 Offset: 0x344A2E8 VA: 0x344A2E8
	protected void Update() { }

	// RVA: 0x3449C44 Offset: 0x3449C44 VA: 0x3449C44
	public void UpdateLifeTime(float life) { }

	// RVA: 0x344A38C Offset: 0x344A38C VA: 0x344A38C
	private void UpdateCDProgress() { }

	// RVA: 0x344A460 Offset: 0x344A460 VA: 0x344A460
	public void .ctor() { }

	// RVA: 0x344A4F8 Offset: 0x344A4F8 VA: 0x344A4F8
	public void <>iFixBaseProxy_OnUIInit() { }
}
