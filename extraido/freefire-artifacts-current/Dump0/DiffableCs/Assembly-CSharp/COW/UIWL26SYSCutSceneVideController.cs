// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWL26SYSCutSceneVideController : UIBaseController // TypeDefIndex: 15640
{

	// Fields
	private UIWL26SYSCutSceneVideView m_View; // 0xB0
	private Action m_Callback; // 0xB8
	private Action m_StartedCallback; // 0xC0
	private bool m_CanSkip; // 0xC8
	private bool m_VideoStarted; // 0xC9
	private bool m_VideoFinished; // 0xCA

	// Methods

	// RVA: 0x1A35D60 Offset: 0x1A35D60 VA: 0x1A35D60
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A35E0C Offset: 0x1A35E0C VA: 0x1A35E0C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A361A8 Offset: 0x1A361A8 VA: 0x1A361A8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1A363A4 Offset: 0x1A363A4 VA: 0x1A363A4 Slot: 31
	protected override void OnUIClose() { }

	[IDTag(1)]
	// RVA: 0x1A36430 Offset: 0x1A36430 VA: 0x1A36430
	public bool PrepareVideo(ResourceID resId, Action callback) { }

	[IDTag(0)]
	// RVA: 0x1A364B4 Offset: 0x1A364B4 VA: 0x1A364B4
	public bool PrepareVideo(ResourceID resId, bool canSkip, Action startedCallback, Action callback) { }

	// RVA: 0x1A3670C Offset: 0x1A3670C VA: 0x1A3670C
	private bool SetTextureSize() { }

	// RVA: 0x1A36934 Offset: 0x1A36934 VA: 0x1A36934
	private void OnVideoPrepareCallback() { }

	// RVA: 0x1A369E8 Offset: 0x1A369E8 VA: 0x1A369E8
	private void OnVideoEndCallback() { }

	// RVA: 0x1A36CA8 Offset: 0x1A36CA8 VA: 0x1A36CA8
	private void OnClickSkip() { }

	// RVA: 0x1A36A44 Offset: 0x1A36A44 VA: 0x1A36A44
	private void FinishVideo(bool skipped) { }

	// RVA: 0x1A36D1C Offset: 0x1A36D1C VA: 0x1A36D1C
	public void .ctor() { }

	// RVA: 0x1A36DA4 Offset: 0x1A36DA4 VA: 0x1A36DA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A36DAC Offset: 0x1A36DAC VA: 0x1A36DAC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1A36DB4 Offset: 0x1A36DB4 VA: 0x1A36DB4
	public void <>iFixBaseProxy_OnUIClose() { }
}
