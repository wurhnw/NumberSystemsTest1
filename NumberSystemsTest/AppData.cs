using System;
using System.Drawing;

namespace NumberSystemsTest
{
    public static class AppData
    {
        public static string BDir = AppDomain.CurrentDomain.BaseDirectory;

        public struct TDataTest
        {
            public enum TQuestionType
            {
                std = 0
            }

            public struct TQuestion
            {
                public string Question;
                public TQuestionType Type;
                public string[] Answers;
                public string[] Opt;
                public double Ball;
                public Bitmap Image;
            }

            public string Name;
            public string Desc;
            public int Time;
            public TQuestion[] Questions;
        }

        public struct TDataTheory
        {
            public string Title;
            public string Desc;
            public string FilePath;
            public string Weight;
        }

        public struct TStat
        {
            public int Right;
            public int Wrong;
            public int NoTime;
            public int Time;
            public double Balls;
            public string TestName;
            public string Student;
        }

        public struct TData
        {
            public TStat Stat;
            public TDataTest Test;
            public TDataTheory Theory;
        }

        public static TData Data;
    }
}
