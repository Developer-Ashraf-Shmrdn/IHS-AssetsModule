using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetDomain
{
    public class AssetPricePlanTranslation
    {
        public Guid AssetPricePlanID { get; set; }

        public string AssetPricePlanName { get; set; }       // e.g., "Monthly Rent", "Sale Price", "Installment Plan"

    }
}
