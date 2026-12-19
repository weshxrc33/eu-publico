// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UICommonSettingItemBaseController : UIBaseController // TypeDefIndex: 20250
{

	// Fields
	private int m_Type; // 0xAC

	// Methods

	// RVA: 0x2FC2C80 Offset: 0x2FC2C80 VA: 0x2FC2C80 Slot: 56
	public virtual void SetViewData(CommonSettingItemDataBase data, int type) { }

	// RVA: 0x2FC2CFC Offset: 0x2FC2CFC VA: 0x2FC2CFC Slot: 57
	public virtual void RefreshContent() { }

	// RVA: 0x2FC2D50 Offset: 0x2FC2D50 VA: 0x2FC2D50 Slot: 58
	public virtual void RefreshTips() { }

	// RVA: 0x2FC19E4 Offset: 0x2FC19E4 VA: 0x2FC19E4
	public int GetType() { }

	// RVA: 0x2FC2DAC Offset: 0x2FC2DAC VA: 0x2FC2DAC
	public void .ctor() { }
}
