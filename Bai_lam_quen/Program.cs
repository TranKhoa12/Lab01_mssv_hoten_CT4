
// Nhận diện ký tự tiếng Việt
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Chương trình nhập 03 số nguyên");
// Khai báo 3 số nguyên
int a = 0, b = 0, c = 0;

// Nhập 3 số nguyên
Console.Write("Nhập số a: ");
//a = int.Parse(Console.ReadLine());
// Nếu đúng là số thì biến checkA = true. 
// Và kết quả sẽ được gán cho biến a (out a).
bool checkA = int.TryParse(Console.ReadLine(), out a);


Console.Write("Nhập số b: ");
bool checkB = int.TryParse(Console.ReadLine(), out b);

Console.Write("Nhập số c: ");
bool checkC = int.TryParse(Console.ReadLine(), out c);

// NẾU TẤT CẢ KIỂM TRA = TRUE thì thực hiện các tính toán
if (checkA && checkB && checkC)
{
    int tong = a + b + c; // cộng 3 số
    int tich = a * b * c; // nhân 3 số
    int TBC = tong / 3;
    int max = a;

    if (b > max)
    {
        max = b;
    }
    if (c > max)
    {
        max = c;
    }

    //Console.WriteLine("Tổng và tích 3 số là: {0}, {1}", tong, tich);
    Console.WriteLine($"Tổng và tích 3 số là: {tong}, {tich}");
    Console.WriteLine($"TBC 3 số là: {TBC}");
    Console.WriteLine($"Giá trị lớn nhất là: {max}");
}
else
{
    Console.WriteLine("Có gì đó sai sai! check lại các giá trị nhập.");
}    




