// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCGameModeStyle2MapPickItemController : UIBaseController // TypeDefIndex: 23702
{

	// Fields
	private UIUGCGameModeStyle2MapPickItemView m_View; // 0xB0
	public bool m_Selected; // 0xB8
	public string m_Code; // 0xC0
	public uint Type; // 0xC8
	private UIUGCHotIndicatorController m_HeatInfo; // 0xD0
	private uint m_MapIconRequestVersion; // 0xD8

	// Methods

	// RVA: 0x409D7D8 Offset: 0x409D7D8 VA: 0x409D7D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x409D884 Offset: 0x409D884 VA: 0x409D884 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x409DB2C Offset: 0x409DB2C VA: 0x409DB2C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x409DCB8 Offset: 0x409DCB8 VA: 0x409DCB8
	public void SetData(bool isSelect, string code) { }

	// RVA: 0x409DFC4 Offset: 0x409DFC4 VA: 0x409DFC4
	private void ReSizeMapSize() { }

	// RVA: 0x409E290 Offset: 0x409E290 VA: 0x409E290
	private void RefreshCDNMapIcon(SceneEditSlotInfo info) { }

	// RVA: 0x409E7B8 Offset: 0x409E7B8 VA: 0x409E7B8
	public void TrySelect() { }

	// RVA: 0x409E96C Offset: 0x409E96C VA: 0x409E96C
	public void TryUnselect() { }

	// RVA: 0x409DF44 Offset: 0x409DF44 VA: 0x409DF44
	private void RefreshView() { }

	// RVA: 0x409E82C Offset: 0x409E82C VA: 0x409E82C
	private void OnClickBtnPick() { }

	// RVA: 0x409EBF0 Offset: 0x409EBF0 VA: 0x409EBF0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x409ECA0 Offset: 0x409ECA0 VA: 0x409ECA0
	private void <RefreshCDNMapIcon>b__11_0() { }

	// RVA: 0x409ED94 Offset: 0x409ED94 VA: 0x409ED94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x409ED9C Offset: 0x409ED9C VA: 0x409ED9C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 23701
{

	// Fields
	public UIUGCGameModeStyle2MapPickItemController <>4__this; // 0x10
	public uint requestVersion; // 0x18
	public SceneEditSlotInfo mInfo; // 0x20

	// Methods

	// RVA: 0x409DF3C Offset: 0x409DF3C VA: 0x409DF3C
	public void .ctor() { }

	// RVA: 0x409EDA4 Offset: 0x409EDA4 VA: 0x409EDA4
	internal void <SetData>b__0(WorkshopBasicInfo data) { }
}
