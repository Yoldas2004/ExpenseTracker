using Microsoft.Extensions.Configuration;

namespace LibrarySQL
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("DConnection.json", optional: false, reloadOnChange: true);

            IConfiguration configuration = config.Build();
            string connectionBuild = configuration.GetConnectionString("DefaultConnection");

            
            ExpenseManager expenseManager = new ExpenseManager(connectionBuild);

            Console.WriteLine("--Welcome To Expense Manager--");

          
            while (true)
            {
                Console.WriteLine("\n-----------------------------------------");
                Console.WriteLine("1- Harcama Ekle");
                Console.WriteLine("2- Tüm Harcamaları Listele");
                Console.WriteLine("3- Kategoriye Göre Filtrele");
                Console.WriteLine("4- Harcama Sil");
                Console.WriteLine("0- Çıkış");
                Console.WriteLine("-----------------------------------------");

                Console.Write("Lütfen bir işlem seçin: ");
                int secim = int.Parse(Console.ReadLine());

                switch (secim)
                {
                    case 1:
                        Console.WriteLine("\n--- HARCAMA EKLE ---");
                        Expense expense = new Expense(); 

                        Console.Write("Başlık (Örn: Market): ");
                        expense.Title = Console.ReadLine();

                        Console.Write("Kategori (Örn: Gıda): ");
                        expense.Category = Console.ReadLine();

                        Console.Write("Tutar (Örn: 150,50): ");
                        expense.Amount = Convert.ToDecimal(Console.ReadLine());

                       
                        expense.Date = DateTime.Now;

                        // Fişi aşçıya gönderiyoruz
                        expenseManager.AddExpense(expense);
                        Console.WriteLine("Başarıyla eklendi!");
                        break;

                    case 2:
                        Console.WriteLine("\n--- TÜM HARCAMALAR ---");
                     
                        List<Expense> allExpenses = expenseManager.GetAllExpense();

                        
                        foreach (var item in allExpenses)
                        {
                            Console.WriteLine($"ID: {item.ID} | Başlık: {item.Title} | Kategori: {item.Category} | Tutar: {item.Amount} TL | Tarih: {item.Date}");
                        }
                        break;

                    case 3:
                        Console.WriteLine("\n--- KATEGORİYE GÖRE FİLTRELE ---");
                        Console.Write("Görmek istediğiniz kategori (Örn: Gıda): ");
                        string girilenKategori = Console.ReadLine();

                    
                        List<Expense> categoryExpenses = expenseManager.GetAllExpenseByCategory(girilenKategori);

                        foreach (var item in categoryExpenses)
                        {
                            Console.WriteLine($"ID: {item.ID} | Başlık: {item.Title} | Tutar: {item.Amount} TL");
                        }
                        break;

                    case 4:
                        Console.WriteLine("\n--- HARCAMA SİL ---");
                        Console.Write("Silmek istediğiniz harcamanın ID numarasını girin: ");
                        int silinecekId = int.Parse(Console.ReadLine());

                        expenseManager.DeleteExpenses(silinecekId);
                        Console.WriteLine("Harcama veritabanından silindi!");
                        break;

                    case 0:
                        Console.WriteLine("Program kapatılıyor...");
                        Environment.Exit(0); 
                        break;

                    default:
                        Console.WriteLine("Hatalı seçim yaptınız, tekrar deneyin.");
                        break;
                }
            }
        }
    }


}











        