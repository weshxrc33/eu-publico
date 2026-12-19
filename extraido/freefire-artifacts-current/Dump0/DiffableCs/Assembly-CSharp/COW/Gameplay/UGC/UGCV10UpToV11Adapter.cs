// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCV10UpToV11Adapter : UGCBaseVersionAdapter // TypeDefIndex: 33468
{

	// Fields
	private Dictionary<string, uint> m_EntityIdItemIdMapping; // 0x10
	private Dictionary<string, GGGDEMFCMBD> m_EntityIdTRSNodeMapping; // 0x18

	// Methods

	// RVA: 0x5970428 Offset: 0x5970428 VA: 0x5970428 Slot: 4
	public override void Convert(IOHPNPIDMEK verCtl, KLKGABNDALD gameData) { }

	// RVA: 0x5970610 Offset: 0x5970610 VA: 0x5970610
	private void BuildMapping(KLKGABNDALD gameData) { }

	// RVA: 0x5971A0C Offset: 0x5971A0C VA: 0x5971A0C
	private void ClearMapping() { }

	// RVA: 0x5970C68 Offset: 0x5970C68 VA: 0x5970C68
	private void AddItemIDFromObjectData(KLKGABNDALD gameData) { }

	// RVA: 0x5971B44 Offset: 0x5971B44 VA: 0x5971B44
	private int GetItemID(string ugcEntityID) { }

	// RVA: 0x5970FD4 Offset: 0x5970FD4 VA: 0x5970FD4
	private void AddTRSFromObjectData(KLKGABNDALD gameData) { }

	// RVA: 0x5971C10 Offset: 0x5971C10 VA: 0x5971C10
	private GGGDEMFCMBD GetTransformNode(string ugcEntityID) { }

	// RVA: 0x5971614 Offset: 0x5971614 VA: 0x5971614
	private void UGCEradicateEntityDataV10ToV11(KLKGABNDALD gameData) { }

	// RVA: 0x5971CDC Offset: 0x5971CDC VA: 0x5971CDC
	public void .ctor() { }
}
