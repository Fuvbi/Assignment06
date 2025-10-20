using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06.Third_Project
{
    abstract class Discount
    {
        public string? Name { get; set; }

        public abstract decimal CalculateDiscount(decimal price, int quantity);

    }

    class PercentageDiscount : Discount
    {

        private decimal percentage;

        public PercentageDiscount(decimal percentage)
        {
            this.percentage = percentage;
            Name = "Percentage Discount";
        }



        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return price * quantity * (percentage / 100);
        }
    }


    class FlatDiscount : Discount
    {

        private decimal flatAmount;

        public FlatDiscount(decimal flatAmount)
        {
            this.flatAmount = flatAmount;
            Name = "Percentage Discount";
        }



        public override decimal CalculateDiscount(decimal price, int quantity)
        {

            return flatAmount * quantity;

        }
    }


    class BuyOneGetOneDiscount : Discount
    {

        private decimal DiscountAmount;

        public BuyOneGetOneDiscount()
        {
            Name = "Buy One Get One Discount";
        }



        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            if (quantity > 1)
            {
                return (price / 2) * (quantity / 2);
            }
            else
                return 0;

        }
    }

    class NoDiscount : Discount
    {
        public NoDiscount()
        {
            Name = "No Discount";
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return 0;
        }

    }
}
