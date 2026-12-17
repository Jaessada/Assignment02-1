using System;
using System.Globalization;

namespace ElectricityAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            const decimal VatRate = 0.07m;
            const decimal ServiceFee = 40m;
            const decimal LowRate = 3.50m;
            const decimal MediumRate = 4.20m;
            const decimal HighRate = 4.50m;

            // TODO 1: รับข้อมูลจากผู้ใช้
            Console.Write("Customer name: ");
            string? customerName = Console.ReadLine();

            Console.Write("Previous meter: ");
            string? previousInput = Console.ReadLine();

            Console.Write("Current meter: ");
            string? currentInput = Console.ReadLine();

            // TODO 2: ตรวจสอบข้อมูล
            bool isPreviousValid = int.TryParse(previousInput, out int previousMeter);
            bool isCurrentValid = int.TryParse(currentInput, out int currentMeter);

            if (string.IsNullOrWhiteSpace(customerName) ||
                !isPreviousValid ||
                !isCurrentValid ||
                previousMeter < 0 ||
                currentMeter < 0 ||
                currentMeter < previousMeter)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // TODO 3: คำนวณจำนวนหน่วย
            int unitsUsed = currentMeter - previousMeter;

            // TODO 4: เลือกอัตราค่าไฟฟ้า
            decimal ratePerUnit;
            if (unitsUsed <= 150)
            {
                ratePerUnit = LowRate;
            }
            else if (unitsUsed <= 400)
            {
                ratePerUnit = MediumRate;
            }
            else
            {
                ratePerUnit = HighRate;
            }

            // TODO 5: คำนวณค่าใช้จ่ายและภาษี
            decimal electricityCost = unitsUsed * ratePerUnit;
            decimal subtotal = electricityCost + ServiceFee;
            decimal vat = subtotal * VatRate;
            decimal totalPayment = subtotal + vat;

            // TODO 6: แสดงผลลัพธ์
            Console.WriteLine();
            Console.WriteLine("=== Electricity Bill ===");
            Console.WriteLine($"Customer     : {customerName.Trim()}");
            Console.WriteLine($"Units used   : {unitsUsed}");
            Console.WriteLine($"Rate per unit: {ratePerUnit:N2}");
            Console.WriteLine($"Electricity  : {electricityCost:N2}");
            Console.WriteLine($"Service fee  : {ServiceFee:N2}");
            Console.WriteLine($"Subtotal     : {subtotal:N2}");
            Console.WriteLine($"VAT          : {vat:N2}");
            Console.WriteLine($"Total payment: {totalPayment:N2} Baht");
        }
    }
}
