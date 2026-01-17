

namespace OTUSReflection
{
    internal class F
    {
        public int i1 = 1;
        public int i2 = 2;
        public int i3 = 3;
        public int i4 = 4;
        public int i5 = 5;
        public F()
        {
            
        }
        static public F GetInst()
        {
            Random random = new();
            var maxValue = 20;
            return new F(random.Next(maxValue), random.Next(maxValue),
              random.Next(maxValue),
              random.Next(maxValue), random.Next(maxValue));
        }

        public F(int i1, int i2, int i3, int i4, int i5)
        {
            this.i1 = i1;
            this.i2 = i2;
            this.i3 = i3;
            this.i4 = i4;
            this.i5 = i5;
        }
    }
}
