using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Billing
{
    internal interface BillingRepo
    {
        void AddBill(BillingModel bill);
        void UpdateBill(BillingModel bill);
        void DeleteBill(BillingModel bill);
        BillingModel GetBillById(int billID);
        List<BillingModel> GetAllBills();
    }
}
