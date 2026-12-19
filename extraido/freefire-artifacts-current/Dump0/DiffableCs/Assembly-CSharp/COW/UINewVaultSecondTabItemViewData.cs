// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINewVaultSecondTabItemViewData // TypeDefIndex: 22846
{

	// Fields
	public int DataIndex; // 0x10
	public UIModelNewVault.eSecondTab Tab; // 0x14
	public UIModelNewVault.eFirstTab FirstTab; // 0x18
	public bool IsTip; // 0x1C
	public int Count; // 0x20
	public uint IconItemID; // 0x24
	public bool IsGray; // 0x28
	public Action<int> OnClick; // 0x30
	public Action<UIModelNewVault.eSecondTab, UINewVaultSecondTabItemController> OnRefreshIcon; // 0x38
	public Action<UIModelNewVault.eSecondTab> OnCloseTips; // 0x40

	// Methods

	// RVA: 0x3CF03A8 Offset: 0x3CF03A8 VA: 0x3CF03A8
	public void RefreshIconItemID() { }

	// RVA: 0x3CF059C Offset: 0x3CF059C VA: 0x3CF059C
	public void .ctor() { }
}
