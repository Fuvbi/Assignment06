using Assignment06.First_Project;
using Assignment06.Second_Project;
using Assignment06.Third_Project;

namespace Assignment06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region First Project:
            // _3D_Point P = new _3D_Point(10, 10, 10);
            // Console.WriteLine(P.ToString());

            // _3D_Point P1 = new _3D_Point();

            // bool isparsed = true;
            // double value = 0;
            // Console.WriteLine("Enter Point P1:");


            // Console.Write("Enter X: ");

            // do
            // {
            //     isparsed = double.TryParse(Console.ReadLine(), out value);

            // }
            // while (!isparsed);

            // P1.X = value;

            // Console.Write("Enter Y: ");

            // do
            // {
            //     isparsed = double.TryParse(Console.ReadLine(), out value);

            // }
            // while (!isparsed);
            // P1.Y = value;

            // Console.Write("Enter Z: ");

            // do
            // {
            //     isparsed = double.TryParse(Console.ReadLine(), out value);

            // }
            // while (!isparsed);
            // P1.Z = value;

            //// Console.WriteLine(P1);

            // _3D_Point P2 = new _3D_Point();
            // Console.WriteLine("Enter Point P2:");

            // Console.Write("X2 = ");
            // P2.X = Convert.ToDouble(Console.ReadLine());



            // Console.Write("Y2 = ");
            // P2.Y = double.Parse(Console.ReadLine());

            // Console.Write("Z2 = ");

            // P2.Z = Convert.ToDouble(Console.ReadLine());
            //  Console.WriteLine(P2);


            //_3D_Point[] pont =
            //{
            //    new _3D_Point(5, 2, 1),
            //    new _3D_Point(1, 7, 4),
            //    new _3D_Point(3, 3, 9),
            //    new _3D_Point(2, 5, 6)

            //};

            //foreach (_3D_Point p in pont)
            //{
            //    Console.WriteLine(p.ToString());
            //}

            //Array.Sort(pont);

            //Console.WriteLine("sort this array based on X");

            //foreach (_3D_Point p in pont)
            //{
            //    Console.WriteLine(p.ToString());
            //}

            //Console.WriteLine("sort this array based on Y");
            //Array.Sort(pont,new _3D_PointYComparer());
            //foreach (_3D_Point p in pont)
            //{
            //    Console.WriteLine(p.ToString());
            //}


            #region 1.Deep copy -->Clone()

            //_3D_Point P3 = new _3D_Point();
            //P3=(_3D_Point)P1.Clone();
            //Console.WriteLine(P3);

            #endregion

            #region 2.Deep copy --> copy constructor

            //_3D_Point P4 = new _3D_Point();
            //P4 = new _3D_Point()
            //{
            //    X = P2.X,
            //    Y = P2.Y,
            //    Z = P2.Z,
            //};
            //Console.WriteLine(P4);
            #endregion



            #endregion


            #region Second Project
            double x = 10, y = 5;

            Console.WriteLine($"Add: {Maths.Add(x, y)}");
            Console.WriteLine($"Subtract: {Maths.Subtract(x, y)}");
            Console.WriteLine($"Multiply: {Maths.Multiply(x, y)}");
            Console.WriteLine($"Divide: {Maths.Divide(x, y)}");

            #endregion

            #region Third Project
            //Console.Write("Enter your name: ");
            //string? name = Console.ReadLine();

            //Console.Write("Enter user type (Regular ,Premium ,Guest): ");
            //string? type= Console.ReadLine(); 


            //User user;
            //if (type == "regular" || type == "Regular")
            //    user = new RegularUser(name);
            //else if (type == "premium" || type == "Premium")

            //    user = new PremiumUser(name);
            //else
            //    user = new GuestUser(name);


            //Console.Write("Enter product price: ");
            //decimal price = Convert.ToDecimal(Console.ReadLine());

            //Console.Write("Enter quantity: ");
            //int quantity = Convert.ToInt32(Console.ReadLine());

            //Discount discount = user.GetDiscount();

            //decimal discountValue = discount.CalculateDiscount(price, quantity);
            //decimal finalPrice = (price * quantity) - discountValue;

            //Console.WriteLine($"\nUser: {user.UserName} ({type})");
            //Console.WriteLine($"Discount Type: {discount.Name}");
            //Console.WriteLine($"Total Discount: {discountValue}");
            //Console.WriteLine($"Final Price After Discount: {finalPrice}");


            #endregion

        }
    }
}
