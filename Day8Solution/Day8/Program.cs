using System;

namespace Day8
{
    internal class Program
    {
        #region PART2
        //public static void PrintTenShapes(IShapeSeries series)
        //{
        //    for (int i = 0; i < 10; i++)
        //    {
        //        Console.WriteLine(series.CurrentShapeArea);
        //        series.GetNextArea();
        //    }
        //    series.ResetSeries();
        //}
        //public static void SelectionSort(int[] numbers)
        //{
        //    int n = numbers.Length;
        //    for (int i = 0; i < n - 1; i++)
        //    {
        //        int minIndex = i;
        //        for (int j = i + 1; j < n; j++)
        //        {
        //            if (numbers[j] < numbers[minIndex])
        //            {
        //                minIndex = j;
        //            }
        //        }

        //        int temp = numbers[minIndex];
        //        numbers[minIndex] = numbers[i];
        //        numbers[i] = temp;
        //    }
        //} 
        #endregion

        static void Main(string[] args)
        {
            #region problem1
            //Car car = new Car();
            //car.StartEngine();
            //car.StopEngine();
            //Console.WriteLine();
            //Bike bike = new Bike();
            //bike.StartEngine();
            //bike.StopEngine(); 
            #endregion
            #region problem2
            //Rectangle R = new Rectangle()
            //{
            //    Dim01= 10,
            //    Dim02= 20,
            //};
            //Circle circle = new Circle()
            //{ Radius = 6 };
            //Console.WriteLine( R.GetArea());
            //R.Display();
            //Console.WriteLine(circle.GetArea());
            //circle.Display();
            //RectangleInterface R1 = new RectangleInterface(10,10);
            //Console.WriteLine(R1.GetArea());
            //R1.Display();
            //CircleInterface c1 = new CircleInterface(7);
            //Console.WriteLine(c1.GetArea());
            //c1.Display(); 
            #endregion
            #region problem3
            //Product[] product = new Product[]
            //{
            //    new Product(1,"mohamed",10000), 
            //    new Product(2,"Emad",5000), 
            //    new Product(3,"ghonemy",17000) 
            //};
            //foreach (var item in product)
            //{
            //    Console.WriteLine(item);
            //}
            //Array.Sort(product);
            //foreach (var item in product)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region proplem4
            //Student s = new Student(1,"Mohamed",6);
            //Student s1 = new Student(2, "Emad", 5);
            //Console.WriteLine(s);
            //Console.WriteLine(s1);
            ////Shallow Copy
            ////s = s1;
            ////Console.WriteLine(s);
            ////Console.WriteLine(s1);
            ////
            ////deep Copy
            //s = new Student(s1);
            //Console.WriteLine(s);
            //Console.WriteLine(s1); 
            #endregion
            #region problem6
            //Account account = new Account();
            //account.AccountId= 1;
            //account.AccountHolder = "medo";
            //account.Balance = 0;
            //Console.WriteLine(account.AccountId);
            //Console.WriteLine(account.AccountHolder);
            //Console.WriteLine(account.Balance); 
            #endregion
            #region problem7
            //Book book = new Book();
            //Console.WriteLine(book);
            //Console.WriteLine();
            //Book book1 = new Book("ROMANTIC");
            //Console.WriteLine(book1.Title);
            //Console.WriteLine();
            //Book book2 = new Book("ACTION ","MOHAMED");
            //Console.Write(book2.Title);
            //Console.Write(book2.Author); 
            #endregion
            #region PART2
            ////CircleSeries series = new CircleSeries();
            ////PrintTenShapes(series);
            ////SquareSeries series2 = new SquareSeries();
            ////PrintTenShapes(series2);
            ///////////////////////////2
            ////Shape2[] shapes = new Shape2[]
            ////{
            ////     new Shape2("Square", 5 * 5),                
            ////     new Shape2("Circle", Math.PI * 3 * 3),      
            ////     new Shape2("Rectangle", 4 * 6),             
            ////     new Shape2("Square", 2 * 2),                
            ////     new Shape2("Circle", Math.PI * 5 * 5)       
            ////};


            ////Array.Sort(shapes);
            ////Console.WriteLine("Shapes sorted by area (ascending):");
            ////foreach (var shape in shapes)
            ////{
            ////    Console.WriteLine(shape);
            ////}
            /////////////////////////3
            ////GeometricShape triangle = new Triangle(3, 4);
            ////GeometricShape rectangle = new Rectangle2(5, 7);

            ////Console.WriteLine("Triangle:");
            ////Console.WriteLine($"Area = {triangle.CalculateArea():F2}");
            ////Console.WriteLine($"Perimeter = {triangle.Perimeter:F2}");

            ////Console.WriteLine("\nRectangle:");
            ////Console.WriteLine($"Area = {rectangle.CalculateArea():F2}");
            ////Console.WriteLine($"Perimeter = {rectangle.Perimeter:F2}");
            //////////////////////////////////////////4
            /////

            ////Shape2[] shapes = new Shape2[]
            ////{
            ////new Shape2("Square", 25),
            ////new Shape2("Circle", Math.PI * 3 * 3),
            ////new Shape2("Circle", Math.PI * 5 * 5),
            ////new Shape2("Rectangle", 24),
            ////new Shape2("Square", 4),
            ////};


            ////int[] areas = new int[shapes.Length];
            ////for (int i = 0; i < shapes.Length; i++)
            ////{
            ////    areas[i] = (int)shapes[i].Area;
            ////}

            ////Console.WriteLine("Areas before sorting:");
            ////Console.WriteLine(string.Join(", ", areas));


            ////SelectionSort(areas);

            ////Console.WriteLine("\nAreas after SelectionSort:");
            ////Console.WriteLine(string.Join(", ", areas)); 
            #endregion


        } 
    }
}