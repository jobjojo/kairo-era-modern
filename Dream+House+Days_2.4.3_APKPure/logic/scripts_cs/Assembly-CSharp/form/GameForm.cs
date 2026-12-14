using data;
using game;
using java.util;
using kairo.unity.graphics;
using kairo.unity.m3d4.util3d;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace form;

public class GameForm : MyFormBase
{
	private const int DEPTH_PLUS = 10;

	private new AppData apdat_;

	private new Canvas canvas_;

	private new FormManager formMan_;

	public const int STATE_MAIN = 0;

	public const int STATE_BUILD = 1;

	public const int STATE_DESTRUCT = 2;

	public const int STATE_CATCH = 3;

	public const int STATE_BUILD_FLOOR = 4;

	public const int STATE_DESTRUCT_WALL = 5;

	public const int STATE_BUILD_DOOR = 6;

	public const int STATE_BUILD_WALL_DECO = 7;

	public const int STATE_CHANGE_CHIP = 8;

	public const int STATE_ENLARGE = 9;

	public const int STATE_CHANGE_ROOM = 10;

	public const int STATE_ZENTAI = 11;

	public const int STATE_SELECT_ROOM = 12;

	public const int STATE_SCREEN_SHOT = 13;

	public int state_;

	private static readonly int[][] softLabels_;

	public const int BOTTOM_INFO_BAR = 22;

	public const int VIEW_X = 0;

	public const int VIEW_Y = 25;

	public static int VIEW_W;

	public static int VIEW_H;

	private int buildNo_;

	private bool[][] buildPermissions_;

	private int constructBlinkWait_;

	public int buildEffectX_;

	public int buildEffectY_;

	public int buildEffectWait_;

	private new SubForm dialog_;

	private SubForm menu_;

	private int frame_;

	private int camX_;

	private int camY_;

	private int qCamX_;

	private int qCamY_;

	private int destructRoadModel_;

	private int buildRoadStartX_;

	private int buildRoadStartY_;

	private int oldScreenWidth_;

	private int oldScreenHeight_;

	public int buildRotate_;

	private MapChip changeChip_;

	private const int CURSOR_HIDE_WAIT = 40;

	private int cursorPressCnt_;

	private int cursorHideWait_;

	private const int WALL_HIDE_WAIT = 200;

	private int wallHideWait_;

	public Human focus_;

	public bool trackingFocus_;

	private int focusWait_;

	private Vector list_;

	public Human catchHuman_;

	public MapChip catchMapChip_;

	private int catchFrame_;

	private int catchStartCursorX_;

	private int catchStartCursorY_;

	private int purchaseLotWidth_;

	private int purchaseLotHeight_;

	public const int SCR_EVENT = 0;

	public const int SCR_WAIT = 1;

	public const int SCR_SCENE = 2;

	public const int SCR_SPECIAL = 3;

	public Vector script_;

	public bool sceneMode_;

	public bool stop_;

	private int errFunc_;

	private int errLine_;

	public new int result_;

	public int offYear_;

	public int offSeason_;

	public int offHour_;

	public int offMinute_;

	public int offTimeZone_;

	public int offDay_;

	public int offAMPM_;

	public int offSignal_;

	public long offMoney_;

	public int timeZoneFrame_;

	public int roomInfoFrame_;

	public int rotateFrame_;

	public int charaFocusFrame_;

	internal Human preFocus_;

	public int roomInfoFrame2_;

	private int comfortableFrame_;

	private int comfortablePre_;

	private Room comfortableRoom_;

	private int cursorStoreX_;

	private int cursorStoreY_;

	public const int DLGID_TESTLIMIT = 100;

	public bool drawWallFlag_;

	public int anotationHideFrame_;

	public float cursorAccel_;

	public static bool playBonusCheck_;

	private MapGroupData groupData_;

	public Human selHuman_;

	public int scale_;

	public int pinchScaleValue_;

	public const int PINCH_SACLE_PADDING = 40;

	private Offscreen imgOffScreen_;

	private bool resetOffscreen_;

	public bool buildTrackX_;

	public bool buildTrachY_;

	public bool isBuildTrack_;

	public int buildDownX_;

	public int buildDownY_;

	public bool buildLock_;

	public int touchBuildDragFrame_;

	public bool touchSkip_;

	private bool touchCursorRevision_;

	public bool autoSave_;

	private int oldGameWidth_;

	private int oldGameHeight_;

	public int tmpBuildCategory_;

	public int tmpBuildScrollValue_;

	public int tmpBuildScrollMax_;

	public int tmpBuildSelect_;

	private int alphaPassage_;

	private int alphaOutside_;

	public bool captured_;

	public bool noBabyBedEventFlg;

	internal long lastKeyTime_;

	internal long diffKeyTime_;

	internal bool marketCheck_;

	private int[] getCurCellLocation_tmp;

	private int[] getScaleRange_tmp;

	internal Vector3D touchCameraSpeed_;

	internal Vector3D touchCameraDecimal_;

	internal FastVector touchCameraPoint_;

	internal bool touchDragCamera_;

	internal bool touchBuildDrag_;

	private long nextTime_;

	private int fpsCount_;

	private int skipFps_;

	private int fpsAveFocus_;

	private int[] fpsAve_;

	private bool frameSkip_;

	private int aveFps_;

	private int skipCount_;

	private int frameSkipCount_;

	private int[] frameSkipList_;

	public override string ToString()
	{
		return null;
	}

	public GameForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public void ResetOffscreen()
	{
	}

	public void ResetOffscreenImage()
	{
	}

	private bool StaticRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private bool DynamicRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public void MakeZSortMain()
	{
	}

	private void GetLayout(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	public void InitOffscreen()
	{
	}

	public int[] GetFirstScript()
	{
		return null;
	}

	public void ClearScript()
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	public void AddCommandEvent(int evtId)
	{
	}

	public void AddCommandScene(int on)
	{
	}

	public void AddCommandSpecial(int[] arg)
	{
	}

	public void Script()
	{
	}

	public override bool Update()
	{
		return false;
	}

	public void SetCursor(int x, int y)
	{
	}

	private bool _update(int frameCount)
	{
		return false;
	}

	private int GetBuildWallDecoFrame(MapChip mc, ChipModel model, int rotate)
	{
		return 0;
	}

	private void UpdateEffectComfortable(MapChip mc)
	{
	}

	private void RecordCurCellRoom()
	{
	}

	private void RecordCurCellRoom(bool force)
	{
	}

	private bool BuildDoor(int xi, int yi)
	{
		return false;
	}

	private bool DestructDoor(int xi, int yi)
	{
		return false;
	}

	private void UpdateBuildRotate(int model)
	{
	}

	public bool MoveCursor()
	{
		return false;
	}

	public void UpdateOffscreenTopBar(Graphics g)
	{
	}

	public void UpdateOffscreen()
	{
	}

	public int GetMapChipDepth(ChipModel model, int xii, int yii, int frame)
	{
		return 0;
	}

	public override void Draw(Graphics g)
	{
	}

	public void _draw(Graphics g)
	{
	}

	private void InsertMapChipObject(int left, int right, int top, int bottom, MapChip selChip)
	{
	}

	private void _draw2(Graphics g)
	{
	}

	private void DrwaBuildModel(Graphics g, int[] curCelPos, int offX, int offY, MapChip selChip)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public void ChangeState(int state)
	{
	}

	public new void SetSoftLabel(string left, string right, string soft3 = null, string soft4 = null)
	{
	}

	public void SetStateSoftLabel(int state)
	{
	}

	public void DrawPlainInfo(Graphics g)
	{
	}

	public void ProgressTime(int add, int frameCount)
	{
	}

	private void Appear()
	{
	}

	public bool ChangeRoomMode(Room room)
	{
		return false;
	}

	public bool ChangeRoomMode(Human h)
	{
		return false;
	}

	public bool BuildMode(int no)
	{
		return false;
	}

	public bool BuildMode(int no, int buildCategory, int select, int scrollValue, int scrollMax)
	{
		return false;
	}

	private void SetupBuildPermission(int buildId)
	{
	}

	public bool DestructMode()
	{
		return false;
	}

	public bool DestructWallMode()
	{
		return false;
	}

	public bool ChangeChipMode()
	{
		return false;
	}

	private void UpdateChangeChipPermission()
	{
	}

	public bool BuildDoorMode(int buildNo, Vector wallList)
	{
		return false;
	}

	public bool BuildDoorMode(int buildNo, Vector wallList, int buildCategory, int select, int scrollValue, int scrollMax)
	{
		return false;
	}

	public bool BuildWallDecoMode(int buildNo)
	{
		return false;
	}

	public bool BuildWallDecoMode(int buildNo, int buildCategory, int select, int scrollValue, int scrollMax)
	{
		return false;
	}

	private void SetupBuildWallDecoPermission(int buildNo)
	{
	}

	public int[] GetCurCellLocation()
	{
		return null;
	}

	public Vector GetBuildFloorList()
	{
		return null;
	}

	public int GetBuildFloorPrice(int modelNo)
	{
		return 0;
	}

	public int GetDestructFloorPrice(int modelNo)
	{
		return 0;
	}

	public void BuildBefore()
	{
	}

	public void BuildAfter()
	{
	}

	public void StartCatch(Human human)
	{
	}

	public void StartCatch(MapChip mc)
	{
	}

	public int GetSpecialRotate(int buildNo)
	{
		return 0;
	}

	public int GetSpecialRotateFrame(int buildNo, int frame)
	{
		return 0;
	}

	public void Enlarge(MapGroupData data)
	{
	}

	public void DrawMap(Graphics g)
	{
	}

	private int[] GetScaleRange()
	{
		return null;
	}

	private int GetScaleMin()
	{
		return 0;
	}

	private int GetScaleMax()
	{
		return 0;
	}

	private void SetScale(int scale)
	{
	}

	public int GetGameWidth()
	{
		return 0;
	}

	public int GetGameHeight()
	{
		return 0;
	}

	public void SetCameraPosition(int x, int y)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	public MapChip GetBuildRoadLast()
	{
		return null;
	}

	public int[] GetBuildRoadLastLocation()
	{
		return null;
	}

	private bool CheckTouchCell(int xi, int yi, int tx, int ty)
	{
		return false;
	}

	public void StartCatch2(MapChip mc)
	{
	}

	public int GetGameViewBottom()
	{
		return 0;
	}

	public int GetViewOffsetX()
	{
		return 0;
	}

	public int GetViewOffsetY()
	{
		return 0;
	}

	public void NewGame()
	{
	}

	public void InitFpsBoost()
	{
	}

	public int GetFpsSkipNum()
	{
		return 0;
	}

	public bool CheckFpsBoost()
	{
		return false;
	}

	public static void ArrayChange(int[] list, int index1, int index2)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public void UpdateNotifyValue()
	{
	}

	private void BackToBuildSelect()
	{
	}

	public bool StartDialogNoMoney(int needMoney)
	{
		return false;
	}
}
