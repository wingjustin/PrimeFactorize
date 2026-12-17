using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prime_factorize
{
    public class MontgomeryModuleMultiply
    {
        /*
            ** reducing
              x/r mod n
            = x(r/r)/r mod n
            = x(-n'n + 1)/r mod n
            = (-n'nx + lrn + x)/r mod n
            = [n(-n'x + lr) + x]/r mod n

            let q := n'x mod r

            = [n(-q + l'r) + x]/r mod n
            = (-qn + x)/r mod n

        ---------------------------------------------

            * find n' 
            
            ax = q*2^k + 1

            axax = (q*2^k)^2 + 2*q*2^k + 1
                 = (q*2^k)^2 + 2*q*2^k + 2 - 1
                 = (q*2^k)^2 + 2(q*2^k + 1) - 1
                 = (q*2^k)^2 + 2ax - 1
	 
            2ax  = axax - (q*2^k)^2 + 1

            ax(2 - ax) = -qq*2^(2k) + 1

            ax(2 - ax)[2 - ax(2 - ax)] = q'*2^(4k) + 1

         */

        long mod;

        long n;
        long n_;// n'
        int rPow;//r=2^(rPow) (space)
        int ePow;//2^(ePow) (CRT)

        public MontgomeryModuleMultiply(long mod)
        {
            init(mod);
        }

        private void init(long mod)
        {
            if (!(mod > 1))
                throw new ArgumentException("mod <= 1 !!");

            this.mod = mod;

            long n = mod;
            long n_ = 1;
            int rPow = 0;
            int ePow = 0;

            while ((n & 1) == 0)
            {
                n >>= 1;
                ePow++;
            }

            while ((n >> ++rPow) > 0) ;

            //fast inverse trick
            int temp = 1;
            long mask = 0;
            while ((temp = temp << 1) < rPow)
            {
                mask = (1L << temp) - 1;
                n_ = n_ * (2 - n_ * n);
                /*useless
                if(n_ < 0)
                {
                    n_ *= -1;
                    n_ = n_ & mask;
                    n_ = (1 << temp) - n_;
                }
                else
                    n_ = n_ & mask;*/
                n_ = n_ & mask;
            }
            mask = (1L << rPow) - 1;
            n_ = n_ * (2 - n_ * n);
            n_ = n_ & mask;

            this.n = n;
            this.n_ = n_;
            this.rPow = rPow;
            this.ePow = ePow;
        }

        private long reduce(long x) // x / r
        {
            long r = 1 << this.rPow;
            long q = ((x & (r - 1)) * this.n_) & (r - 1);
            long a = (x - q * this.n) >> this.rPow;

            if (a < 0)
                a += n;

            return a;
        }

        public long Multiply(long x, long y)
        {
            return reduce(y * x);
        }

        public long Result()
        {
            return 0;
        }
    }
}
