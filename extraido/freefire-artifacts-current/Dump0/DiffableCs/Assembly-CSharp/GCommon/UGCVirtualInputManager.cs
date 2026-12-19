// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class UGCVirtualInputManager : SingletonModule<UGCVirtualInputManager> // TypeDefIndex: 38799
{

	// Fields
	private Dictionary<string, UGCVirtualButton> m_VirtualButtons; // 0x18
	private Dictionary<string, UGCVirtualAxis> m_VirtualAxes; // 0x20

	// Methods

	// RVA: 0x71566DC Offset: 0x71566DC VA: 0x71566DC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x7156754 Offset: 0x7156754 VA: 0x7156754 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x7154E38 Offset: 0x7154E38 VA: 0x7154E38
	public void RegisterUGCVitualButton(string name) { }

	// RVA: 0x71562A0 Offset: 0x71562A0 VA: 0x71562A0
	public void UnRegisterUGCVitualButton(string name) { }

	// RVA: 0x7156828 Offset: 0x7156828 VA: 0x7156828
	public void RegisterUGCVirtualAxis(string name) { }

	// RVA: 0x7156914 Offset: 0x7156914 VA: 0x7156914
	public void UnRegisterUGCVirtualAxis(string name) { }

	// RVA: 0x715528C Offset: 0x715528C VA: 0x715528C
	public bool Tick() { }

	// RVA: 0x7155130 Offset: 0x7155130 VA: 0x7155130
	public void Press(string name) { }

	// RVA: 0x71551E4 Offset: 0x71551E4 VA: 0x71551E4
	public void Release(string name) { }

	// RVA: 0x71556CC Offset: 0x71556CC VA: 0x71556CC
	public bool IsButtonDown(string key) { }

	// RVA: 0x7155840 Offset: 0x7155840 VA: 0x7155840
	public bool IsButtonReleased(string key) { }

	// RVA: 0x71559A4 Offset: 0x71559A4 VA: 0x71559A4
	public bool IsButtonPressed(string key) { }

	// RVA: 0x7156A44 Offset: 0x7156A44 VA: 0x7156A44
	public void SetAxis(string name, Vector2 value) { }

	// RVA: 0x7155FF0 Offset: 0x7155FF0 VA: 0x7155FF0
	public Vector2 GetAxis(string name) { }

	// RVA: 0x7156B74 Offset: 0x7156B74 VA: 0x7156B74
	public void .ctor() { }
}
