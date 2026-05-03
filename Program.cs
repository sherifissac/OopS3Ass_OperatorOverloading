namespace OopS3Ass_OperatorOverloading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Operator Overloading Assessment

            Point A = new Point(10, 20);
            Point B = new Point(17, 13);
            
            //Addition of two points
            Point C = A + B;
            Console.WriteLine($"Addition A + B  : C(X,Y) = ({C.x}, {C.y})");    //C(X,Y) = (27, 33)

            // Checking two points
            Point D = A > B;
            Console.WriteLine($"Cheking A > B of Two Points : D(X,Y) = ({D.x}, {D.y})"); // D(X,Y) = (17, 20)

            // Checking two points
            Point E = A <= B;
            Console.WriteLine($"Checking A <= B of Two Points : E(X,Y) = ({E.x}, {E.y})"); // E(X,Y) = (10, 13)
        }
        public class Point
        {
            public int x;
            public int y;
            public Point(int x, int y)
            {
                this.x = x;
                this.y = y;
            }
            public static Point operator +(Point p1, Point p2)
            {
                Point p3 = new Point(0, 0);
                p3.x = p1.x + p2.x;
                p3.y = p1.y + p2.y;
                return p3;
            }

            public static Point operator >(Point p1, Point p2)
            {
                Point p3 = new Point(0, 0);
                p3.x = p1.x > p2.x ? p1.x : p2.x;
                p3.y = p1.y > p2.y ? p1.y : p2.y;
                return p3;
            }

            public static Point operator <(Point p1, Point p2)
            {
                Point p3 = new Point(0, 0);
                p3.x = p1.x < p2.x ? p1.x : p2.x;
                p3.y = p1.y < p2.y ? p1.y : p2.y;
                return p3;
            }

            public static Point operator <=(Point p1, Point p2)
            {
                Point p3 = new Point(0, 0);
                p3.x = p1.x <= p2.x ? p1.x : p2.x;
                p3.y = p1.y <= p2.y ? p1.y : p2.y;
                return p3;
            }

            public static Point operator >=(Point p1, Point p2)
            {
                Point p3 = new Point(0, 0);
                p3.x = p1.x >= p2.x ? p1.x : p2.x;
                p3.y = p1.y >= p2.y ? p1.y : p2.y;
                return p3;

            }
        }
    }
}
