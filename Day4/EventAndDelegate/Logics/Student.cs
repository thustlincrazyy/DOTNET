using System;
using System.Collections.Generic;
using System.Text;

namespace EventAndDelegate.Logics
{
    public class Student
    {
		private int _Marks;
		public event MyResultManager pass; 
		public event MyResultManager fail;

		public int Marks
		{
			get { return _Marks; }
			set { _Marks = value; }
		}

		public void Pass(int mark)
		{
			Console.WriteLine($"Passed : {mark}");
		}

		public void Fail(int mark)
		{
			Console.WriteLine($"Failed : {mark}");
		}

		public void Email(int mark)
		{
			Console.WriteLine($"Email Sent : You got {mark} marks");
		}

		public void SMS(int mark)
		{
            Console.WriteLine($"SMS Sent : You got {mark} marks");
        }

		public void NotifyResult(int mark)
		{
			if (mark > 40)
			{
				pass.Invoke(mark);
			}
			else
			{
				fail.Invoke(mark);
			}
		}
	}
}
