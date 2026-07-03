using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySQL
{
    public class Expense
    {/*
      Sütunlar: Id (Int, Auto Increment, Primary), Title (Varchar), Category (Varchar), Amount (Decimal), Date (Datetime).*/
        public  int ID{ get; set; }
        public string Title{ get; set; }
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }


    }
}
