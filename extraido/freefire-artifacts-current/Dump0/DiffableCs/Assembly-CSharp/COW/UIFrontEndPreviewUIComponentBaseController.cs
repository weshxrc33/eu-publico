// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIFrontEndPreviewUIComponentBaseController : UIBaseController // TypeDefIndex: 24292
{

	// Fields
	protected FrontEndPreviewUIConfigData m_FrontEndPreviewUIConfigData; // 0xB0
	protected FrontEndPreviewConfigData m_FrontEndPreviewConfigData; // 0xB8
	protected FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0xC0
	[CompilerGenerated]
	private uint <CurrentItemID>k__BackingField; // 0xC8
	[CompilerGenerated]
	private uint <ShowItemID>k__BackingField; // 0xCC

	// Properties
	public uint CurrentItemID { get; set; }
	public uint ShowItemID { get; set; }

	// Methods

	//  Slot: 56
	protected abstract void InitBaseUIView();

	// RVA: 0x432C6EC Offset: 0x432C6EC VA: 0x432C6EC Slot: 57
	protected virtual void InitView() { }

	// RVA: 0x4331D8C Offset: 0x4331D8C VA: 0x4331D8C
	public void SetFrontEndPreviewUIConfigData(FrontEndPreviewUIConfigData uiData, FrontEndPreviewConfigData data) { }

	// RVA: 0x4331E34 Offset: 0x4331E34 VA: 0x4331E34 Slot: 58
	protected virtual void OnSetFrontEndPreviewUIConfigData() { }

	// RVA: 0x4331E88 Offset: 0x4331E88 VA: 0x4331E88
	public void SetFrontEndPreviewComponent(FrontEndPreviewComponent component) { }

	// RVA: 0x4331FD4 Offset: 0x4331FD4 VA: 0x4331FD4 Slot: 59
	protected virtual void OnSetFrontEndPreviewComponent() { }

	// RVA: 0x432D980 Offset: 0x432D980 VA: 0x432D980 Slot: 60
	public virtual int GetAdditionalDepthOnPopWnd() { }

	[CompilerGenerated]
	// RVA: 0x4332028 Offset: 0x4332028 VA: 0x4332028
	public uint get_CurrentItemID() { }

	[CompilerGenerated]
	// RVA: 0x4332030 Offset: 0x4332030 VA: 0x4332030
	public void set_CurrentItemID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4332038 Offset: 0x4332038 VA: 0x4332038
	public uint get_ShowItemID() { }

	[CompilerGenerated]
	// RVA: 0x4332040 Offset: 0x4332040 VA: 0x4332040
	public void set_ShowItemID(uint value) { }

	// RVA: 0x4332048 Offset: 0x4332048 VA: 0x4332048
	protected void .ctor() { }
}
