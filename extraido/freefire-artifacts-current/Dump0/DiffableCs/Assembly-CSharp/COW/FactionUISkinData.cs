// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FactionUISkinData : CSVBaseData, IGetId // TypeDefIndex: 11455
{

	// Fields
	public string TeamScoreLeftBGColorLeft; // 0x10
	public ResourceID[] CustomSpawnAreaFences; // 0x18
	public string TeamScoreLeftLineColorLeft; // 0x20
	public string FactionMyTeamVFXTextureColor; // 0x28
	public string TrasitionNextVFXColor; // 0x30
	public string TransitionScoreVFXBoomRightColor4; // 0x38
	public string TransitionScoreVFXBoomRightColor3; // 0x40
	public string TransitionScoreVFXBoomRightColor2; // 0x48
	public string TransitionScoreVFXBoomRightColor1; // 0x50
	public string TransitionScoreVFXBoomLeftColor4; // 0x58
	public string TransitionScoreVFXBoomLeftColor3; // 0x60
	public string TransitionScoreVFXBoomLeftColor2; // 0x68
	public string FactionOppoTeamVFXTextureColor; // 0x70
	public string TransitionScoreVFXBoomLeftColor1; // 0x78
	public string TeamScoreLeftLineColorRight; // 0x80
	public string FactionOppoTeamLineColorRight; // 0x88
	public string FactionOppoTeamLineColorLeft; // 0x90
	public string FactionOppoTeamBgColorRight; // 0x98
	public string FactionOppoTeamBgColorLeft; // 0xA0
	public string FactionMyTeamLineColorRight; // 0xA8
	public string FactionMyTeamLineColorLeft; // 0xB0
	public string FactionMyTeamBgColorRight; // 0xB8
	public string TeamScoreRightBGColorLeft; // 0xC0
	public string TopScoreRightColor; // 0xC8
	public string TopScoreLeftColor; // 0xD0
	public string TeamScoreRightLineColorRight; // 0xD8
	public string TeamScoreRightBGColorRight; // 0xE0
	public string TeamScoreRightLineColorLeft; // 0xE8
	public string FactionMyTeamBgColorLeft; // 0xF0
	public string TeamScoreLeftBGColorRight; // 0xF8
	public ResourceID Banner; // 0x100
	public ResourceID HeadPic; // 0x104
	public uint MatchMode; // 0x108
	public uint ID; // 0x10C
	public uint GameMode; // 0x110

	// Methods

	// RVA: 0x4884844 Offset: 0x4884844 VA: 0x4884844 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x48848A0 Offset: 0x48848A0 VA: 0x48848A0 Slot: 14
	public uint GetId() { }

	// RVA: 0x48848F8 Offset: 0x48848F8 VA: 0x48848F8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4884950 Offset: 0x4884950 VA: 0x4884950 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x48849A8 Offset: 0x48849A8 VA: 0x48849A8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4885030 Offset: 0x4885030 VA: 0x4885030
	public bool NeedChangeHeadPic() { }

	// RVA: 0x48850D4 Offset: 0x48850D4 VA: 0x48850D4
	public bool HasCSPeakFenceRes() { }

	// RVA: 0x4885174 Offset: 0x4885174 VA: 0x4885174
	public ResourceID GetCSPeakTeamFenceRes(uint teamIndex) { }

	// RVA: 0x488540C Offset: 0x488540C VA: 0x488540C
	public void .ctor() { }

	// RVA: 0x4885494 Offset: 0x4885494 VA: 0x4885494
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x48854E0 Offset: 0x48854E0 VA: 0x48854E0
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x48854E8 Offset: 0x48854E8 VA: 0x48854E8
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x48854F0 Offset: 0x48854F0 VA: 0x48854F0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
