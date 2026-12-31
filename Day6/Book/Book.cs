

using TableAttributeLib;

namespace BookLib
{
    [Table(TableName="Book")]
    //[Table(TableName = "Book")]
    public class Book
    {
		private int _Id;

		[Column(ColumnName="Id", ColumnType="int")]
		public int Id
		{
			get { return _Id; }
			set { _Id = value; }
		}


		private string _Title;

        [Column(ColumnName = "Title", ColumnType = "varchar(50)")]
        public string Title
		{
			get { return _Title; }
			set { _Title = value; }
		}

		private string _Author;
        [Column(ColumnName = "Author", ColumnType = "varchar(50)")]
        public string Author
		{
			get { return _Author; }
			set { _Author = value; }
		}
		
	}
}
