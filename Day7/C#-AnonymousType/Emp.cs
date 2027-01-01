using System;
using System.Collections.Generic;
using System.Text;

namespace C__AnonymousType
{
    internal class Emp
    {
        private int v1;
        private string v2;

        public Emp(int v1, string v2)
        {
            this.v1 = v1;
            this.v2 = v2;
        }

        public int Id { get; set; }
        public string Name { get; set; }

    }
}
