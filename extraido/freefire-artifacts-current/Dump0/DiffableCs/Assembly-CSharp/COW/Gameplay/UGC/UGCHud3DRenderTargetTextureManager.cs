// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[DefaultExecutionOrder(10000)]
public sealed class UGCHud3DRenderTargetTextureManager : MonoBehaviour // TypeDefIndex: 33544
{

	// Fields
	public const int MaxInstances = 16;
	private readonly UGCHud3DRenderTargetTextureManager.Reservation[] m_Slots; // 0x20
	private readonly UGCHud3DRenderTargetTextureManager.Reservation[] m_FrameSlots; // 0x28
	private bool m_Disposed; // 0x30
	[CompilerGenerated]
	private int <Count>k__BackingField; // 0x34

	// Properties
	public int Count { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x59B8EF4 Offset: 0x59B8EF4 VA: 0x59B8EF4
	public int get_Count() { }

	[CompilerGenerated]
	// RVA: 0x59B8EFC Offset: 0x59B8EFC VA: 0x59B8EFC
	private void set_Count(int value) { }

	// RVA: 0x59B8F04 Offset: 0x59B8F04 VA: 0x59B8F04
	public bool TryReserve(string entityID, out UGCHud3DRenderTargetTextureManager.Reservation reservation) { }

	// RVA: 0x59B91F0 Offset: 0x59B91F0 VA: 0x59B91F0
	public bool IsCurrent(UGCHud3DRenderTargetTextureManager.Reservation reservation) { }

	// RVA: 0x59B92A4 Offset: 0x59B92A4 VA: 0x59B92A4
	public static float GetSlotX(int slotIndex) { }

	// RVA: 0x59B935C Offset: 0x59B935C VA: 0x59B935C
	public UGCHud3DRenderTargetTextureContainer CreateContainer(UGCHud3DRenderTargetTextureManager.Reservation reservation) { }

	// RVA: 0x59B9C00 Offset: 0x59B9C00 VA: 0x59B9C00
	public void Release(UGCHud3DRenderTargetTextureManager.Reservation reservation) { }

	// RVA: 0x59B9E28 Offset: 0x59B9E28 VA: 0x59B9E28
	private void LateUpdate() { }

	// RVA: 0x59B9FAC Offset: 0x59B9FAC VA: 0x59B9FAC
	public void Dispose() { }

	// RVA: 0x59BA1B8 Offset: 0x59BA1B8 VA: 0x59BA1B8
	private void OnDestroy() { }

	// RVA: 0x59BA218 Offset: 0x59BA218 VA: 0x59BA218
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class Reservation // TypeDefIndex: 33542
{

	// Fields
	[CompilerGenerated]
	private string <EntityID>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <SlotIndex>k__BackingField; // 0x18
	[CompilerGenerated]
	private UGCHud3DRenderTargetTextureContainer <Container>k__BackingField; // 0x20

	// Properties
	public string EntityID { get; set; }
	public int SlotIndex { get; set; }
	public UGCHud3DRenderTargetTextureContainer Container { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x59BA2A4 Offset: 0x59BA2A4 VA: 0x59BA2A4
	public string get_EntityID() { }

	[CompilerGenerated]
	// RVA: 0x59BA2AC Offset: 0x59BA2AC VA: 0x59BA2AC
	private void set_EntityID(string value) { }

	[CompilerGenerated]
	// RVA: 0x59BA2B4 Offset: 0x59BA2B4 VA: 0x59BA2B4
	public int get_SlotIndex() { }

	[CompilerGenerated]
	// RVA: 0x59BA2BC Offset: 0x59BA2BC VA: 0x59BA2BC
	private void set_SlotIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x59BA2C4 Offset: 0x59BA2C4 VA: 0x59BA2C4
	public UGCHud3DRenderTargetTextureContainer get_Container() { }

	[CompilerGenerated]
	// RVA: 0x59BA2CC Offset: 0x59BA2CC VA: 0x59BA2CC
	internal void set_Container(UGCHud3DRenderTargetTextureContainer value) { }

	// RVA: 0x59B91A8 Offset: 0x59B91A8 VA: 0x59B91A8
	internal void .ctor(string entityID, int slotIndex) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 33543
{

	// Fields
	public UGCHud3DRenderTargetTextureManager <>4__this; // 0x10
	public UGCHud3DRenderTargetTextureManager.Reservation reservation; // 0x18

	// Methods

	// RVA: 0x59B9BF8 Offset: 0x59B9BF8 VA: 0x59B9BF8
	public void .ctor() { }

	// RVA: 0x59BA2D4 Offset: 0x59BA2D4 VA: 0x59BA2D4
	internal void <CreateContainer>b__0() { }
}
