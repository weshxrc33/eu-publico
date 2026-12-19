// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class Skin // TypeDefIndex: 41921
{

	// Fields
	internal string name; // 0x10
	private OrderedDictionary<Skin.SkinEntry, Attachment> attachments; // 0x18
	internal readonly ExposedList<BoneData> bones; // 0x20
	internal readonly ExposedList<ConstraintData> constraints; // 0x28

	// Properties
	public string Name { get; }
	public OrderedDictionary<Skin.SkinEntry, Attachment> Attachments { get; }
	public ExposedList<BoneData> Bones { get; }
	public ExposedList<ConstraintData> Constraints { get; }

	// Methods

	// RVA: 0x1436FEC Offset: 0x1436FEC VA: 0x1436FEC
	public string get_Name() { }

	// RVA: 0x1436FF4 Offset: 0x1436FF4 VA: 0x1436FF4
	public OrderedDictionary<Skin.SkinEntry, Attachment> get_Attachments() { }

	// RVA: 0x1436FFC Offset: 0x1436FFC VA: 0x1436FFC
	public ExposedList<BoneData> get_Bones() { }

	// RVA: 0x1437004 Offset: 0x1437004 VA: 0x1437004
	public ExposedList<ConstraintData> get_Constraints() { }

	// RVA: 0x142F3D0 Offset: 0x142F3D0 VA: 0x142F3D0
	public void .ctor(string name) { }

	// RVA: 0x14302CC Offset: 0x14302CC VA: 0x14302CC
	public void SetAttachment(int slotIndex, string name, Attachment attachment) { }

	// RVA: 0x14370A0 Offset: 0x14370A0 VA: 0x14370A0
	public void AddSkin(Skin skin) { }

	// RVA: 0x1437684 Offset: 0x1437684 VA: 0x1437684
	public void CopySkin(Skin skin) { }

	// RVA: 0x143049C Offset: 0x143049C VA: 0x143049C
	public Attachment GetAttachment(int slotIndex, string name) { }

	// RVA: 0x1437CF4 Offset: 0x1437CF4 VA: 0x1437CF4
	public void RemoveAttachment(int slotIndex, string name) { }

	// RVA: 0x1437E3C Offset: 0x1437E3C VA: 0x1437E3C
	public ICollection<Skin.SkinEntry> GetAttachments() { }

	// RVA: 0x1437E90 Offset: 0x1437E90 VA: 0x1437E90
	public void GetAttachments(int slotIndex, List<Skin.SkinEntry> attachments) { }

	// RVA: 0x14381F0 Offset: 0x14381F0 VA: 0x14381F0
	public void Clear() { }

	// RVA: 0x1438294 Offset: 0x1438294 VA: 0x1438294 Slot: 3
	public override string ToString() { }

	// RVA: 0x143829C Offset: 0x143829C VA: 0x143829C
	internal void AttachAll(Skeleton skeleton, Skin oldSkin) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class SkinEntry // TypeDefIndex: 41919
{

	// Fields
	private readonly int slotIndex; // 0x10
	private readonly string name; // 0x18
	private readonly Attachment attachment; // 0x20
	internal readonly int hashCode; // 0x28

	// Properties
	public int SlotIndex { get; }
	public string Name { get; }
	public Attachment Attachment { get; }

	// Methods

	// RVA: 0x143700C Offset: 0x143700C VA: 0x143700C
	public void .ctor(int slotIndex, string name, Attachment attachment) { }

	// RVA: 0x14386A8 Offset: 0x14386A8 VA: 0x14386A8
	public int get_SlotIndex() { }

	// RVA: 0x14386B0 Offset: 0x14386B0 VA: 0x14386B0
	public string get_Name() { }

	// RVA: 0x14386B8 Offset: 0x14386B8 VA: 0x14386B8
	public Attachment get_Attachment() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private class SkinEntryComparer : IEqualityComparer<Skin.SkinEntry> // TypeDefIndex: 41920
{

	// Fields
	internal static readonly Skin.SkinEntryComparer Instance; // 0x0

	// Methods

	// RVA: 0x14386C0 Offset: 0x14386C0 VA: 0x14386C0 Slot: 4
	private bool System.Collections.Generic.IEqualityComparer<Spine.Skin.SkinEntry>.Equals(Skin.SkinEntry e1, Skin.SkinEntry e2) { }

	// RVA: 0x1438708 Offset: 0x1438708 VA: 0x1438708 Slot: 5
	private int System.Collections.Generic.IEqualityComparer<Spine.Skin.SkinEntry>.GetHashCode(Skin.SkinEntry e) { }

	// RVA: 0x1438758 Offset: 0x1438758 VA: 0x1438758
	public void .ctor() { }

	// RVA: 0x1438760 Offset: 0x1438760 VA: 0x1438760
	private static void .cctor() { }
}
