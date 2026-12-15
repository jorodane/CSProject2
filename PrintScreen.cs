using System;
using System.Collections.Generic;
using System.Text;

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
			Console.Write("         MY ");
			빨강();
			Console.Write("FIRST ");
			파랑();
			Console.WriteLine("GAME        ");
			녹색();
			Console.WriteLine("==============================");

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
			인풋키보드();
			이름   = 정보입력("당신의 이름을 입력해주세요");
			클래스 = 정보입력("당신은 어떤 클래스인가요");

			//프로그래머들은요 같은 작업이 2번 이상 반복되면 경기를 일으키고 실신을 함
			//아아, 좋은 이름이네요. [이름]라고 부르면 될까요?
			Console.WriteLine(클래스);
		}


		//키를 눌렀을 때에 모든 키를 다 쓸 수 있는 건 아니고!
		//정해져 있는 키 중에 하나를 누를 거죠!
		//키를 받아서 구분해보기!
		static void 인풋키보드()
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
			switch(입력한키.Key)
			{
				//				 	 또는!
				case ConsoleKey.Enter or ConsoleKey.Spacebar or ConsoleKey.Tab or ConsoleKey.Z:
					Console.WriteLine("확인!");
					break;//각 케이스마다 브레이크를 밟아주셔야 다음칸으로 넘어가지 않아요!

				case ConsoleKey.Escape or ConsoleKey.X:
					Console.WriteLine("취소!");
					break;
			}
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

		static void 색깔초기화()
		{
			Console.ResetColor();
		}

		static void 입력창색깔()
		{
			Console.BackgroundColor = ConsoleColor.White;
			Console.ForegroundColor = ConsoleColor.Black;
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
