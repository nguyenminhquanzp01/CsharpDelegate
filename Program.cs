using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

public class AddedArgs
{
  public AddedArgs(int res)
  {
    this.res = res;
  }
  public int res { get; set; }
}
public class Calculation
{
  public event EventHandler<AddedArgs>? Added;
  public int a { get; set; }
  public int b { get; set; }
  public int Add()
  {
    int res = a + b;
    OnAdded(res);
    return res;
  }
  protected virtual void OnAdded(int res) // tại sao không invoke ở add => để lớp con có thể thêm bớt hành vi trước và sau khi invoke
  {
    Added?.Invoke(this, new AddedArgs(res)); //gọi đồng bộ tất cả các hàm trong Added (Added.GetInvocationList())
  }
}
public class Program
{
  public static void Main()
  {
    Calculation cal = new() { a = 1, b = 2 };
    cal.Added += OnAddedNotification;
    cal.Add();

  }
  static void OnAddedNotification(object? sender, AddedArgs addedArgs)
  {
    Console.WriteLine($"Added! Result: {addedArgs.res}");
  }
}

