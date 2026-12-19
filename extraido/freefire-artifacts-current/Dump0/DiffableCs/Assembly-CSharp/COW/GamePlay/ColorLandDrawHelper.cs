// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class ColorLandDrawHelper : MonoBehaviour // TypeDefIndex: 37274
{

	// Fields
	private const byte LDMAKFDMDGL = 8;
	public Renderer ColorLandRenderer; // 0x20
	[Range(0, 1)]
	public float RTShadowStrength; // 0x28
	public int UpdateTickCount; // 0x2C
	public Texture2D ColorControlTex; // 0x30
	private const byte HIGABCLNGNC = 128;
	private const ushort KBLLFJMIONB = 16384;
	private const ushort EPJOFHJFHBE = 86;
	private float JGEPDJHMNNI; // 0x38
	private Color32[] ECCDHDCHENE; // 0x40
	private Color32[] JIENKKHELBI; // 0x48
	public GameObject[] ActiveOnColorLand; // 0x50
	public GameObject[] ActiveOnGameLand; // 0x58
	private Material PLFAOANKFFC; // 0x60
	private bool PKKNFFHLCGH; // 0x68
	private uint AEOOIPCGNBA; // 0x6C

	// Methods

	// RVA: 0x6B64014 Offset: 0x6B64014 VA: 0x6B64014
	private void Start() { }

	// RVA: 0x6B642FC Offset: 0x6B642FC VA: 0x6B642FC
	private void OnDestroy() { }

	// RVA: 0x6B6440C Offset: 0x6B6440C VA: 0x6B6440C
	public void InitColors(Color32[] KBBJBDFBPKJ) { }

	// RVA: 0x6B6511C Offset: 0x6B6511C VA: 0x6B6511C
	public Vector3Int GetColorLandPosByWorldPos(Vector3 DIHJCOICFNB) { }

	// RVA: 0x6B6527C Offset: 0x6B6527C VA: 0x6B6527C
	public Vector3Int GetColorLandPosByIndex(int KPOPBJOJPNH) { }

	// RVA: 0x6B65418 Offset: 0x6B65418 VA: 0x6B65418
	public bool DrawByColorLandPos(Vector3Int MNGLOIOFPPB, int MOBHELPDBNJ) { }

	// RVA: 0x6B657D8 Offset: 0x6B657D8 VA: 0x6B657D8
	public void OnLocalPlayerEnter() { }

	// RVA: 0x6B64078 Offset: 0x6B64078 VA: 0x6B64078
	public void OnLocalPlayerLeave(bool OALPAAPEBPM = true) { }

	// RVA: 0x6B65A78 Offset: 0x6B65A78 VA: 0x6B65A78
	private void Update() { }

	// RVA: 0x6B65B30 Offset: 0x6B65B30 VA: 0x6B65B30
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct LIDJMEPKHGH // TypeDefIndex: 37272
{

	// Fields
	public byte MEKOIBDIFKI; // 0x0
	public byte HEGFLPNHKKN; // 0x1
	public byte IONPPNEOBIN; // 0x2

	// Methods

	// RVA: 0x6B65BB0 Offset: 0x6B65BB0 VA: 0x6B65BB0
	public void .ctor(byte ELODGGGIDLK, byte DBDDKHDHPBO, byte CNFHHCLDPJA) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HBMLIOBFEHG // TypeDefIndex: 37273
{

	// Fields
	private static byte[] CPLCENFKBCB; // 0x0
	private static object[] DLPHFAGPBJO; // 0x8
	private static ColorLandDrawHelper.LIDJMEPKHGH[] DKJGCAFMMJG; // 0x10

	// Properties
	private static int INKPONAHKMA { get; }
	private static int GIPPFHHKNHC { get; }
	private static int JNGLKCCPLOA { get; }
	private static int IONFLMEILPK { get; }

	// Methods

	// RVA: 0x6B65BD0 Offset: 0x6B65BD0 VA: 0x6B65BD0
	private static int KGHNFBENADP() { }

	// RVA: 0x6B65C74 Offset: 0x6B65C74 VA: 0x6B65C74
	private static int GDBGHOBAGFI() { }

	// RVA: 0x6B65D1C Offset: 0x6B65D1C VA: 0x6B65D1C
	private static int HEMLNBNBNIN() { }

	// RVA: 0x6B65DC4 Offset: 0x6B65DC4 VA: 0x6B65DC4
	private static int KEFFPCLFLKP() { }

	// RVA: 0x6B646C8 Offset: 0x6B646C8 VA: 0x6B646C8
	public static void BNADPKBHBPA() { }

	// RVA: 0x6B652EC Offset: 0x6B652EC VA: 0x6B652EC
	public static Vector3Int LANBIKHGAAE(int KPOPBJOJPNH) { }

	// RVA: 0x6B64358 Offset: 0x6B64358 VA: 0x6B64358
	public static void IOHEBJIHNHB() { }

	// RVA: 0x6B65678 Offset: 0x6B65678 VA: 0x6B65678
	public static byte DGBIFFAAPDD(int ELODGGGIDLK, int DBDDKHDHPBO, int CNFHHCLDPJA, int BONMDNLCPFF) { }

	// RVA: 0x6B65E64 Offset: 0x6B65E64 VA: 0x6B65E64
	public void .ctor() { }
}
