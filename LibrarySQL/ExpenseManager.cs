using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySQL
{
    internal class ExpenseManager
    {
        private readonly string _connection;
        public ExpenseManager(string connection)
        {
            _connection = connection;
        }
        public void AddExpense(Expense expense)
        {
            using (MySqlConnection mySqlAddExpenseConnection = new MySqlConnection(_connection))
            {
                string queryForInsert = "Insert into Expenses(Title,Category,Amount,Date) values (@p1,@p2,@p3,@p4)";
                using (MySqlCommand mySqlAddExpenseCommand = new MySqlCommand(queryForInsert, mySqlAddExpenseConnection))
                {
                    
                    mySqlAddExpenseCommand.Parameters.AddWithValue("@p1", expense.Title);
                    mySqlAddExpenseCommand.Parameters.AddWithValue("@p2", expense.Category);
                    mySqlAddExpenseCommand.Parameters.AddWithValue("@p3", expense.Amount);
                    mySqlAddExpenseCommand.Parameters.AddWithValue("@p4", expense.Date);

                    mySqlAddExpenseConnection.Open();
                    mySqlAddExpenseCommand.ExecuteNonQuery();
                }

            }

        }
        public List<Expense> GetAllExpense( )
        {
            List<Expense> expenseList = new List<Expense>();
            string queryForWrite = "Select * From expenses";
            using (MySqlConnection mySqlGetAllExpensesConnection = new MySqlConnection(_connection))
            {
                MySqlCommand mySqlGetAllExCommand = new MySqlCommand(queryForWrite, mySqlGetAllExpensesConnection);
                mySqlGetAllExpensesConnection.Open();
                

                using ( MySqlDataReader reader =mySqlGetAllExCommand.ExecuteReader()) 
                {
                    while (reader.Read()) { 
                        Expense ex = new Expense();
                        ex.ID = Convert.ToInt32(reader["Id"]);
                        ex.Title = Convert.ToString((string)reader["Title"]);
                        ex.Category = Convert.ToString((string)reader["Category"]);
                        ex.Amount = Convert.ToDecimal((decimal)reader["Amount"]);
                        ex.Date = Convert.ToDateTime((DateTime)reader["Date"]);
                         expenseList.Add(ex);
                    }   
                    return expenseList;
                
                }





            }
        }
        public List<Expense> GetAllExpenseByCategory(string category)
        {
            List<Expense> expensesList = new List<Expense>();
            using (MySqlConnection mySqlExByCategoryConnection = new MySqlConnection(_connection))
            {
                string queryCategory = "Select * From expenses Where category = @category";
                MySqlCommand mySqlExByCatCommand = new MySqlCommand(queryCategory, mySqlExByCategoryConnection);
                mySqlExByCatCommand.Parameters.AddWithValue("@category", category);
                mySqlExByCategoryConnection.Open();
                using (MySqlDataReader readerByCategory = mySqlExByCatCommand.ExecuteReader())
                {
                    while (readerByCategory.Read())
                    {
                        Expense ex = new Expense();
                        ex.ID = Convert.ToInt32(readerByCategory["Id"]);
                        ex.Title = Convert.ToString((string)readerByCategory["Title"]);
                        ex.Category = Convert.ToString((string)readerByCategory["Category"]);
                        ex.Amount = Convert.ToDecimal((decimal)readerByCategory["Amount"]);
                        ex.Date = Convert.ToDateTime((DateTime)readerByCategory["Date"]);
                        expensesList.Add(ex);
                    }
                    return expensesList;

                
            }
                 
            
            }
        
        
        
        
        }
        public void DeleteExpenses(int id)
        {

            using (MySqlConnection mySqlCon = new MySqlConnection(_connection))
            {
                string queryDelete = "Delete From expenses Where id = @id ";
                using (MySqlCommand command = new MySqlCommand(queryDelete, mySqlCon))
                {
                    command.Parameters.AddWithValue("@id",id);
                mySqlCon.Open();
                command.ExecuteNonQuery();
                    
                
                
                
                
                }

            
            
            
            
            
            }
        
        
        
        
        
        }
    }
}
