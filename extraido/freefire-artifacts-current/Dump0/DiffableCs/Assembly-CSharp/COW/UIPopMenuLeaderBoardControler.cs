// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPopMenuLeaderBoardControler : UIPopMenuSmallControler // TypeDefIndex: 22987
{

	// Fields
	private Func<FilterData, List<PopMenuData>> DataInjectWithParams; // 0x138
	private FilterData FilterData; // 0x140

	// Methods

	// RVA: 0x3D61074 Offset: 0x3D61074 VA: 0x3D61074
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D61120 Offset: 0x3D61120 VA: 0x3D61120 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D61180 Offset: 0x3D61180 VA: 0x3D61180
	public void InitPopMenu(Func<FilterData, List<PopMenuData>> injectDataListAction, FilterData filterData, PopUpStyle style = 1, int cellWidth = 260, float maxShowCount = 4.5, bool enable = true, NGUIText.Alignment alignment = 0) { }

	// RVA: 0x3D61504 Offset: 0x3D61504 VA: 0x3D61504 Slot: 67
	protected override bool CallDataInject() { }

	// RVA: 0x3D6167C Offset: 0x3D6167C VA: 0x3D6167C
	public PopMenuData FindPopMenuData(string filter) { }

	// RVA: 0x3D618A0 Offset: 0x3D618A0 VA: 0x3D618A0
	public void .ctor() { }

	// RVA: 0x3D618A4 Offset: 0x3D618A4 VA: 0x3D618A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D618A8 Offset: 0x3D618A8 VA: 0x3D618A8
	public bool <>iFixBaseProxy_CallDataInject() { }
}
