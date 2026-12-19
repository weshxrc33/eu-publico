// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CommonRewardWndLevelUpPopupManager : SingletonModule<CommonRewardWndLevelUpPopupManager> // TypeDefIndex: 24784
{

	// Fields
	private Queue<CommonRewardWndLevelUpPopupManager.PopupInfo> m_PopupInfoQueue; // 0x18

	// Methods

	// RVA: 0x44ED1B0 Offset: 0x44ED1B0 VA: 0x44ED1B0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44ED20C Offset: 0x44ED20C VA: 0x44ED20C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44ED29C Offset: 0x44ED29C VA: 0x44ED29C Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x44ED2FC Offset: 0x44ED2FC VA: 0x44ED2FC
	public void AddPopUp(int popUp, Func<bool> isShow, Action action) { }

	// RVA: 0x44ED414 Offset: 0x44ED414 VA: 0x44ED414
	public void ClearPopup() { }

	// RVA: 0x44ED49C Offset: 0x44ED49C VA: 0x44ED49C
	public void StartPopup() { }

	// RVA: 0x44ED4F4 Offset: 0x44ED4F4 VA: 0x44ED4F4
	public void ShowNextPopup() { }

	// RVA: 0x44ED678 Offset: 0x44ED678 VA: 0x44ED678
	public void .ctor() { }

	// RVA: 0x44ED720 Offset: 0x44ED720 VA: 0x44ED720
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PopupInfo // TypeDefIndex: 24783
{

	// Fields
	public int PopUp; // 0x10
	public Func<bool> IsShow; // 0x18
	public Action Do; // 0x20

	// Methods

	// RVA: 0x44ED40C Offset: 0x44ED40C VA: 0x44ED40C
	public void .ctor() { }
}
