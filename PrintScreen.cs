using System;
using System.Collections.Generic;
using System.Text;

//아크라이트 공성전차
//시즈모드를 하고 난 뒤에 기능이 좀 바뀝니다
//공격
//퉁퉁포		=> 스플래시데미지
//이동
//있었는데	=> 없었습니다
//기능을 자유롭게 바꿀 수 있는 친구!
//홀드 => 공격
//공격이라는 기능(함수) => Function
//어떤 매개변수가 들어갈 수 있을까?
//공격명령(대상)
//위치사수명령() => 얘네 둘은 "모양"이 다르잖아요! => 바꾸기가.. 애매함!
//함수라는 것은 반환값과 매개변수를 가지고 "모양"을 생각해볼 수 있는데
//이 "모양"만 똑같으면 바꾸는 건 가능하다!
//공격의 모양 : 공격명령(대상)
//시즈탱크.공격 = 퉁퉁포;
//시즈탱크.공격(드라군)
//시즈탱크.공격 = 시즈모드;
//시즈탱크.공격(드라군)
//컴퓨터한테 함수의 "모양"을 미리 알려줄 수 있구나!
//제 롤 실력이 아이언
//제 기능은 아이언 유저인 거죠!
//제 계정이 있습니다. 제 계정이 아이언인 건가
//탑재된 기능을 좀.. 교체할 수는 없을까요?
//제 계정은 "다이아" 였으면 좋겠다고 생각할 수도 있잖아요?
//계정에다가 다른 기능을 탑재 시키는 것 => "대리"
//대리를 뛴다 => 대리자 => delegate => 델리게이트
//함수는 어떻게 만들었는지 기억하시나요?

//       반환값 이름                    (매개변수)
delegate void MainScreenDrawingFunction();
//메인화면을 그리는 함수는 이렇게 생겼을 거야
delegate void OptionDrawingFunction(ref int select);
//선택지를 그리는 함수는 이렇게 생겼을 거야
delegate void InputFunction(CSProject2.PrintScreen.조작키 입력된키, ref int select);
//입력을 받는 함수는 이렇게 생겼을 거야

// 스타크래프트 닉네임 => 바코드
// Il|: IlIlIll1
// ㅇoO0
// 이런 거 전부 구분해주는 폰트 : Consolas
// 
namespace CSProject2
{
	internal class PrintScreen
	{
		//문장 한줄일지도? 몰?름
		//저장하는 공간! 을 만드는 방법!
		//뭘 저장하려고 하는지/ 무슨 이름으로 부를 것인지
		//   자료의 형태
		//	  자료형
		static string? 이름; //멤버 변수
		static string? 클래스;

		static int 마스터 = 70;
		static int 배경음 = 70;
		static int 효과음 = 70;

		static int index = 0;

		static MainScreenDrawingFunction 본문그리기		= ShowTitle;
		static OptionDrawingFunction	 선택지그리기		= 나는타이틀메뉴를그려주는것을해버려;
		static InputFunction			 입력받기		= 타이틀입력;

		static void 타이틀화면으로()
		{
			본문그리기	= ShowTitle;
			선택지그리기	= 나는타이틀메뉴를그려주는것을해버려;
			입력받기		= 타이틀입력;
		}

		static void 환경설정화면으로()
		{
			본문그리기	= ShowOption;
			선택지그리기	= OptionMenu;
			입력받기		= OptionInput;
		}

		static void 소리설정화면으로()
		{
			본문그리기	= ShowSound;
			선택지그리기	= SoundMenu;
			입력받기		= SoundInput;
		}

		//그리기!
		//텍스쳐		: 그림 파일
		//스프라이트 : 게임에 넣을 수 있도록 정제된 이미지
		//Sprite Renderer	: 그림을 그리기
		//메시 : 3D 오브젝트
		//Mesh Renderer		: 3D를 그리기
		public static void Render()
		{
			본문그리기();								// 본문을 그리는 방법!
			선택지그리기(ref index); // 선택지를 그리는 방법!
		}

		public static void Input(조작키 입력된키)
		{
			입력받기(입력된키, ref index);				// 입력을 받는 방법!
		}

		//프로그래밍에서 이름을 지을 때에
		//띄어쓰기가 안되니까 대신 => _를 쓰거나 
		//스페이스로 띄어쓰기를 하는 게 아니라 => Shift로 띄어쓰기를 한다!
		//캐릭터생성
		//캐릭터쌩성? 대문자가 안돼..
		//캐릭터_생성
		//마우스를 올리면 진명이 나옴 => 얘를 사용하려면 진명이 있어야 함!
		//public  : 공공의   << 누구든지 나에게 부탁할 수 있다!
		//private : 개인적인 << 남이 나한테 감히 명령으로 할 수 없는 것
		//			모든 기능에 기본 탑재!
		public static void ShowTitle()
		{
			//Background : 배경
			//배경 색깔!
			//Foreground : 앞면 => 글자
			//콘솔의        앞면색상은 콘솔색상에
			//Console => 제어판
			//Write => 글을 적다
			//Line => 한 줄
			//제어판에 글을 한 줄 적다
			//		의
			//		.
			//몬스터.공격(대상) 몬스터의 공격!
			녹색();
			Console.WriteLine("==============================");
			노랑();
			//한 줄 : Line => 없애보기!
			Console.Write	 ("         MY ");
			빨강();
			Console.Write	 ("FIRST ");
			파랑();
			Console.WriteLine("GAME        ");
			녹색();
			Console.WriteLine("==============================");
			색깔초기화();
		}

		//절대로 머리통과 몸통을 별개로 취급하지 않기!
		//참수를 하지 않기!
		static void ShowOption()
		{
			녹색();
			Console.WriteLine("Option"); 
			Console.WriteLine("==============================");
			색깔초기화();
		}
		static void OptionMenu(ref int select)
		{
			반짝한줄("[GamePlays]"		,	select,		0);
			반짝한줄("[Inputs]"			,	select,		1);
			반짝한줄("[Graphics]"		,	select,		2);
			반짝한줄("[Sounds]"			,	select,		3);
			반짝한줄("[Miscellaneous]"	,	select,		4);
			녹색();
			Console.WriteLine("------------------------------");
			색깔초기화();
			반짝한줄("Exit"				,	select,		5);
		}
		static void OptionInput(조작키 입력된키, ref int select)
		{
			bool 계속해야하는거니;

			계속해야하는거니 = 방향키(입력된키, ref select, 5);

			if (!계속해야하는거니)
			{
				//현재 선택된 select에 따라서 다른 행동을 해야 한다!
				switch (select)
				{
					case 0:
						break;
					case 1:
						break;
					case 2:
						break;
					case 3:
						소리설정화면으로();
						break;
					case 4:
						break;
					case 5:
						select = 1;
						타이틀화면으로();
						break;
					default:
						break;
				}
			}
		}

		//switch(value) => value에 따라 "기능"을 다르게
		//(value)switch => value에 따라 "값"을 다르게
		static string Gauge(int value) => value switch
		{
			<= 0  =>	"□□□□□□□□□□",
			   1  =>	"■□□□□□□□□□",
			   2  =>	"■■□□□□□□□□",
			   3  =>	"■■■□□□□□□□",
			   4  =>	"■■■■□□□□□□",
			   5  =>	"■■■■■□□□□□",
			   6  =>	"■■■■■■□□□□",
			   7  =>	"■■■■■■■□□□",
			   8  =>	"■■■■■■■■□□",
			   9  =>	"■■■■■■■■■□",
			>= 10 =>	"■■■■■■■■■■",
		};

		//static string Gauge(int value)
		//{
		//	switch(value)
		//	{
		//		case <= 0:   return "□□□□□□□□□□";
		//		case 1 :     return "■□□□□□□□□□";
		//		case 2 :     return "■■□□□□□□□□";
		//		case 3 :     return "■■■□□□□□□□";
		//		case 4 :     return "■■■■□□□□□□";
		//		case 5 :     return "■■■■■□□□□□";
		//		case 6 :     return "■■■■■■□□□□";
		//		case 7 :     return "■■■■■■■□□□";
		//		case 8 :     return "■■■■■■■■□□";
		//		case 9 :     return "■■■■■■■■■□";
		//		case >= 10 : return "■■■■■■■■■■";
		//	};
		//}

		static void ShowSound()
		{
			녹색();
			Console.WriteLine("Option");
			Console.WriteLine("------------------------------");
			노랑();
			Console.WriteLine("Sounds");
			녹색();
			Console.WriteLine("==============================");
			색깔초기화();
		}
		static void SoundMenu(ref int select)
		{
			노랑();
			Console.WriteLine("[Volume]");
			녹색();
			Console.WriteLine("------------------------------");
			반짝한줄($"Master:	◁	{마스터}%	▷",	select, 0);
			반짝한줄($"BGM   :	◁	{배경음}%	▷",	select, 1);
			반짝한줄($"SFX   :	◁	{효과음}%	▷",	select, 2);
			녹색();
			Console.WriteLine("------------------------------");
			노랑();
			Console.WriteLine("[Announce]");
			녹색();
			Console.WriteLine("------------------------------");
			반짝한줄("Type",			select, 3);
			녹색();
			Console.WriteLine("------------------------------");
			색깔초기화();
			반짝한줄("Exit",			select, 4);
		}

		static void SoundInput(조작키 입력된키, ref int select)
		{
			switch(입력된키)
			{
				case 조작키.좌:
					switch(select)
					{
						case 0: 마스터--; break;
						case 1: 배경음--; break;
						case 2: 효과음--; break;
					}
					break;
				case 조작키.우:
					switch (select)
					{
						case 0: 마스터++; break;
						case 1: 배경음++; break;
						case 2: 효과음++; break;
					}
					break;
			}
			//아래쪽은 원래 하고 있었던 그냥.. 위 아래 확인 누르는 거!
			if (!방향키(입력된키, ref select, 4))
			{
				//현재 선택된 select에 따라서 다른 행동을 해야 한다!
				switch (select)
				{
					case 3:
						break;
					case 4:
						select = 3;
						환경설정화면으로();
						break;
					default:
						break;
				}
			}
		}

		//자료형 : 어차피 컴퓨터 안에 있는 모든 것은 0과 1일 거고
		//		  0과 1의 뭉치를 어떻게 읽을 건지 선택한다
		//		  bool byte short int long float double string => 기본자료형!
		//		  이것 말고도 저희가 직접 만든 웬만한 모든 것들은 자료형으로 쓸 수 있습니다
		//		  개념을 만들어 놓는 것들 enum class struct 
		//		  내부 요소를 제가 설명해놓는 모든 것들은 => 자료형으로 저장할 수 있습니다
		//		  함수도 자료형으로 저장할 수 있음

		//나열하다! enumerate
		//컴퓨터는 숫자로 읽고, 나는 글자로 읽을 수 있도록
		//글자를 숫자에 매핑해놓은 것!
		public enum 조작키
		{
			//enum에서 0부터시작하니까 많은 분들이 마이너스를 신경 안쓰시는데
			//enum은 int자료형이랑 똑같다! -2147483648 ~ 2146483647
			//가끔씩은 -1이 "문제 생김"이라고 표현하는 곳들도 많아요!
			_지정되지않은키 = -1,
			//컴퓨터가 봤을 때에는 숫자 x 45도 하면 각도가 됨!
			//인간은 그냥 글자 봄 => 양쪽이 모두 이득이다
			우, 우상, 상, 좌상, 좌, 좌하, 하, 우하,
			_방향키개수,

			_시스템키시작 = 1000, //enum은 숫자를 할당하는 거니까 여러분들이 직접 쓸 수도 있어요!
			확인, 취소, 
			메뉴,
			_시스템키끝,
			_시스템키개수 = _시스템키끝 - _시스템키시작 - 1, // 그냥 얘네들 전부 숫자니까 계산도 돼요!
		}

		//키를 눌렀을 때에 모든 키를 다 쓸 수 있는 건 아니고!
		//정해져 있는 키 중에 하나를 누를 거죠!
		//키를 받아서 구분해보기!
		public static 조작키 인풋키보드()
		{
			ConsoleKeyInfo 입력한키;
			입력한키 = Console.ReadKey();
			//입력한키안에 정보가 들어있어요!
			//입력한 키에 따라서 다른 행동을 할 수 있도록!
			//변경할 수 있도록 하기!
			//야구에서는 포지션이 있어요!
			//타자 <-> 투수 => 왼손이냐 오른손이냐가 좀 중요함!
			//상황에 따라서 타석을 바꾸는 경우
			//스위치 히터라고 합니다!
			//switch
			//머리통(조건)
			//{
			//	몸통
			//}
			//상황 => Case

			조작키 결과;

			//키 -> 어떤 기능에 해당하는지 연결했음!
			//A  -> B 연결하는 것 자체를 뭐라고 부르는지 아시나요?
			//매핑
			//키 매핑
			//switch(입력한키.Key)
			//{
			//	case ConsoleKey.UpArrow or ConsoleKey.W:
			//		결과 = 조작키.상;
			//		break;
			//	case ConsoleKey.DownArrow or ConsoleKey.S:
			//		결과 = 조작키.하;
			//		break;
			//	case ConsoleKey.LeftArrow or ConsoleKey.A:
			//		결과 = 조작키.좌;
			//		break;
			//	case ConsoleKey.RightArrow or ConsoleKey.D:
			//		결과 = 조작키.우;
			//		break;
			//	//				 	 또는!
			//	case ConsoleKey.Enter or ConsoleKey.Spacebar or ConsoleKey.Tab or ConsoleKey.Z:
			//		결과 = 조작키.확인;
			//		break;//각 케이스마다 브레이크를 밟아주셔야 다음칸으로 넘어가지 않아요!

			//	case ConsoleKey.Escape:
			//		결과 = 조작키.메뉴;
			//		break;

			//	case ConsoleKey.X:
			//		결과 = 조작키.취소;
			//		break;
			//}

			결과 = (입력한키.Key) switch
			{
				//				  또는!
				ConsoleKey.UpArrow or ConsoleKey.W											=> 조작키.상,
				ConsoleKey.DownArrow or ConsoleKey.S										=> 조작키.하,
				ConsoleKey.LeftArrow or ConsoleKey.A										=> 조작키.좌,
				ConsoleKey.RightArrow or ConsoleKey.D										=> 조작키.우,
				ConsoleKey.Enter or ConsoleKey.Spacebar or ConsoleKey.Tab or ConsoleKey.Z	=> 조작키.확인,
				ConsoleKey.Escape															=> 조작키.메뉴,
				ConsoleKey.X																=> 조작키.취소,
				_ => 조작키._지정되지않은키 //예외를 처리하기 위한 값!
				//무시 => 알빠임 연산자
			};

			return 결과;
		}


		//변할 수 있는 것이 있다!
		//어떨 때에는 이름, 어떨 때에는 클래스
		//변수 Variable => 뭘 써야 하는지는 알아야 함!
		// f(x)    = x * 2 + 3
		// f(1923) = 1923 * 2 + 3 = 3849 
		// f() = ??
		// 정보입력(인포)
		//					class에 넣었던 변수		  : 멤버변수 (Field)
		//					함수의 괄호에 넣어주는 변수 : 매개변수 (Parameter)
		//						=> 함수의 내용을 일부 치환해주기 위해 존재!
		//							이 함수의 내부에서만 사용할 수 있어요!
		//정보입력의 결과물은 내가 보내줄게!
		//밖에서 알아서 써! => 함수를 발동하고 나면 결과물의 종류를 알려주기!
		//입력된 문장을 결과물로 내줄 거임 => string
		//결과물로 "돌려준다" return 반환값!
		//가죽 호랑이()
		//이름 인간()
		static string? 정보입력(string 질문내용)
		{
			노랑();
			//f(x, z) = x + 2 * z + 3
			//Append		: 글에 덧붙이다
			//Concatenate	: 연결하다
			//string.Concat(질문내용, " : ")
			//함수니까 ㅎㅎ
			//사용하고 있는 모든 기능은 f(x) = x + 1 의 형태를 취한다!
			Console.Write(질문내용 + " : ");
			입력창색깔();
			//Script : 대본 (콤푸타)
			//만들고 있는 친구의 기준으로 생각하기!
			//WriteLine : 한줄 쓰기 (컴퓨터가)
			//ReadLine : 한줄 읽기 (컴퓨터가)
			//컴퓨터는 "사용자가 쓴 글"을 읽는 거니까!
			//내가 쓴 글은 언제나 존재하는가? 언제 썼지?
			//ReadLine에 도착하면 => 글을 쓸 수 있도록 컴퓨터가 입력 권한을 준다!
			//버그
			//~~했어야 했는데 ~~됐어 => 논리 오류 => 컴퓨터는 알바임?
			//버그가 나서 게임이 컴파일이 안됨 => 빨간 줄 => 구문 오류 => Syntax Error
			//												문제일까? => 요즘은 다 찾아줌
			//결과물을 안 받는다고 문제가 생기지는.. 애매함
			//구문 오류는 X
			//논리 오류는 가능성 있음

			//정보입력을 통해서 어디로 정보를 내보내주는가? 라고 하는 걸
			//딱 정할 수가 없다!
			//결과물도 목적지가 "변할 수 있다"
			//목적지를 제가 미리 적을 수 없으면 어떻게 해야 할까?
			//몬스터 때리는 기능을 만든다면 => 특정 몬스터를 대상으로 제작할 수는 X
			//2026년 12월 15일 3시 12분 28초에 마을 앞에 소환된 슬라임을 때리는 기능
			//게임을 만들면서 -> 섭종하는 타이밍까지 알아야 함 => 예언자예요?
			//잠깐동안 얘를 저장해놓을 공간이 필요해요!
			//				변수
			//변수는 기본적으로 { 안에 } 본인의 영토에서만 살아갈 수 있어요!
			//이 밖으로 못나가요!
			//이 친구가 영생을 살면 문제가 뭘까 => 다른 데에서 입력한 내용도 영생
			//									입력할 때마다 계속 늘어나요
			//지구가 더 이상 버티지 못할 거임 => 메모리 부족 사태 => 새 컴퓨터를 못사요 ㅜ
			//        V 이 친구는 어디 안에서만 살아갈 수 있을까?
			string? 입력한내용;
			입력한내용 = Console.ReadLine();
			색깔초기화();
			//계산이 끝났는데 뭐.. 더 잴 필요 있나요?
			//리턴을 하는 것 = 여기서 함수를 끝내겠다!
			//					답안을 입력하는 상황!
			return 입력한내용; //리턴을 하는 타이밍 = 계산이 끝나서 이거 받아!
		}

		//					앞쪽에 자주 바꿀 거 => 뒤쪽에는 일반적으로 계속 똑같이 쓸 거
		//								중요한 거
		//			반짝한줄(글자, 숫자, 숫자)
		static void 반짝한줄(string sentence, int selectedNumber, int highlightNumber)
		{
			//					escape sequence (그냥 글자가 아님!)
			//					\n : New Line (엔터)
			//					\b : Backspace (하나 지우기)
			//					\t : Tab (탭)
			//					\a : Alert (경고음)
			//					\' \" \\ : 프로그래밍에서 사용하는 기호를 글자로 쓰고 싶을 때
			//select가 0번이라면 시작하기에 불이 들어옴
			//조건을 넣어주기! select가 0번이라면 => 예 / 아니오
			//					    명제           참    거짓
			// 수의 범위
			// 크다			초과		A > B	>
			// 크거나 같다	이상		A ≥ B	>=
			// 같다					A = B	==
			// 작거나 같다	이하		A ≤ B	<=
			// 작다			미만		A < B	<
			// 같지 않다				A ≠ B	!=
			// not equal			not		!
			// if(조건) 내용
			// else         : if말고 다른 거
			//   선택된 숫자와      빛나는 숫자가 동일하면 빛나게
			if (selectedNumber == highlightNumber) 선택색깔();
			else								   색깔초기화();
			Console.WriteLine(sentence);
			색깔초기화();
		}

		// f(x) = x + 1
		// f(1) = 1 + 1 = 2
		// 매개변수에다가 뭔갈 넣으면 원본이 들어가는 것은 X
		// int a = 3;
		// int b = a;
		// b++;
		// 이 때의 b의 값은? 4
		// 이 때의 a의 값은? 3
		// 이 친구가 "참조"였으면 좋겠다
		//			Reference
		//					  원본을 그대로 가져가! => 이 안쪽에서 select를 바꾸면 원본도 바뀌어요!
		static void 나는타이틀메뉴를그려주는것을해버려(ref int select)
		{
			반짝한줄("[          시작하기          ]", select, 0);
			반짝한줄("[          환경설정          ]", select, 1);
			반짝한줄("[          게임종료          ]", select, 2);
		}

		//지금 보여주고 있는 페이지..
		//그건 어떻게 정해진 거죠?
		static void 타이틀입력(조작키 입력된키, ref int select)
		{
			bool 계속해야하는거니;

			계속해야하는거니 = 방향키(입력된키, ref select, 2);

			if(!계속해야하는거니) //확인을 눌렀다면!
			{
				//현재 선택된 select에 따라서 다른 행동을 해야 한다!
				switch(select)
				{
					case 0:
						break;
					case 1:
						select = 5;
						환경설정화면으로();
						break;
					case 2:
						break;
					default:
						break;
				}
			}
		}
		
		//여기에서는 이제 "위 아래로 움직임" 이라는 기능만 남았다!
		//그냥 기능을 만든 다음에 다른 곳에서도 쓸 수 있는 기능으로 "일반화"하다
		//확인 / 취소
		//방향키 입력이 계속 되어야 하는가? => 여부를 돌려줄 수 있도록
		//가능! => True / False => bool
		static bool 방향키(조작키 입력된키, ref int select, int 최댓값)
		{
			//void		: 공허
			//string?	: 한줄이 있을지도?

			//입력된 키에 의해서 다른 행동을 할 수 있는 방법!
			switch (입력된키)
			{
				case 조작키.상:
					//숫자가 계속 내려간다고 했을 때!
					//Select가 영원히 내려간다고 생각해보세요!
					//Max(A,B)나 Min(A,B)을 가지고 0보다 밑으로 내려가지 않게 하는 방법이 존재합니다!

					//둘 중에 더 큰 거   => 최댓값() Max()
					//13 27 = 27
					//7  2  = 7
					//0  0		 = 0
					//0 10		 = 10
					//0 -7		 = 0
					//0-99999999 = 0

					//둘 중에 더 작은 거 => 최솟값() Min()
					//-27 -15 = -27
					//9999 9999 = 9999
					select = Math.Max(select - 1, 0);
					return true;	// 하루 종일도 할 수 있어
				case 조작키.하:
					//							이런식으로 제가 원하는 숫자를 딱 적어 넣는 것!
					//							하드 코딩!
					//							숫자 => 매직 넘버
					//							나중에 이걸 바꿀 수가 없게 됨!
					//							2가... 왜 2지? 다른 사람이 와서... 왜 이따구로 짜놓은 거지?
					//							나중에 의미를 찾거나 바꾸기가 쉽지 않다!
					select = Math.Min(select + 1, 최댓값);
					return true;	// 하루 종일도 할 수 있어
				case 조작키.확인:
					return false;	// 하루 종일은 할 수 없어
				default:
					return true;	// 하루 종일도 할 수 있어
			}
		}

		static void 색깔초기화()
		{
			Console.ResetColor();
		}

		static void 입력창색깔()
		{
			Console.BackgroundColor = ConsoleColor.White;
			Console.ForegroundColor = ConsoleColor.Black;
		}

		static void 선택색깔()
		{
			Console.BackgroundColor = ConsoleColor.White;
			Console.ForegroundColor = ConsoleColor.Magenta;
		}

		static void 녹색()
		{
			Console.ForegroundColor = ConsoleColor.DarkGreen;
		}
		static void 노랑()
		{
			Console.ForegroundColor = ConsoleColor.Yellow;
		}
		static void 빨강()
		{
			Console.ForegroundColor = ConsoleColor.DarkRed;
		}
		static void 파랑()
		{
			Console.ForegroundColor = ConsoleColor.Blue;
		}
	}
}
