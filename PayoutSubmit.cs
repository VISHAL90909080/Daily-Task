using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;
namespace ConsoleApp1
{
    public class PaymentStatusType
    {
        public int ID { get; set; }
        public string MerchantId { get; set; }
        public bool CombineBatchPayout { get; set; }
        public bool IndivisulbatchPayout { get; set; }
    }

    public class Batchdetail
    {
        public int ID { get; set; }
        public string? MerchantId { get; set; }
        public string? MerchantName { get; set; }
        public string? EmailAddress { get; set; }
        public string? TerminalId { get; set; }
        public double TotalAmount { get; set; }
        public DateTime CreateDate { get; set; }

    }
    public class PayoutSubmit
    {
        public static string Submit()
        {
            // Payment settings for merchants
            var checkpayment = new List<PaymentStatusType>
{
    new PaymentStatusType { ID = 1, MerchantId = "MID1001", CombineBatchPayout = true,  IndivisulbatchPayout = false },   // Amazon Pay
    new PaymentStatusType { ID = 2, MerchantId = "MID1002", CombineBatchPayout = false, IndivisulbatchPayout = true  },   // Flipkart
    new PaymentStatusType { ID = 3, MerchantId = "MID1003", CombineBatchPayout = true,  IndivisulbatchPayout = false },   // Myntra
    new PaymentStatusType { ID = 4, MerchantId = "MID1004", CombineBatchPayout = false, IndivisulbatchPayout = true  },   // Paytm
    new PaymentStatusType { ID = 5, MerchantId = "MID1005", CombineBatchPayout = true,  IndivisulbatchPayout = false },   // Zomato
    new PaymentStatusType { ID = 6, MerchantId = "MID1006", CombineBatchPayout = false, IndivisulbatchPayout = true  },   // Swiggy
    new PaymentStatusType { ID = 7, MerchantId = "MID1007", CombineBatchPayout = true,  IndivisulbatchPayout = false },   // Meesho
    new PaymentStatusType { ID = 8, MerchantId = "MID1008", CombineBatchPayout = false, IndivisulbatchPayout = true  },   // Ajio
    new PaymentStatusType { ID = 9, MerchantId = "MID1009", CombineBatchPayout = true,  IndivisulbatchPayout = false },   // Snapdeal
    new PaymentStatusType { ID = 10, MerchantId = "MID1010", CombineBatchPayout = false, IndivisulbatchPayout = true  },  // PhonePe
    new PaymentStatusType { ID = 11, MerchantId = "MID1011", CombineBatchPayout = true,  IndivisulbatchPayout = false },   // BigBasket
    new PaymentStatusType { ID = 12, MerchantId = "MID1012", CombineBatchPayout = false, IndivisulbatchPayout = true  },   // Nykaa
    new PaymentStatusType { ID = 13, MerchantId = "MID1013", CombineBatchPayout = true,  IndivisulbatchPayout = false },   // Blinkit
    new PaymentStatusType { ID = 14, MerchantId = "MID1014", CombineBatchPayout = false, IndivisulbatchPayout = true  },   // TataNeu
    new PaymentStatusType { ID = 15, MerchantId = "MID1015", CombineBatchPayout = true,  IndivisulbatchPayout = false },   // BookMyShow
    new PaymentStatusType { ID = 16, MerchantId = "MID1016", CombineBatchPayout = false, IndivisulbatchPayout = true  },   // Ola
    new PaymentStatusType { ID = 17, MerchantId = "MID1017", CombineBatchPayout = true,  IndivisulbatchPayout = false },   // Uber
    new PaymentStatusType { ID = 18, MerchantId = "MID1018", CombineBatchPayout = false, IndivisulbatchPayout = true  }    // JioMart
};


            // Batch data for all merchants
            var batchList = new List<Batchdetail>
{
    // --- Amazon Pay ---
    new Batchdetail { ID = 1, MerchantId = "MID1001", MerchantName = "Amazon Pay", EmailAddress = "amazon@example.com", TerminalId = "TID9001", TotalAmount = 12500.75, CreateDate = DateTime.Now },

    // --- Flipkart ---
    new Batchdetail { ID = 2, MerchantId = "MID1002", MerchantName = "Flipkart", EmailAddress = "flipkart@example.com", TerminalId = "TID9002", TotalAmount = 9800.50, CreateDate = DateTime.Now },
    new Batchdetail { ID = 3, MerchantId = "MID1002", MerchantName = "Flipkart", EmailAddress = "flipkart@example.com", TerminalId = "TID9003", TotalAmount = 600.00, CreateDate = DateTime.Now },
    new Batchdetail { ID = 4, MerchantId = "MID1002", MerchantName = "Flipkart", EmailAddress = "flipkart@example.com", TerminalId = "TID9004", TotalAmount = 1200.00, CreateDate = DateTime.Now },

    // --- Myntra ---
    new Batchdetail { ID = 5, MerchantId = "MID1003", MerchantName = "Myntra", EmailAddress = "myntra@example.com", TerminalId = "TID9005", TotalAmount = 15000.00, CreateDate = DateTime.Now },

    // --- Paytm ---
    new Batchdetail { ID = 6, MerchantId = "MID1004", MerchantName = "Paytm", EmailAddress = "paytm@example.com", TerminalId = "TID9101", TotalAmount = 7000.00, CreateDate = DateTime.Now },
    new Batchdetail { ID = 7, MerchantId = "MID1004", MerchantName = "Paytm", EmailAddress = "paytm@example.com", TerminalId = "TID9102", TotalAmount = 800.00, CreateDate = DateTime.Now },

    // --- Zomato ---
    new Batchdetail { ID = 8, MerchantId = "MID1005", MerchantName = "Zomato", EmailAddress = "zomato@example.com", TerminalId = "TID9201", TotalAmount = 7500.50, CreateDate = DateTime.Now },

    // --- Swiggy ---
    new Batchdetail { ID = 9, MerchantId = "MID1006", MerchantName = "Swiggy", EmailAddress = "swiggy@example.com", TerminalId = "TID9301", TotalAmount = 500.00, CreateDate = DateTime.Now },
    new Batchdetail { ID = 10, MerchantId = "MID1006", MerchantName = "Swiggy", EmailAddress = "swiggy@example.com", TerminalId = "TID9302", TotalAmount = 300.00, CreateDate = DateTime.Now },

    // --- Meesho ---
    new Batchdetail { ID = 11, MerchantId = "MID1007", MerchantName = "Meesho", EmailAddress = "meesho@example.com", TerminalId = "TID9401", TotalAmount = 8500.00, CreateDate = DateTime.Now },

    // --- Ajio ---
    new Batchdetail { ID = 12, MerchantId = "MID1008", MerchantName = "Ajio", EmailAddress = "ajio@example.com", TerminalId = "TID9501", TotalAmount = 2200.00, CreateDate = DateTime.Now },
    new Batchdetail { ID = 13, MerchantId = "MID1008", MerchantName = "Ajio", EmailAddress = "ajio@example.com", TerminalId = "TID9502", TotalAmount = 1300.00, CreateDate = DateTime.Now },

    // --- Snapdeal ---
    new Batchdetail { ID = 14, MerchantId = "MID1009", MerchantName = "Snapdeal", EmailAddress = "snapdeal@example.com", TerminalId = "TID9601", TotalAmount = 4500.00, CreateDate = DateTime.Now },
    new Batchdetail { ID = 15, MerchantId = "MID1009", MerchantName = "Snapdeal", EmailAddress = "snapdeal@example.com", TerminalId = "TID9602", TotalAmount = 3000.00, CreateDate = DateTime.Now },

    // --- PhonePe ---
    new Batchdetail { ID = 16, MerchantId = "MID1010", MerchantName = "PhonePe", EmailAddress = "phonepe@example.com", TerminalId = "TID9701", TotalAmount = 6200.00, CreateDate = DateTime.Now },
    new Batchdetail { ID = 17, MerchantId = "MID1010", MerchantName = "PhonePe", EmailAddress = "phonepe@example.com", TerminalId = "TID9702", TotalAmount = 5100.00, CreateDate = DateTime.Now },
    new Batchdetail { ID = 18, MerchantId = "MID1010", MerchantName = "PhonePe", EmailAddress = "phonepe@example.com", TerminalId = "TID9703", TotalAmount = 4800.00, CreateDate = DateTime.Now },

    // --- BigBasket ---
    new Batchdetail { ID = 19, MerchantId = "MID1011", MerchantName = "BigBasket", EmailAddress = "bigbasket@example.com", TerminalId = "TID9801", TotalAmount = 9200.00, CreateDate = DateTime.Now },
    new Batchdetail { ID = 20, MerchantId = "MID1011", MerchantName = "BigBasket", EmailAddress = "bigbasket@example.com", TerminalId = "TID9802", TotalAmount = 8700.00, CreateDate = DateTime.Now },

    // --- Nykaa ---
    new Batchdetail { ID = 21, MerchantId = "MID1012", MerchantName = "Nykaa", EmailAddress = "nykaa@example.com", TerminalId = "TID9901", TotalAmount = 2600.00, CreateDate = DateTime.Now },
    new Batchdetail { ID = 22, MerchantId = "MID1012", MerchantName = "Nykaa", EmailAddress = "nykaa@example.com", TerminalId = "TID9902", TotalAmount = 3800.00, CreateDate = DateTime.Now },

    // --- Blinkit ---
    new Batchdetail { ID = 23, MerchantId = "MID1013", MerchantName = "Blinkit", EmailAddress = "blinkit@example.com", TerminalId = "TID10001", TotalAmount = 6000.00, CreateDate = DateTime.Now },
    new Batchdetail { ID = 24, MerchantId = "MID1013", MerchantName = "Blinkit", EmailAddress = "blinkit@example.com", TerminalId = "TID10002", TotalAmount = 5500.00, CreateDate = DateTime.Now },

    // --- TataNeu ---
    new Batchdetail { ID = 25, MerchantId = "MID1014", MerchantName = "TataNeu", EmailAddress = "tataneu@example.com", TerminalId = "TID10011", TotalAmount = 4300.00, CreateDate = DateTime.Now },
    new Batchdetail { ID = 26, MerchantId = "MID1014", MerchantName = "TataNeu", EmailAddress = "tataneu@example.com", TerminalId = "TID10012", TotalAmount = 3900.00, CreateDate = DateTime.Now },

    // --- BookMyShow ---
    new Batchdetail { ID = 27, MerchantId = "MID1015", MerchantName = "BookMyShow", EmailAddress = "bookmyshow@example.com", TerminalId = "TID10021", TotalAmount = 7800.00, CreateDate = DateTime.Now },

    // --- Ola ---
    new Batchdetail { ID = 28, MerchantId = "MID1016", MerchantName = "Ola", EmailAddress = "ola@example.com", TerminalId = "TID10031", TotalAmount = 3400.00, CreateDate = DateTime.Now },
    new Batchdetail { ID = 29, MerchantId = "MID1016", MerchantName = "Ola", EmailAddress = "ola@example.com", TerminalId = "TID10032", TotalAmount = 2900.00, CreateDate = DateTime.Now },

    // --- Uber ---
    new Batchdetail { ID = 30, MerchantId = "MID1017", MerchantName = "Uber", EmailAddress = "uber@example.com", TerminalId = "TID10041", TotalAmount = 8900.00, CreateDate = DateTime.Now },

    // --- JioMart ---
    new Batchdetail { ID = 31, MerchantId = "MID1018", MerchantName = "JioMart", EmailAddress = "jiomart@example.com", TerminalId = "TID10051", TotalAmount = 4200.00, CreateDate = DateTime.Now },
    new Batchdetail { ID = 32, MerchantId = "MID1018", MerchantName = "JioMart", EmailAddress = "jiomart@example.com", TerminalId = "TID10052", TotalAmount = 3600.00, CreateDate = DateTime.Now }
};


            // ✅ Excel workbook setup
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Merchant Payouts");
            int row = 1;

            // Header
            worksheet.Cell(row, 1).Value = "MerchantId";
            worksheet.Cell(row, 2).Value = "MerchantName";
            worksheet.Cell(row, 3).Value = "TerminalId";
            worksheet.Cell(row, 4).Value = "CombineBatchPayout";
            worksheet.Cell(row, 5).Value = "IndivisulbatchPayout";
            worksheet.Cell(row, 6).Value = "TotalPayoutAmount";
            worksheet.Cell(row, 7).Value = "CreateDate";

            // Bold header
            worksheet.Range("A1:G1").Style.Font.Bold = true;

            var MerchantGroups = batchList.GroupBy(b => b.MerchantId).ToList();

            foreach (var Merchant in MerchantGroups)
            {
                try
                {
                    bool CombineBatchPayout = false;
                    bool IndivisulbatchPayout = false;

                    var GroupedByTerminal = new List<List<Batchdetail>>();
                    var checkPaymentType = checkpayment.Where(a => a.MerchantId == Merchant.First().MerchantId).FirstOrDefault();
                    if (checkPaymentType != null)
                    {
                        CombineBatchPayout = checkPaymentType.CombineBatchPayout;
                        IndivisulbatchPayout = checkPaymentType.IndivisulbatchPayout;
                    }
                    if (CombineBatchPayout == true && IndivisulbatchPayout == false)
                    {
                        GroupedByTerminal = new List<List<Batchdetail>> { Merchant.ToList() };
                    }
                    else if (CombineBatchPayout == false && IndivisulbatchPayout == true)
                    {
                        GroupedByTerminal = Merchant.GroupBy(t => t.TerminalId).Select(gr=>gr.ToList()).ToList();
                    }
                    int TotalBatchCount = 0; 
                   

                    foreach (var item in GroupedByTerminal)
                    {
                        TotalBatchCount = item.Count();
                        int BatchCount = 0; double TotalPayoutAmount = 0;
                        foreach (var terminalGroup in item)
                        {

                            BatchCount = BatchCount + 1;
                            TotalPayoutAmount = TotalPayoutAmount + terminalGroup.TotalAmount;
                            if (TotalBatchCount == BatchCount)
                            {

                                row++;
                                worksheet.Cell(row, 1).Value = terminalGroup.MerchantId;
                                worksheet.Cell(row, 2).Value = terminalGroup.MerchantName;
                                worksheet.Cell(row, 3).Value = string.Join(",", item.Select(x => x.TerminalId));
                                worksheet.Cell(row, 4).Value = CombineBatchPayout;
                                worksheet.Cell(row, 5).Value = IndivisulbatchPayout;
                                worksheet.Cell(row, 6).Value = TotalPayoutAmount;
                                worksheet.Cell(row, 7).Value = terminalGroup.CreateDate;
                                Console.WriteLine($"========================================================= Merchant Payout {terminalGroup.MerchantName}================================================================");
                                Console.WriteLine($"MerchantId: {terminalGroup.MerchantId} \n MerchantName: {terminalGroup.MerchantName} \n TerminalId :{terminalGroup.TerminalId} \n" +
                                    $"CombineBatchPayout: {CombineBatchPayout}  \n IndivisulbatchPayout: {IndivisulbatchPayout}  \n TotalPayoutAmount:-${TotalPayoutAmount} ");
                            }
                        }
                     
                       
                    }
                }
                catch(Exception ex)
                {
                    continue;
                }
                

               
            }
            // ✅ Save Excel file
            string filePath = Path.Combine(Environment.CurrentDirectory, "MerchantPayouts.xlsx");
            workbook.SaveAs(filePath);

            Console.WriteLine($"\nExcel file created: {filePath}");
            return "Success";
        }

       
  
    }
}
