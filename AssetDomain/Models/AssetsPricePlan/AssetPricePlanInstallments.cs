using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetDomain
{
    public class AssetPricePlanInstallments
    {
        public Guid AssetPricePlanInstallmentID { get; set; }
        public Guid AssetPricePlanID { get; set; }

        // --- Installment details ---
        public int InstallmentTimes { get; set; }       // total number of payments
        public int DurationByMonths { get; set; }       // interval between payments
        public decimal? InstallmentPayment { get; set; } // calculated installment payment
        public decimal? InterestRate { get; set; }      // % interest on installments

        // --- Discount & Cashback for this installment plan ---
        public decimal? DiscountPercentage { get; set; } // % discount
        public decimal? CashbackAmount { get; set; }     // cashback value
    }
}
