using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 发布和订阅
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SchoolRing schoolRing = new SchoolRing();
            Students students = new Students();
            //订阅消息
            students.SubscribeToRing(schoolRing);
            Console.WriteLine(  "请输入打铃参数（1：上课；2：下课）");
            schoolRing.Daling(int.Parse(Console.ReadLine()));
            Console.ReadKey();
        }
    }
    //定义一个发布者类
    public class SchoolRing
    {
        //定义一个委托
        public delegate void RingEvent(int ringKind);
        //定义一个事件
        public event RingEvent OnBellSound;
        //发布打铃消息
        public void Daling(int ringKind)
        {
            //先判断铃声类型是否正确
            if (ringKind == 1 || ringKind == 2)
            {
                Console.WriteLine(  ringKind==1?"上课铃响了，": "下课铃响了，");
                if (OnBellSound != null)//判断是否有订阅者
                {
                    OnBellSound(ringKind);//调用事件，通知所有订阅者
                }
            }
            else
            {
                Console.WriteLine("铃声类型不正确");
            }
        }
    }
    //定义一个订阅者类
    public class Students
    {
        //订阅
        public void SubscribeToRing(SchoolRing schoolRing)
        {
            schoolRing.OnBellSound += SchoolJow;
        }
        //学生处理收到已订阅铃声时
        public void SchoolJow(int ringKind)
        {
            if (ringKind == 1)
            {
                Console.WriteLine("学生们开始上课了,认真学习");
            }
            else
            {
                Console.WriteLine("学生们下课了，开始玩耍");
            }
        }
        //取消订阅
        public void UnsubscribeToRing(SchoolRing schoolRing)
        {
            schoolRing.OnBellSound -= SchoolJow;
        }
    }
}
