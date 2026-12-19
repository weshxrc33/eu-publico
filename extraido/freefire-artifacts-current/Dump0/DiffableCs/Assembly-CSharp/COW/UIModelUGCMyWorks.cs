// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelUGCMyWorks : UIBaseModel // TypeDefIndex: 27388
{

	// Fields
	public const uint PropID_RequestSelectedSlotChanged = 1;
	public const uint PropID_PublishCheckAutoOpenReady = 2;
	private uint m_CurSelectedSlotId; // 0x1C
	private uint m_CurSelectedServerSlotId; // 0x20
	private uint m_RequestSelectedSlotId; // 0x24
	private uint m_RequestSelectedServerSlotId; // 0x28
	private bool m_PendingPublishCheckAutoOpen; // 0x2C
	private HashSet<string> m_MapInvalidStateCheckedSet; // 0x30
	private static string m_ServerMapLongShareCodeKey; // 0x0
	private static string m_ServerMapInvalidStateKey; // 0x8
	private static string m_ServerMapLastCheckStateKey; // 0x10
	private HashSet<string> m_MapExpiringCheckedSet; // 0x38
	private static string m_ServerMapExpiringKey; // 0x18
	private static string m_ServerMapLastCheckUpdateTimeKey; // 0x20

	// Properties
	public uint CurSelectedSlotId { get; }
	public uint CurSelectedServerSlotId { get; }
	public uint RequestSelectedSlotId { get; }
	public uint RequestSelectedServerSlotId { get; }

	// Methods

	// RVA: 0x4DA678C Offset: 0x4DA678C VA: 0x4DA678C
	public uint get_CurSelectedSlotId() { }

	// RVA: 0x4DA67EC Offset: 0x4DA67EC VA: 0x4DA67EC
	public uint get_CurSelectedServerSlotId() { }

	// RVA: 0x4DA684C Offset: 0x4DA684C VA: 0x4DA684C
	public uint get_RequestSelectedSlotId() { }

	// RVA: 0x4DA68AC Offset: 0x4DA68AC VA: 0x4DA68AC
	public uint get_RequestSelectedServerSlotId() { }

	// RVA: 0x4DA690C Offset: 0x4DA690C VA: 0x4DA690C
	public void RequestSelectedSlotProcessed() { }

	// RVA: 0x4DA6970 Offset: 0x4DA6970 VA: 0x4DA6970
	public void CacheSelectedSlot(SceneEditSlotInfo slotInfo) { }

	[IDTag(1)]
	// RVA: 0x4DA6A04 Offset: 0x4DA6A04 VA: 0x4DA6A04
	public void RequestSelectSlot(SceneEditSlotInfo slotInfo) { }

	[IDTag(0)]
	// RVA: 0x4DA6A78 Offset: 0x4DA6A78 VA: 0x4DA6A78
	public void RequestSelectSlot(uint slotId = 0, uint serverSlotId = 0) { }

	// RVA: 0x4DA6B6C Offset: 0x4DA6B6C VA: 0x4DA6B6C
	public void MarkPublishCheckAutoOpenReadyAfterCoverPhoto() { }

	// RVA: 0x4DA6C20 Offset: 0x4DA6C20 VA: 0x4DA6C20
	public void ClearPendingPublishCheckAutoOpen() { }

	// RVA: 0x4DA6C80 Offset: 0x4DA6C80 VA: 0x4DA6C80
	public bool TryGetPendingPublishCheckAutoOpen() { }

	// RVA: 0x4DA6CE0 Offset: 0x4DA6CE0 VA: 0x4DA6CE0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4DA6D40 Offset: 0x4DA6D40 VA: 0x4DA6D40
	public void RegisterMap(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4DA7484 Offset: 0x4DA7484 VA: 0x4DA7484
	public void SetInvalidStateMapChecked(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4DA7664 Offset: 0x4DA7664 VA: 0x4DA7664
	public bool IsInvalidStateMapChecked(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4DA77CC Offset: 0x4DA77CC VA: 0x4DA77CC
	public bool HasUncheckedInvalidStateMap() { }

	// RVA: 0x4DA785C Offset: 0x4DA785C VA: 0x4DA785C
	private long GetSlotExpiredSeconds() { }

	// RVA: 0x4DA7078 Offset: 0x4DA7078 VA: 0x4DA7078
	private void RegisterExpiringMap(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4DA7908 Offset: 0x4DA7908 VA: 0x4DA7908
	public void SetExpiringMapChecked(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4DA7AF0 Offset: 0x4DA7AF0 VA: 0x4DA7AF0
	public bool IsExpiringMapChecked(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4DA7D1C Offset: 0x4DA7D1C VA: 0x4DA7D1C
	public bool IsMapExpiring(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4DA7E50 Offset: 0x4DA7E50 VA: 0x4DA7E50
	public bool HasUncheckedExpiringMap() { }

	// RVA: 0x4DA7EE0 Offset: 0x4DA7EE0 VA: 0x4DA7EE0
	public void .ctor() { }

	// RVA: 0x4DA7F90 Offset: 0x4DA7F90 VA: 0x4DA7F90
	private static void .cctor() { }
}
