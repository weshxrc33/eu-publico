// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public sealed class IchisItemStickerPlayer : MonoBehaviour // TypeDefIndex: 17091
{

	// Fields
	private readonly IchisStickerQueue m_Queue; // 0x20
	private UIGachaIchisNormalStickerController m_Sticker; // 0x28
	private Func<Transform, UIGachaIchisNormalStickerController> m_Create; // 0x30
	private UIWidget m_Icon; // 0x38
	private uint m_ChestId; // 0x40
	private uint m_ChestSubId; // 0x44
	private uint m_UniqueId; // 0x48
	private ulong m_PoolId; // 0x50
	private bool m_Enabled; // 0x58
	private bool m_Playing; // 0x59
	private UIPanel[] m_Panels; // 0x60

	// Methods

	// RVA: 0x209A1A4 Offset: 0x209A1A4 VA: 0x209A1A4
	public void Bind(uint chestId, uint chestSubId, IchisSortableGoodsData data, UIWidget icon, Func<Transform, UIGachaIchisNormalStickerController> create) { }

	// RVA: 0x209A510 Offset: 0x209A510 VA: 0x209A510
	public bool TryEnqueue(IchisStickerData data) { }

	// RVA: 0x209A61C Offset: 0x209A61C VA: 0x209A61C
	private bool CanPlay() { }

	// RVA: 0x209B10C Offset: 0x209B10C VA: 0x209B10C
	private void Update() { }

	// RVA: 0x209A984 Offset: 0x209A984 VA: 0x209A984
	private void Play(IchisStickerData data) { }

	// RVA: 0x209B2A0 Offset: 0x209B2A0 VA: 0x209B2A0
	private void OnComplete() { }

	// RVA: 0x209A428 Offset: 0x209A428 VA: 0x209A428
	public void Clear() { }

	// RVA: 0x209B4C4 Offset: 0x209B4C4 VA: 0x209B4C4
	private void OnDestroy() { }

	// RVA: 0x209B524 Offset: 0x209B524 VA: 0x209B524
	public static void ClearInHierarchy(Component root) { }

	// RVA: 0x209B650 Offset: 0x209B650 VA: 0x209B650
	public void .ctor() { }
}
