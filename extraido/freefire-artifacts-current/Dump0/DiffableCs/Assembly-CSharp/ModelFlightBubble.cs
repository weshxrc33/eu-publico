// Dll : Assembly-CSharp.dll
// Namespace: 
public class ModelFlightBubble : MonoBehaviour // TypeDefIndex: 145
{

	// Fields
	[SerializeField]
	private Transform m_ItemIconRoot; // 0x20
	private uint m_BubbleUID; // 0x28
	private uint m_ItemIconVfxUID; // 0x2C
	private uint m_PendingItemIDForIcon; // 0x30

	// Methods

	// RVA: 0x1554B6C Offset: 0x1554B6C VA: 0x1554B6C
	public void Init(uint objectID) { }

	// RVA: 0x1554B74 Offset: 0x1554B74 VA: 0x1554B74
	public void Clear() { }

	// RVA: 0x1554DF8 Offset: 0x1554DF8 VA: 0x1554DF8
	public void ShowItemIcon(uint itemID) { }

	// RVA: 0x1555128 Offset: 0x1555128 VA: 0x1555128
	private void OnItemIconVfxLoaded(uint uniqueid, ResourceID vfxresid, GameObject go) { }

	// RVA: 0x1554C24 Offset: 0x1554C24 VA: 0x1554C24
	public void ClearIcon() { }

	// RVA: 0x155508C Offset: 0x155508C VA: 0x155508C
	private void ClearIconVfx() { }

	// RVA: 0x1554CC4 Offset: 0x1554CC4 VA: 0x1554CC4
	private void PlayVFXBurst() { }

	// RVA: 0x15552D0 Offset: 0x15552D0 VA: 0x15552D0
	public void .ctor() { }
}
