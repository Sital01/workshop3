using System;
using System.Net.Cache;
using Workshop3;

namespace workshop3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Operators op = new Operators();
            op.Add(20, 4);
            op.Subtract(20, 4);
            op.Multiply(20, 4);
            op.Divide(20, 4);
            op.OddEvenFinder(8);


            NullOperations no = new NullOperations();
            no.PerformNullChecks();

            Ages age = new Ages();
            age.AgeCategory();
            age.CheckAge();


            Days df = new Days();
            df.FindDayIfElse();
            df.FindDaySwitch();

            Loops loops = new Loops();
            loops.Sum();
            loops.Numbers();
            loops.SumArray();


            Exceptions ex = new Exceptions();
            ex.Number();
            ex.Password();
        }
    }
}
