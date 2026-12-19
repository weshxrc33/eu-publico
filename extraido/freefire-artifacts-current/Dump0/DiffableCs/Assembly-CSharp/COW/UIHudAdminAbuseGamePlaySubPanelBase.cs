// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIHudAdminAbuseGamePlaySubPanelBase : UIBaseController // TypeDefIndex: 15764
{

	// Fields
	[CompilerGenerated]
	private bool <IsPanelVisible>k__BackingField; // 0xAA

	// Properties
	public bool IsPanelVisible { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1AB0980 Offset: 0x1AB0980 VA: 0x1AB0980
	public bool get_IsPanelVisible() { }

	[CompilerGenerated]
	// RVA: 0x1AB0988 Offset: 0x1AB0988 VA: 0x1AB0988
	private void set_IsPanelVisible(bool value) { }

	// RVA: 0x1AB0990 Offset: 0x1AB0990 VA: 0x1AB0990
	public void SetVisible(bool visible) { }

	// RVA: 0x1AAC3E0 Offset: 0x1AAC3E0 VA: 0x1AAC3E0 Slot: 56
	protected virtual void OnPanelShow() { }

	// RVA: 0x1AAC718 Offset: 0x1AAC718 VA: 0x1AAC718 Slot: 57
	protected virtual void OnPanelHide() { }

	// RVA: 0x1AB0A60 Offset: 0x1AB0A60 VA: 0x1AB0A60 Slot: 58
	public virtual bool OnConfirmExecute() { }

	// RVA: 0x1AB0AB4 Offset: 0x1AB0AB4 VA: 0x1AB0AB4 Slot: 59
	public virtual bool OnSaveAsPreset() { }

	// RVA: 0x1AB064C Offset: 0x1AB064C VA: 0x1AB064C
	protected bool ShowExecutionResult(NJNJIKMMBGK config, string randomPlayerName, string executionDetail, bool rollPlayerName = false, string confirmedTargetPlayerName) { }

	// RVA: 0x1AB0B08 Offset: 0x1AB0B08 VA: 0x1AB0B08
	public void NotifyExecutionResultClosing() { }

	// RVA: 0x1AB0B74 Offset: 0x1AB0B74 VA: 0x1AB0B74 Slot: 60
	protected virtual bool OnBeforeExecutionResult(NJNJIKMMBGK config, string randomPlayerName, string executionDetail) { }

	// RVA: 0x1AB0BF0 Offset: 0x1AB0BF0 VA: 0x1AB0BF0 Slot: 61
	protected virtual void OnAfterExecutionResult() { }

	// RVA: 0x1AB04B8 Offset: 0x1AB04B8 VA: 0x1AB04B8
	protected void .ctor() { }
}
