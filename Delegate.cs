public class Delegate
{
  static void bark()
  {
    Console.WriteLine("wof");
  }
  static void scream()
  {
    Console.WriteLine("ahhh");
  }
  public delegate void Handler();
  static void Test()
  {
    Handler h = bark;
    h += scream;
  }
}