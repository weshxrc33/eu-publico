// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudWereWolvesTaskController : UIBaseController // TypeDefIndex: 22294
{

	// Fields
	private UIHudWereWolvesTaskView m_View; // 0xB0
	private uint _uniqueId; // 0xB8
	private BaseTask m_task; // 0xC0
	private bool m_IsTaskSuccessDelayClose; // 0xC8

	// Methods

	// RVA: 0x3A1DF64 Offset: 0x3A1DF64 VA: 0x3A1DF64
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A1E010 Offset: 0x3A1E010 VA: 0x3A1E010 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A1E3A4 Offset: 0x3A1E3A4 VA: 0x3A1E3A4 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x3A1E53C Offset: 0x3A1E53C VA: 0x3A1E53C
	private void OnNoTask(bool flag) { }

	// RVA: 0x3A1E5B4 Offset: 0x3A1E5B4 VA: 0x3A1E5B4
	private void OnBtnCloseClick() { }

	// RVA: 0x3A1E99C Offset: 0x3A1E99C VA: 0x3A1E99C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3A1EB28 Offset: 0x3A1EB28 VA: 0x3A1EB28
	private void OnTaskComplete() { }

	// RVA: 0x3A1ED50 Offset: 0x3A1ED50 VA: 0x3A1ED50
	private void OnTaskCompletePost() { }

	// RVA: 0x3A1EDB0 Offset: 0x3A1EDB0 VA: 0x3A1EDB0
	private void OnBtnTaskClick() { }

	// RVA: 0x3A1EF0C Offset: 0x3A1EF0C VA: 0x3A1EF0C
	private void CreateTask() { }

	// RVA: 0x3A1F360 Offset: 0x3A1F360 VA: 0x3A1F360
	public void SetData(uint uniqueId) { }

	// RVA: 0x3A1E7B0 Offset: 0x3A1E7B0 VA: 0x3A1E7B0
	public void CloseTask() { }

	// RVA: 0x3A1F3C8 Offset: 0x3A1F3C8 VA: 0x3A1F3C8
	public void SuccessDelayCloseTask() { }

	// RVA: 0x3A1F49C Offset: 0x3A1F49C VA: 0x3A1F49C
	public void .ctor() { }

	// RVA: 0x3A1F524 Offset: 0x3A1F524 VA: 0x3A1F524
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A1F52C Offset: 0x3A1F52C VA: 0x3A1F52C
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x3A1F534 Offset: 0x3A1F534 VA: 0x3A1F534
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
