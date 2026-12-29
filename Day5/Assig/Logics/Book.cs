using System;
using System.Collections.Generic;
using System.Text;

namespace Assig.Logics
{
    public class Book
    {
        public Book()
        {
        }
        private int _id;

        public int id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _bname;


        public string bname
        {
            get { return _bname; }
            set { _bname = value; }
        }

        public Book(int id, string bname)
        {
            _bname = bname;
            _id = id;
        }
        public void disp()
        {
            Console.WriteLine($"ID: {_id}, NAME: {_bname}");
        }
        public string disp1()
        {
            return $"ID: {_id}, NAME: {_bname}";

        }
    }
}
