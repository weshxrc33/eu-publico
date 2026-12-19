// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VideoTemplateData : CSVBaseData // TypeDefIndex: 12021
{

	// Fields
	public string Name; // 0x10
	public string CDN; // 0x18
	public int SortID; // 0x20
	public uint Duration; // 0x24
	public ResourceID Resource; // 0x28
	public uint ID; // 0x2C
	public bool IsVertical; // 0x30
	public bool IsMultiCamera; // 0x31

	// Methods

	// RVA: 0x519996C Offset: 0x519996C VA: 0x519996C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51999C8 Offset: 0x51999C8 VA: 0x51999C8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5199B94 Offset: 0x5199B94 VA: 0x5199B94
	public void .ctor() { }

	// RVA: 0x5199C1C Offset: 0x5199C1C VA: 0x5199C1C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5199C68 Offset: 0x5199C68 VA: 0x5199C68
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
