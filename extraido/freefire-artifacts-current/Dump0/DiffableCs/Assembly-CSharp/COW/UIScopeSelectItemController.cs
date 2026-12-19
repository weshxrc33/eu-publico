// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIScopeSelectItemController : UIBaseController // TypeDefIndex: 23401
{

	// Fields
	private UIScopeSelectItemView m_View; // 0xB0
	private uint m_ScopeAttachmentId; // 0xB8
	private Action<uint> m_OnSelected; // 0xC0

	// Methods

	// RVA: 0x3F60594 Offset: 0x3F60594 VA: 0x3F60594
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F60648 Offset: 0x3F60648 VA: 0x3F60648 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F6087C Offset: 0x3F6087C VA: 0x3F6087C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3F5FB98 Offset: 0x3F5FB98 VA: 0x3F5FB98
	public void SetData(uint scopeAttachmentId, string label, bool isSelected, Action<uint> onSelected) { }

	// RVA: 0x3F6005C Offset: 0x3F6005C VA: 0x3F6005C
	public void SetSelected(bool isSelected) { }

	// RVA: 0x3F60004 Offset: 0x3F60004 VA: 0x3F60004
	public uint GetScopeAttachmentId() { }

	// RVA: 0x3F608E0 Offset: 0x3F608E0 VA: 0x3F608E0
	private void OnItemBtnClick() { }

	// RVA: 0x3F60960 Offset: 0x3F60960 VA: 0x3F60960
	public void .ctor() { }

	// RVA: 0x3F609E8 Offset: 0x3F609E8 VA: 0x3F609E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F609F0 Offset: 0x3F609F0 VA: 0x3F609F0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
