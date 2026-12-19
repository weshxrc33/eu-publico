// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public class SlotOverlayAssetCacheWithRefsChild : SlotOverlayAssetCacheWithRefs // TypeDefIndex: 1181
{

	// Fields
	protected SlotOverlayAssetCacheWithRefsDic m_Root; // 0x58
	[CompilerGenerated]
	private SlotOverlayRefsSet <RefsSet>k__BackingField; // 0x60

	// Properties
	public SlotOverlayRefsSet RefsSet { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1BC9488 Offset: 0x1BC9488 VA: 0x1BC9488
	public SlotOverlayRefsSet get_RefsSet() { }

	[CompilerGenerated]
	// RVA: 0x1BC9490 Offset: 0x1BC9490 VA: 0x1BC9490
	protected void set_RefsSet(SlotOverlayRefsSet value) { }

	// RVA: 0x1BC9498 Offset: 0x1BC9498 VA: 0x1BC9498
	public void .ctor(SlotOverlayAssetCacheWithRefsDic root) { }

	// RVA: 0x1BC94CC Offset: 0x1BC94CC VA: 0x1BC94CC
	public SlotOverlayAssetCacheWithRefsDic GetBackCache() { }

	// RVA: 0x1BC94D4 Offset: 0x1BC94D4 VA: 0x1BC94D4 Slot: 4
	protected override void Init() { }

	// RVA: 0x1BC95C4 Offset: 0x1BC95C4 VA: 0x1BC95C4
	public void SetCaches(SlotOverlayAssetCacheWithRefsDic root) { }

	// RVA: 0x1BC955C Offset: 0x1BC955C VA: 0x1BC955C
	private void SetCaches(SlotOverlayAssetCacheData c) { }

	// RVA: 0x1BC965C Offset: 0x1BC965C VA: 0x1BC965C Slot: 12
	protected override void InitRefs() { }

	// RVA: 0x1BC97B8 Offset: 0x1BC97B8 VA: 0x1BC97B8 Slot: 5
	public override void Clear() { }

	// RVA: 0x1BC97EC Offset: 0x1BC97EC VA: 0x1BC97EC Slot: 14
	protected override void AddRefCountChecked(int nameHash, bool isSlot, Object asset, bool alreadyInCache, bool preload) { }
}
