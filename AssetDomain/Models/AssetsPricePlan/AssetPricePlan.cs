using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetDomain
{
    public class AssetPricePlan
    {
        public Guid AssetPricePlanID { get; set; }
        public Guid AssetID { get; set; }

        public decimal TotalPrice { get; set; }
        public decimal DownePayment { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal? CashbackAmount { get; set; }

        public Guid? CurrencyTypeID { get; set; }

        // --- Plan validity dates ---
        public DateTime StartDate { get; set; }  // must exist
        public DateTime EndDate { get; set; }    // must exist

        public bool IsActive { get; set; }

        // Fees
        public decimal? MaintenanceFees { get; set; }
        public decimal? InsuranceFees { get; set; }
        public decimal? TaxPercentage { get; set; }

        // Notes
        public string Remarks { get; set; }

        // Audit
        public DateTime CreatedOn { get; set; }
    }
}
