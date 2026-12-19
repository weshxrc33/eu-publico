// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIInGameBattleBoardRANK2027Controller : UIInGameBattleBoardController // TypeDefIndex: 22377
{

	// Fields
	private const int Rank2027SelfMvpBgSubType = 7;
	private const int Rank2027CompareMvpBgSubType = 8;
	private const int Rank2027AvatarMaleLeftSubType = 9;
	private const int Rank2027AvatarMaleRightSubType = 10;
	private const int Rank2027AvatarFemaleLeftSubType = 11;
	private const int Rank2027AvatarFemaleRightSubType = 12;
	private const int Rank2027ExtraSingleSubType = 13;
	private const int Rank2027ExtraDuelSubType = 14;
	private const int Rank2027MVPTitleSubType = 15;
	private const string Rank2027BoardTitleLocKey = "T_56_Y_INFOBOARD_ROUND";
	private UIInGameBattleBoardRANK2027View m_Rank2027View; // 0x1F0

	// Methods

	// RVA: 0x3A7BCBC Offset: 0x3A7BCBC VA: 0x3A7BCBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A7BD70 Offset: 0x3A7BD70 VA: 0x3A7BD70 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A7BFC4 Offset: 0x3A7BFC4 VA: 0x3A7BFC4 Slot: 56
	protected override int GetBattleBoardCdnSubType(InGameBattleBoardManager.BoardShowCDNType cdnType) { }

	// RVA: 0x3A7C060 Offset: 0x3A7C060 VA: 0x3A7C060
	private void SetOnceVFXActive(bool active) { }

	// RVA: 0x3A7C248 Offset: 0x3A7C248 VA: 0x3A7C248 Slot: 57
	protected override void RefreshBoardSkinView(bool isCompareBoard) { }

	// RVA: 0x3A7C4E0 Offset: 0x3A7C4E0 VA: 0x3A7C4E0
	private void RefreshBoardTitle(bool isCompareBoard) { }

	// RVA: 0x3A7CA94 Offset: 0x3A7CA94 VA: 0x3A7CA94
	private static string GetCDNUrlBySubType(int subType) { }

	// RVA: 0x3A7C648 Offset: 0x3A7C648 VA: 0x3A7C648
	private void RefreshMVPTitleTexture(bool isCompareBoard) { }

	// RVA: 0x3A7C8C0 Offset: 0x3A7C8C0 VA: 0x3A7C8C0
	private void RefreshExtraCDNTexture(bool isCompareBoard) { }

	// RVA: 0x3A7CC0C Offset: 0x3A7CC0C VA: 0x3A7CC0C
	public void .ctor() { }

	// RVA: 0x3A7CCCC Offset: 0x3A7CCCC VA: 0x3A7CCCC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A7CCD0 Offset: 0x3A7CCD0 VA: 0x3A7CCD0
	public int <>iFixBaseProxy_GetBattleBoardCdnSubType(InGameBattleBoardManager.BoardShowCDNType P0) { }

	// RVA: 0x3A7CD30 Offset: 0x3A7CD30 VA: 0x3A7CD30
	public void <>iFixBaseProxy_RefreshBoardSkinView(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 22376
{

	// Fields
	public int subType; // 0x10

	// Methods

	// RVA: 0x3A7CC04 Offset: 0x3A7CC04 VA: 0x3A7CC04
	public void .ctor() { }

	// RVA: 0x3A7CD8C Offset: 0x3A7CD8C VA: 0x3A7CD8C
	internal bool <GetCDNUrlBySubType>b__0(AdvertDesc e) { }
}
