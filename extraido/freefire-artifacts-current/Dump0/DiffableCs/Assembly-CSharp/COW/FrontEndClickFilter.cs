// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class FrontEndClickFilter : MonoBehaviour // TypeDefIndex: 24094
{

	// Fields
	public ClickFilterData[] FilterArr; // 0x20
	private List<ClickFilterData> m_Filters; // 0x28
	private Dictionary<string, Rect> m_DictRect; // 0x30

	// Methods

	// RVA: 0x4276D64 Offset: 0x4276D64 VA: 0x4276D64
	private void Start() { }

	// RVA: 0x42773B8 Offset: 0x42773B8 VA: 0x42773B8
	private void OnDestroy() { }

	// RVA: 0x42771FC Offset: 0x42771FC VA: 0x42771FC
	private void RegisterUICameraCustomInput(UICamera.OnCustomInput handler) { }

	// RVA: 0x42775C0 Offset: 0x42775C0 VA: 0x42775C0
	private void UnRegisterUICameraCustomInput(UICamera.OnCustomInput handler) { }

	// RVA: 0x427777C Offset: 0x427777C VA: 0x427777C
	private void OnAddClickFilter(UiAddClickFilterContext data) { }

	// RVA: 0x4277A10 Offset: 0x4277A10 VA: 0x4277A10
	private void OnRemovelickFilter(string key) { }

	// RVA: 0x4277B80 Offset: 0x4277B80 VA: 0x4277B80
	private void OnUICameraCustomInput() { }

	// RVA: 0x4277098 Offset: 0x4277098 VA: 0x4277098
	private void AddRect(ClickFilterData fd) { }

	// RVA: 0x42780D0 Offset: 0x42780D0 VA: 0x42780D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 24092
{

	// Fields
	public UiAddClickFilterContext data; // 0x10

	// Methods

	// RVA: 0x4277A08 Offset: 0x4277A08 VA: 0x4277A08
	public void .ctor() { }

	// RVA: 0x42781B0 Offset: 0x42781B0 VA: 0x42781B0
	internal bool <OnAddClickFilter>b__0(ClickFilterData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 24093
{

	// Fields
	public string key; // 0x10

	// Methods

	// RVA: 0x4277B78 Offset: 0x4277B78 VA: 0x4277B78
	public void .ctor() { }

	// RVA: 0x42781E4 Offset: 0x42781E4 VA: 0x42781E4
	internal bool <OnRemovelickFilter>b__0(ClickFilterData a) { }
}
