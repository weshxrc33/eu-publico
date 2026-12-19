// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCameraTemplateItemController : UIBaseController // TypeDefIndex: 16118
{

	// Fields
	protected UIHudCameraTemplateItemView m_View; // 0xB0
	protected UIHudCameraTemplatePanelController m_CameraTemplatePanel; // 0xB8
	protected bool isSelect; // 0xC0
	[CompilerGenerated]
	private CameraTemplateData <CameraConfigData>k__BackingField; // 0xC8
	[CompilerGenerated]
	private VideoTemplateData <VideoConfigData>k__BackingField; // 0xD0

	// Properties
	public CameraTemplateData CameraConfigData { get; set; }
	public VideoTemplateData VideoConfigData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1C48D78 Offset: 0x1C48D78 VA: 0x1C48D78
	public CameraTemplateData get_CameraConfigData() { }

	[CompilerGenerated]
	// RVA: 0x1C48D80 Offset: 0x1C48D80 VA: 0x1C48D80
	private void set_CameraConfigData(CameraTemplateData value) { }

	[CompilerGenerated]
	// RVA: 0x1C48D88 Offset: 0x1C48D88 VA: 0x1C48D88
	public VideoTemplateData get_VideoConfigData() { }

	[CompilerGenerated]
	// RVA: 0x1C48D90 Offset: 0x1C48D90 VA: 0x1C48D90
	private void set_VideoConfigData(VideoTemplateData value) { }

	// RVA: 0x1C48D98 Offset: 0x1C48D98 VA: 0x1C48D98
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C48E3C Offset: 0x1C48E3C VA: 0x1C48E3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C49118 Offset: 0x1C49118 VA: 0x1C49118 Slot: 29
	protected override void OnUIOpenAsChild() { }

	[IDTag(0)]
	// RVA: 0x1C49244 Offset: 0x1C49244 VA: 0x1C49244
	public void SetUIData(CameraTemplateData config) { }

	[IDTag(1)]
	// RVA: 0x1C493D4 Offset: 0x1C493D4 VA: 0x1C493D4
	public void SetUIData(VideoTemplateData config) { }

	// RVA: 0x1C495E8 Offset: 0x1C495E8 VA: 0x1C495E8 Slot: 56
	public virtual void Choose() { }

	// RVA: 0x1C4986C Offset: 0x1C4986C VA: 0x1C4986C
	public void StartPlay() { }

	// RVA: 0x1C49A88 Offset: 0x1C49A88 VA: 0x1C49A88 Slot: 57
	public virtual void UnChoose() { }

	// RVA: 0x1C49BEC Offset: 0x1C49BEC VA: 0x1C49BEC
	private void OnClick() { }

	// RVA: 0x1C49C58 Offset: 0x1C49C58 VA: 0x1C49C58
	public void .ctor() { }

	// RVA: 0x1C49CE0 Offset: 0x1C49CE0 VA: 0x1C49CE0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C49CE8 Offset: 0x1C49CE8 VA: 0x1C49CE8
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
