namespace C48_G04_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1-a
            //1: a) What happens when a DeliveryAddress variable is copied into another variable
            //      and the copy is modified?

            // When a DeliveryAddress variable is copied into another variable,
            // a separate copy of the value is created.
            // Modifying the copied variable does not affect the original variable. 
            #endregion

            #region Question 1-b
            //1: b) What happens when a Customer variable is copied into another variable
            //      and one variable modifies the object

            // When a Customer variable is copied into another variable,
            // both variables reference the same object.
            // Modifying the object through one variable affects the other.

            #endregion
        }
    }
}
