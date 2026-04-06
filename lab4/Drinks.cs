using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    public class Drinks
    {
        public int volume = 0;
        public static Random rnd = new Random();
        public virtual String GetInfo()
        {
           var str = String.Format("\nОбъем: {0}", this.volume);
            return str;
        }
    }

    public enum FruitType { яблоко, виноград, апельчин, томат }
    public class Juice: Drinks
    {
        public FruitType fruit = FruitType.яблоко;
        public bool pulp = false;//мякоть

        public override string GetInfo()
        {
            var str= "Я сок";
            str += base.GetInfo();
            str += String.Format("\nФрукт: {0}", this.fruit);
            str += String.Format("\nналичие мякоти: {0}", this.pulp ? "есть" : "нет");
            return str;
            
        }

        public static Juice Generate()
        {
            return new Juice
            {
                volume = 200 + rnd.Next(301), 
                fruit =(FruitType)rnd.Next(4),
                pulp = rnd.Next() % 2 == 0 
            };
        }

    }


    public enum SodaType { кола, фанта, спрайт, лимонад}
    public class Soda: Drinks
    {
        public SodaType type = SodaType.кола;
        public int bubbles = 0;
        public override string GetInfo()
        {
            var str = "Я газировка";
            str += base.GetInfo();
            str += String.Format("\nТип: {0}", this.type);
            str += String.Format("\nКоличетсво пузырьков: {0}", this.bubbles);
            return str;
        }

        public static Soda Generate()
        {
            return new Soda
            {
                volume = 250 + rnd.Next(251),
                type = (SodaType)rnd.Next(4),
                bubbles = 1000 + rnd.Next(9001)
            };
        }

    }


    public enum AlcoholType {вино, пиво, виски, коктейль }
    public class Alcohol: Drinks
    { 
        public double fortress = 0.0; 
        public AlcoholType type = AlcoholType.пиво;
        public override string GetInfo()
        {
            var str = "Я алкоголь";
            str += base.GetInfo();
            str += String.Format("\nКрепкость: {0}", this.fortress);
            str += String.Format("\nТип: {0}", this.type);
            return str;
        }

        public static Alcohol Generate()
        {
            return new Alcohol
            {
                volume = 100 + rnd.Next(401),
                fortress = Math.Round(4.0 + rnd.NextDouble() * 46.0, 1),
                type = (AlcoholType)rnd.Next(4),
            };
        }
    }
}
