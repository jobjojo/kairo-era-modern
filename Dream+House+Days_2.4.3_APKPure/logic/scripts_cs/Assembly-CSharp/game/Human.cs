using data;
using java.io;
using java.util;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace game;

public class Human : IHuman
{
	private static AppData apdat_;

	public float x_;

	public float y_;

	public int h_;

	public float vx_;

	public float vy_;

	public int dir_;

	public int frame_;

	public int flag_;

	public const int FLAG_BATHROBE = 1;

	public const int FLAG_THROUGH = 2;

	public const int FLAG_SLIPPERS = 8;

	public const int FLAG_ALREADY_BED = 64;

	public const int FLAG_EXIT = 512;

	public const int FLAG_NEW_RESIDENT = 16384;

	public const int FLAG_KFAMILY = 32768;

	public const int FLAG_DOOR = 65536;

	public const int FLAG_HUTONN = 131072;

	public const int FLAG_RESERVE_REMOVE = 262144;

	public const int FLAG_RESERVE_INSPECTION = 524288;

	public const int FLAG_MARRIAGE_ENTER = 1048576;

	public const int FLAG_TALK_BABY_BED = 2097152;

	public const int FLAG_GRADUATION = 8388608;

	public const int FLAG_ENTER_SCHOOL = 16777216;

	public const int FLAG_ALREADY_CHALLENGE_JOB = 33554432;

	public const int FLAG_TITLE = 67108864;

	public const int FLAG_FIRST_CHARA = 134217728;

	public const int FLAG_BYE = 268435456;

	public const int FLAG_BAG = 536870912;

	public const int FLAG_WAKAMONO_TAIKYO_CHECK = 1073741824;

	public const int FLAG_WAKAGAERI = 16;

	public const int FLAG_ALREADY_WAKAGAERI = 32;

	public Building bed_;

	public Building visit_;

	public Human talk_;

	public bool draw_;

	public int visitTime_;

	public int addParameterType_;

	public int addParameterValue_;

	public int addParameterFrame_;

	public const int PARAM_TYPE_BRAIN = 0;

	public const int PARAM_TYPE_MOTION = 1;

	public const int PARAM_TYPE_TASTE = 2;

	public const int PARAM_TYPE_POPULAR = 3;

	public const int PARAM_TYPE_RESEARCH = 4;

	public const int PARAM_TYPE_SATISFACTION = 5;

	public const int PARAM_TYPE_HAPPY = 6;

	public const int PARAM_TYPE_SALARY = 7;

	public const int PARAM_TYPE_FIND_LOVER = 8;

	public const int PARAM_TYPE_SKINSHIP = 9;

	public const int PARAM_TYPE_USE_MONEY = 10;

	public const int PARAM_TYPE_FIND_HOBBY = 11;

	public const int PARAM_TYPE_END = 121;

	public const int STATE_NORMAL = 0;

	public const int STATE_HIDE = 1;

	public const int STATE_ROOM_IN = 3;

	public const int STATE_ROOM_OUT = 4;

	public const int STATE_CHANGE_CLOTHES = 6;

	public const int STATE_VISIT = 7;

	public const int STATE_BED = 8;

	public const int STATE_SLEEP = 9;

	public const int STATE_OUTSIDE = 15;

	public const int STATE_THROUGH_DOOR = 16;

	public const int STATE_REST = 19;

	public const int STATE_KYOROKYORO = 20;

	public const int STATE_TALK = 21;

	public const int STATE_BENCH_TALK = 22;

	public const int STATE_BENCH_TALK_WAIT = 23;

	public const int STATE_VENDING_TALK = 24;

	public new int state_;

	public int fukidashiTime_;

	public int fukidashiTimeMax_;

	public int fukidashiNo_;

	public const int FUKIDASHI_HEIGHT = 2;

	public const int DIR_UP = 0;

	public const int DIR_RIGHT = 1;

	public const int DIR_DOWN = 2;

	public const int DIR_LEFT = 3;

	private int positionIndex_;

	private int positionListNum_;

	private float[][] positionList_;

	public int queueModelId_;

	public int queueType_;

	public int queueXi_;

	public int queueYi_;

	public int queueDirection_;

	public int queueIndex_;

	public const int QUEUETYPE_ROOM_ENTER = 0;

	public const int QUEUETYPE_ROOM_EXIT = 1;

	public const int QUEUETYPE_VISIT = 2;

	public const int QUEUETYPE_DOOR = 3;

	public const int QUEUETYPE_REST = 4;

	public const int QUEUETYPE_HUTON = 5;

	public const int QUEUETYPE_RETURN_EXIT = 6;

	public const int QUEUETYPE_KYOROKYORO = 7;

	public const int QUEUETYPE_TALK = 8;

	public const int QUEUETYPE_BENCH_TALK = 9;

	public int[] lastOnMapChip_;

	public int[][] paintInfo_;

	public int paintNum_;

	public int headCenterX_;

	public int headTopY_;

	public const float DEFAULT_SPEED = 2.23f;

	public static readonly float ONESTEP_MOVE_FRAMES;

	public const int SCR_MOVE = 0;

	public const int SCR_MOVE_STEP = 1;

	public const int SCR_MOVE_ROUTE = 2;

	public const int SCR_ROTATE = 3;

	public const int SCR_STATE = 4;

	public const int SCR_REMOVE = 5;

	public const int SCR_WAIT = 6;

	public const int SCR_ANIMATION = 7;

	public const int SCR_FUKIDASHI = 8;

	public const int SCR_PICK = 9;

	public const int SCR_PUT = 10;

	public const int SCR_QUEUE = 11;

	public const int SCR_RETURN = 12;

	public const int SCR_CHARA_STATE = 13;

	public const int SCR_EVENT = 14;

	public const int SCR_FLAG = 15;

	public const int SCR_FLAG_ON = 16;

	public const int SCR_FLAG_OFF = 17;

	public const int SCR_RECEPTION = 18;

	public const int SCR_CLEAR_QUEUE = 19;

	public const int SCR_IDLE = 20;

	public const int SCR_ENTER_ROOM = 21;

	public const int SCR_RETURN_EXIT = 22;

	public const int SCR_ESTIMATION = 23;

	public const int SCR_SCRIPT_BIND = 24;

	public const int SCR_ACTION = 25;

	public const int SCR_OPEN_DOOR = 26;

	public const int SCR_CLOSE_DOOR = 27;

	public const int SCR_EXIT_ROOM = 28;

	public const int SCR_CHECK_CLOSE_DOOR = 29;

	public const int SCR_CHECK_OPEN_DOOR = 30;

	public const int SCR_DEQUEUE_DOOR = 32;

	public const int SCR_DEQUEUE_VISIT = 33;

	public FastVector script_;

	private int overwriteSeb_;

	private int insertScriptIndex_;

	public Room room_;

	public FastVector route_;

	public MapChip next_;

	public MapChip nextReserve_;

	public int targetDir_;

	public int targetModelId_;

	public MapChip targetChip_;

	public int actTaskId_;

	public FastVector actionItemStack_;

	public int satisfaction_;

	public int searchCount_;

	public FastVector searchedBlocks_;

	public Human partner_;

	public IHuman father_;

	public IHuman mother_;

	public Human[] children_;

	public int course_;

	public int job_;

	public int jobWish_;

	public int hobby_;

	public int title_;

	public int happy_;

	public int stamina_;

	public int[] hobbies_;

	public const int HOBBY_UNFINDED = -1;

	public const int HOBBY_FINDED = 0;

	public int returnHour_;

	public int outPlace_;

	public int targetHuman_;

	public int outGauge_;

	public int marriageYear_;

	public int marriageSeason_;

	public int intoYear_;

	public int intoSeason_;

	public FastVector consultation_;

	public int[] consultationRecords_;

	private int deserializeBed_;

	private int deserializeVisit_;

	private int deserializeTalk_;

	private int deserializeRoom_;

	private FastVector deserializeHumans_;

	private const int DESERIALIZE_PARTNER = 0;

	private const int DESERIALIZE_FATHER = 1;

	private const int DESERIALIZE_MOTHER = 2;

	private const int DESERIALIZE_CHILD = 3;

	private const int DESERIALIZE_LOVER = 4;

	private int[] moveStart_tmp;

	private static readonly int[][] D;

	private static Vector _way;

	private static Vector _lines;

	public override void Serialize(OutputStream os)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}

	public void Deserialize2()
	{
	}

	public void RecordPosition()
	{
	}

	public int GetDrawX()
	{
		return 0;
	}

	public int GetDrawY()
	{
		return 0;
	}

	public Human()
	{
	}

	public Human(int type, int charaIndex)
	{
	}

	private void _init()
	{
	}

	public void MakeLovers()
	{
	}

	public void Script()
	{
	}

	public void Update()
	{
	}

	public void UpdateParameter()
	{
	}

	public void Control(int index)
	{
	}

	private void ParameterUp(Building visit, ActionTask actTask)
	{
	}

	public bool Action()
	{
		return false;
	}

	public void RemoveCurrentAction()
	{
	}

	public bool VisitEnd()
	{
		return false;
	}

	public object[] DecideActionChip(ActionTask task)
	{
		return null;
	}

	public int[] GetBoundingRect()
	{
		return null;
	}

	public void UpdatePaintInfo(int offsetX, int offsetY, int left, int top)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int seb, int frame)
	{
	}

	public bool Visible()
	{
		return false;
	}

	public void ChangeState(int state)
	{
	}

	public void ClearScript()
	{
	}

	public void AddCommandMove(int x, int y, int rapid)
	{
	}

	public void AddCommandMove(int[] pos, int rapid)
	{
	}

	public void AddCommandMoveStep(int x, int y, int rapid, bool side)
	{
	}

	public void AddCommandMoveStep(int x, int y, int rapid)
	{
	}

	public void AddCommandMoveRoute(int x, int y, int rapid, int offset, int toXi, int toYi)
	{
	}

	public void AddCommandMoveRoute(int[] pos, int rapid, int offset, int toXi, int toYi)
	{
	}

	public void AddCommandState(int state)
	{
	}

	public void AddCommandRemove()
	{
	}

	public void AddCommandWait(int wait, bool stopAnimation)
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	public void AddCommandRotate(int dir)
	{
	}

	public void AddCommandAnimation(int seb, int frame, int count)
	{
	}

	public void AddCommandFukidashi(int fukidashiNo, int time)
	{
	}

	public void AddCommandPick()
	{
	}

	public void AddCommandPut()
	{
	}

	public void AddCommandQueue(int[] pos, int time)
	{
	}

	public void AddCommandReturn()
	{
	}

	public void AddCommandCharaState(int state)
	{
	}

	public void AddCommandEvent(int evtId)
	{
	}

	public void AddCommandFlag(int flag)
	{
	}

	public void AddCommandFlagOn(int bits)
	{
	}

	public void AddCommandFlagOff(int bits)
	{
	}

	public void AddCommandReception()
	{
	}

	public void AddCommandClearQueue()
	{
	}

	public void AddCommandIdle()
	{
	}

	public void AddCommandEnterRoom()
	{
	}

	public void AddCommandExitRoom()
	{
	}

	public void AddCommandReturnExit()
	{
	}

	public void AddCommandEstimation()
	{
	}

	public void AddCommandCheckCloseDoor()
	{
	}

	public void AddCommandCheckOpenDoor()
	{
	}

	public void AddCommandScriptBind(int[] script)
	{
	}

	public void AddCommandAction()
	{
	}

	public void AddCommandOpenDoor(int xi, int yi, int dir)
	{
	}

	public void AddCommandCloseDoor(int xi, int yi, int dir)
	{
	}

	public void AddCommandDequeue()
	{
	}

	public void AddCommand(int[] script)
	{
	}

	public bool Move(int x, int y, float rapid)
	{
		return false;
	}

	public bool Move(float x, float y, int h, float rapid)
	{
		return false;
	}

	public int GetDirect(int x1, int y1, int x2, int y2)
	{
		return 0;
	}

	public void AddMoveCommand(int x1, int y1, int x2, int y2, int rapid, bool side)
	{
	}

	public int[] GetFirstScript()
	{
		return null;
	}

	public int SearchScript(int id)
	{
		return 0;
	}

	public int[] MoveStart(int x, int y, int rapid, bool justStop, int offset, int toXi, int toYi)
	{
		return null;
	}

	public void ExitRoom()
	{
	}

	public void ExitRoom(bool clearScript)
	{
	}

	public void ReturnExit()
	{
	}

	public void ReturnExit(bool clearScript)
	{
	}

	public void Smooth(Vector lines)
	{
	}

	public void SetQueue(int type, int modelId, int xi, int yi, int offset)
	{
	}

	public void SetQueue(int type, int modelId, int xi, int yi, int offset, int waitTime)
	{
	}

	public int[] GetVisitPos(int modelId, int xi, int yi)
	{
		return null;
	}

	public void ClearQueue()
	{
	}

	private void ReturnQueue(bool timeout)
	{
	}

	private void ArriveQueue()
	{
	}

	public float GetMoveSpeed()
	{
		return 0f;
	}

	public void SetFukidashi(int id, int time)
	{
	}

	public void AddParameterBrain(int value)
	{
	}

	public void AddParameterTaste(int value)
	{
	}

	public void AddParameterMotion(int value)
	{
	}

	public void AddParameterPopular(int value)
	{
	}

	public void AddParameterResearch(int value)
	{
	}

	public void AddParameterHappy(int value)
	{
	}

	public void AddParameterSatisfaction(int value)
	{
	}

	public int ParameterUp(Building building, ActionTask actItem, int type)
	{
		return 0;
	}

	public int GetParameter(int type)
	{
		return 0;
	}

	public int UpdateBrain(Building building)
	{
		return 0;
	}

	public int UpdateTaste(Building building)
	{
		return 0;
	}

	public int UpdateMotion(Building building)
	{
		return 0;
	}

	public int UpdatePopular(Building building)
	{
		return 0;
	}

	public int UpdateResearch(Building building, ActionTask actItem)
	{
		return 0;
	}

	public int UpdateHappy(Building building)
	{
		return 0;
	}

	public int GetParameterUpResearch(Building building, ActionTask actTask)
	{
		return 0;
	}

	public int GetParameterUpHappy(Building building)
	{
		return 0;
	}

	public int GetParameterUpBrain(Building building)
	{
		return 0;
	}

	public int GetParameterUpTaste(Building building)
	{
		return 0;
	}

	public int GetParameterUpMotion(Building building)
	{
		return 0;
	}

	public int GetParameterUpPopular(Building building)
	{
		return 0;
	}

	public int GetCharge(Building building)
	{
		return 0;
	}

	public void ClothingCommand(int on, int off)
	{
	}

	public int PayMoney(int money)
	{
		return 0;
	}

	public int GetLastQueueIndex(int xi, int yi, int type, int modelId, int targetDir)
	{
		return 0;
	}

	public bool Appear()
	{
		return false;
	}

	public void UpdatePropose()
	{
	}

	public void UpdateBabyPosition()
	{
	}

	public FastVector SearchRoute(int[][][] nodeMap, int fromXi, int fromYi, int toXi, int toYi, int type, ChipModel model)
	{
		return null;
	}

	public JobData GetJob()
	{
		return null;
	}

	public bool CheckSameTargetMapChip(MapChip mc)
	{
		return false;
	}

	private MapChip GetRandomChip()
	{
		return null;
	}

	private MapChip GetRandomChipSleep()
	{
		return null;
	}

	private MapChip GetRandomChipInspection(Room.Block block)
	{
		return null;
	}

	private void InitInspection()
	{
	}

	public void RecoveryStamina()
	{
	}

	private void WakeUp(int hour)
	{
	}

	private void _wakeUp()
	{
	}

	public int GetBrain()
	{
		return 0;
	}

	public int GetBrain(bool bonus)
	{
		return 0;
	}

	public int GetBonusBrain()
	{
		return 0;
	}

	public int GetTaste()
	{
		return 0;
	}

	public int GetTaste(bool bonus)
	{
		return 0;
	}

	public int GetBonusTaste()
	{
		return 0;
	}

	public int GetMotion()
	{
		return 0;
	}

	public int GetMotion(bool bonus)
	{
		return 0;
	}

	public int GetBonusMotion()
	{
		return 0;
	}

	public int GetPopular()
	{
		return 0;
	}

	public int GetPopular(bool bonus)
	{
		return 0;
	}

	public int GetBonusPopular()
	{
		return 0;
	}

	public bool IsBedTime(int hour)
	{
		return false;
	}

	public int AddStamina(int add)
	{
		return 0;
	}

	public int SubStamina(int sub)
	{
		return 0;
	}

	public int AddAge(int add)
	{
		return 0;
	}

	public void ChangeYouzi()
	{
	}

	public void UpdateOutGauge(Building building)
	{
	}

	public Human CreateBaby()
	{
		return null;
	}

	public void IntoRoom(Room room)
	{
	}

	public void Marriage(IHuman src)
	{
	}

	public int GetIntoYearCount()
	{
		return 0;
	}

	public void UpdateStamina(Building building)
	{
	}

	public int GetHobbyCount()
	{
		return 0;
	}

	public void FindHobby(int hobby)
	{
	}

	public void UpdateHobby(Building building)
	{
	}

	public void UpdateHobby(int hobby, int add)
	{
	}

	public void FindJob(int job)
	{
	}

	public void GraduateSchool()
	{
	}

	public void GraduateSchool(bool load)
	{
	}

	public void AddBrain(int add)
	{
	}

	public void AddTaste(int add)
	{
	}

	public void AddMotion(int add)
	{
	}

	public void AddPopular(int add)
	{
	}

	public int GetLoverFindCount()
	{
		return 0;
	}

	public void UpdateCloth()
	{
	}

	public void ChangeJob(int job)
	{
	}

	public int AddMoney(int add)
	{
		return 0;
	}

	public int SubMoney(int sub)
	{
		return 0;
	}

	public void AddConsultation(Consultation consul)
	{
	}

	public void UpdateTitleConsul()
	{
	}

	public void LeaveReserve()
	{
	}

	public void SetTargetModelId(int modelId)
	{
	}

	public int GetSalary()
	{
		return 0;
	}

	public int GetBonus()
	{
		return 0;
	}

	public static Human CloneInstance(Human src)
	{
		return null;
	}

	public void UpdateProposeConsul()
	{
	}
}
