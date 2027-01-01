using Connected_Layer.DAL;
using Connected_Layer.models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connected_Layer.BLLogic
{
    public class IETContext
    {
        IETDbContext idb;
        public IETContext()
        {
            idb = new IETDbContext();
        }

        public static void printlst(List<IET> lst)
        {
            foreach(var iet in lst)
            {
                iet.disp();
            }
        }
        public void showall()
        {
            List<IET> lst = idb.Getall();
            printlst(lst);
            
        }

        public void showbyid(int id)
        {
            IET e = idb.getbyid(id);
            e.disp();

        }

        public void put(IET e)
        {
            int rowsaffected = idb.insert(e);
            if (rowsaffected > 0)
            {
                Console.WriteLine("Inserted");
            }
            else
            {
                Console.WriteLine("NOt Inserted");
            }
        }

        internal void edit(IET ee)
        {
            int rowsaffected = idb.update(ee);
            if (rowsaffected > 0)
            {
                Console.WriteLine("Updated");
            }
            else
            {
                Console.WriteLine("NOt Updated");
            }
        }

        public void remove(int idddd)
        {
            int rowsaffected = idb.delete(idddd);
            if (rowsaffected > 0)
            {
                Console.WriteLine("Deleted");
            }
            else
            {
                Console.WriteLine("Not Deleted");
            }
        }
    }
}
