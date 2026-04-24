using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hordonez_IT201NS_LabExam2_Midterm
{
    internal class Price_Item_Value
    {
        public String price, itemname, discount_amount;

        public void SetPriceItemValue(string itemname, string price)
        {
            this.itemname = itemname;
            this.price = price;
        }

        public String GetItemName()
        {
            return itemname;
        }

        public String GetPrice()
        {
            return price;
        }

        public void SetPriceDiscountAmountValue(string discount_amount, string priceItem)
        {
            this.price = priceItem;
            this.discount_amount = discount_amount;
        }

        public String GetPriceItem()
        {
            return price;
        }

        public String GetDiscountAmount()
        {
            return discount_amount;
        }
    }
}
