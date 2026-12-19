// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISPHUDCSRoundInfoView : MonoBehaviour // TypeDefIndex: 18173
{

	// Fields
	public UISprite LeftTechGetItem; // 0x20
	public UISprite RightTechGetItem; // 0x28
	public GameObject LeftWinItem; // 0x30
	public UILabel LeftWinNumItem; // 0x38
	public GameObject RightWinItem; // 0x40
	public UILabel RightWinNumItem; // 0x48
	public GameObject TechEmptyItem; // 0x50
	public GameObject CurRoundItem; // 0x58
	public GameObject AfterRoundItem; // 0x60
	public UILabel AfterRoundNum; // 0x68
	private int m_curRoundNum; // 0x70

	// Methods

	// RVA: 0x266F560 Offset: 0x266F560 VA: 0x266F560
	public void SetRoundNum(int roundNum) { }

	// RVA: 0x266F710 Offset: 0x266F710 VA: 0x266F710
	public void RefreshCurRound(int curRound) { }

	// RVA: 0x266F78C Offset: 0x266F78C VA: 0x266F78C
	public void onTeamWin(bool winOnLeft) { }

	// RVA: 0x266F894 Offset: 0x266F894 VA: 0x266F894
	public void InitTechItem(bool show_tech) { }

	// RVA: 0x266F92C Offset: 0x266F92C VA: 0x266F92C
	public void RefreshTechItem(bool winOnLeft) { }

	// RVA: 0x266FC68 Offset: 0x266FC68 VA: 0x266FC68
	public void .ctor() { }
}
