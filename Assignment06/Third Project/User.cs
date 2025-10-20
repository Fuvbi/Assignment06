using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Assignment06.Third_Project
{
    abstract class User
    {
        public string? UserName {  get; set; }


        public abstract Discount GetDiscount();

    }


    class RegularUser : User
    {
        public RegularUser(string name)
        {
            UserName = name;
        }
        public override Discount GetDiscount() 
        {
          return  new PercentageDiscount(5);
        }

    }


    class PremiumUser : User
    {

        public PremiumUser(string name)
        {
            UserName = name;
        }

        public override Discount GetDiscount() {

            return new FlatDiscount(100);
        }

    }



    class GuestUser : User
    {
        public GuestUser(string name)
        {
            UserName = name;
        }
        public override Discount GetDiscount()
        {
         return new NoDiscount();
        }


    }

}
