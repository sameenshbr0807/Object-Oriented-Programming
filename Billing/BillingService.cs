using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Billing
{
    internal class BillingService
    {
        BillingRepoDB repo = new BillingRepoDB();
        public void AddBill(BillingModel bill)
        {
            repo.AddBill(bill);
        }
        public void UpdateBill(BillingModel bill)
        {
            repo.UpdateBill(bill);
        }
        public void DeleteBill(BillingModel bill)
        {
            repo.DeleteBill(bill);
        }
        public BillingModel GetBillById(int billID)
        {
            return repo.GetBillById(billID);
        }
        public List<BillingModel> GetAllBills()
        {
            return repo.GetAllBills();
        }
    }
}
