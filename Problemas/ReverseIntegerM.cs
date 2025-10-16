
//Input: x = 123
//Output: 321

//Input: x = -123
//Output: -321

//Input: x = 120
//Output: 21
namespace EstructuraDatos.Problemas
{
    public class ReverseIntegerM
    {
        

        public int rever(int x)
        {
            bool negativo = false;
            int reverso = 0;

            if (x < 0)
            {
                negativo = true;
                x = x * -1;
            }

            while (x != 0)
            {

                if (reverso > int.MaxValue / 10 || reverso < int.MinValue / 10)
                    return 0;

                 x = x / 10;
                reverso = reverso * 10 + x % 10;

            }

            if (negativo != false)
                reverso = reverso * -1;

            return reverso;
        }

        public int reverLet(int x)
        {
            int n = x;
            int rev = 0;
            while (n != 0)
            {
                if ((long)rev * 10 + (long)n % 10 > (long)Int32.MaxValue
                    || (long)rev * 10 + (long)n % 10 < (long)Int32.MinValue
                )
                {
                    return 0;
                }

                rev = rev * 10 + n % 10;
                n /= 10;
            }
            return rev;
        }
    }
}
