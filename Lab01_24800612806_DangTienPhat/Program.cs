Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Chuong trinh nhap 3 so");
int a = 0, b = 0, c = 0;
Console.WriteLine("Nhập số nguyên a: ");
a = int.Parse(Console.ReadLine());

Console.WriteLine("Nhập số nguyên b: ");
b = int.Parse(Console.ReadLine());

Console.WriteLine("Nhập số nguyên c: ");
c = int.Parse(Console.ReadLine());

//Tính giá trị
int sum = a + b + c;
int av = sum / 3;
int min = a;
int max = a;
//Tính Cộng
Console.WriteLine($"Tổng 3 số là:{a + b + c}");
//Tinh TBC
Console.WriteLine($"TBC 3 số là:{(a + b + c) / 3}");
//Tìm giá trị max
if (b > max)
    max = b;
if (c > max)
    max = c;
Console.WriteLine($"Max 3 số là:{max}");

if (b < min)
    min = b;
if (c < min)
    min = c;
Console.WriteLine($"Min 3 số là:{min}");