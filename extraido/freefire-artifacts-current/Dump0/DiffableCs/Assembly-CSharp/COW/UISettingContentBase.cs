// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISettingContentBase : UIBaseController // TypeDefIndex: 19123
{

	// Fields
	protected bool IsIngameShow; // 0xAA
	protected string m_ResetContent; // 0xB0
	public SettingPageType PageType; // 0xB8

	// Methods

	// RVA: 0x2A4A1D0 Offset: 0x2A4A1D0 VA: 0x2A4A1D0 Slot: 56
	public virtual void SetInGameShow(bool isInGame) { }

	// RVA: 0x2A42400 Offset: 0x2A42400 VA: 0x2A42400 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A4A230 Offset: 0x2A4A230 VA: 0x2A4A230 Slot: 57
	protected virtual void InitSettingInfo() { }

	// RVA: 0x2A42D74 Offset: 0x2A42D74 VA: 0x2A42D74 Slot: 58
	public virtual void RefreshContent() { }

	// RVA: 0x2A4A284 Offset: 0x2A4A284 VA: 0x2A4A284
	protected void LogEventClick(string[] hierarchy) { }

	// RVA: 0x2A4A40C Offset: 0x2A4A40C VA: 0x2A4A40C Slot: 59
	public virtual void ProcessReset() { }

	// RVA: 0x2A48E70 Offset: 0x2A48E70 VA: 0x2A48E70 Slot: 60
	public virtual void ResetToDefault() { }

	// RVA: 0x2A4571C Offset: 0x2A4571C VA: 0x2A4571C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A4A64C Offset: 0x2A4A64C VA: 0x2A4A64C
	private void <ProcessReset>b__8_0() { }

	// RVA: 0x2A4A69C Offset: 0x2A4A69C VA: 0x2A4A69C
	public void <>iFixBaseProxy_OnUIInit() { }
}
