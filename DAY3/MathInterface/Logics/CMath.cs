using System;
using System.Collections.Generic;
using System.Text;

namespace MathInterface.Logics
{
    public class CMath : IX, IY
    {
        #region Implicit way to implement interface
        //public int add()
        //{
        //    throw new NotImplementedException();
        //}

        //public int mul()
        //{
        //    throw new NotImplementedException();
        //}

        //public int sub()
        //{
        //    throw new NotImplementedException();
        //} 
        #endregion
        int IX.add(int x, int y)
        {
            return x + y;
        }

        int IY.add(int x, int y)
        {
            return y + x + 100;
        }

        int IY.mul(int x, int y)
        {
            return x * y;
        }

        int IX.sub(int x, int y)
        {
            return  x - y;
        }
    }
}
