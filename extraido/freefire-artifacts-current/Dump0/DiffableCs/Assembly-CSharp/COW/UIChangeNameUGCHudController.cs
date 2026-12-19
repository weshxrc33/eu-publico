// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChangeNameUGCHudController : UIChangeNameBaseController // TypeDefIndex: 16203
{

	// Fields
	private int m_CharLimit; // 0x134
	private Action<string> m_ChangeCallback; // 0x138

	// Methods

	// RVA: 0x1C86130 Offset: 0x1C86130 VA: 0x1C86130
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C861D4 Offset: 0x1C861D4 VA: 0x1C861D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C864E0 Offset: 0x1C864E0 VA: 0x1C864E0 Slot: 14
	protected override void Awake() { }

	// RVA: 0x1C86578 Offset: 0x1C86578 VA: 0x1C86578 Slot: 80
	protected override void RefreshBtnView(bool isShowEnable) { }

	// RVA: 0x1C8661C Offset: 0x1C8661C VA: 0x1C8661C Slot: 81
	protected override bool CheckNicknameValid(string newName) { }

	// RVA: 0x1C8633C Offset: 0x1C8633C VA: 0x1C8633C
	private void InitView() { }

	// RVA: 0x1C867B4 Offset: 0x1C867B4 VA: 0x1C867B4
	public void RefreshViewData(string curName, Action<string> changeCallback, int charLimit) { }

	// RVA: 0x1C86914 Offset: 0x1C86914 VA: 0x1C86914
	private void OnConfirmBtnClick() { }

	// RVA: 0x1C86C34 Offset: 0x1C86C34 VA: 0x1C86C34
	public void .ctor() { }

	// RVA: 0x1C86C44 Offset: 0x1C86C44 VA: 0x1C86C44
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C86C4C Offset: 0x1C86C4C VA: 0x1C86C4C
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x1C86C54 Offset: 0x1C86C54 VA: 0x1C86C54
	public void <>iFixBaseProxy_RefreshBtnView(bool P0) { }

	// RVA: 0x1C86C5C Offset: 0x1C86C5C VA: 0x1C86C5C
	public bool <>iFixBaseProxy_CheckNicknameValid(string P0) { }
}
