// 🛡️ Quản lý Đội Quân (Army Manager)
// 
// Xây dựng chương trình Console quản lý các nhân vật trong một đội quân, áp dụng các kiến thức cốt lõi của lập trình hướng đối tượng (OOP).
// 
// Yêu cầu kỹ thuật & Tư duy OOP:
// - Ngôn ngữ: C# (hoặc ngôn ngữ hướng đối tượng tương đương).
// - OOP: Class, Object, Constructor, Property, Encapsulation, Inheritance, Abstract Class, Interface, Polymorphism.
// - Cơ bản: Mảng, Hàm, Vòng lặp, Menu điều khiển Console.
// 
// Cấu trúc chương trình
// Bước 1: Thiết kế Abstract Class Character
// Lớp nền tảng cho mọi nhân vật:
// - Thuộc tính: Id, Name, HP, AttackPower.
// - Phương thức: ShowInfo() (là Abstract Method để các lớp con định nghĩa chi tiết).
// 
// Bước 2: Xây dựng các lớp kế thừa
// Tạo các lớp cụ thể kế thừa từ Character:
// - Warrior (Chiến binh): Ví dụ: Leon (HP: 120, Attack: 25).
// - Archer (Cung thủ): Ví dụ: Robin (HP: 80, Attack: 35).
// - Yêu cầu: Override ShowInfo() để hiển thị thông tin đặc thù của từng lớp.
// 
// Bước 3: Định nghĩa Interface IAttack
// Quy định hành vi tấn công:
// - Phương thức: Attack(Character target)
// - Quy tắc: Cả Warrior và Archer đều phải cài đặt (implement) giao diện này.
// - Logic: Khi tấn công, đối phương sẽ bị trừ HP dựa trên AttackPower của người tấn công.
// 
// Bước 4: Quản lý dữ liệu
// - Cấu trúc lưu trữ: Character[] characters = new Character[100];
// - Biến quản lý: Sử dụng biến count để theo dõi số lượng nhân vật hiện có trong mảng.
// 
// Chức năng chính (Menu Console)
// Giao diện điều khiển chương trình:
// ===== ARMY MANAGER =====
// 1. Thêm Warrior
// 2. Thêm Archer
// 3. Hiển thị danh sách
// 4. Tấn công
// 5. Thoát
// ------------------------
// Lựa chọn:
// 
// Chi tiết các phương thức cần triển khai:
// - AddWarrior() / AddArcher(): Nhập thông tin (Tên, HP, Attack) và thêm vào mảng.
// - ShowAll(): Duyệt mảng và in thông tin chi tiết từng nhân vật.
// - Battle():
//   + Hiển thị danh sách nhân vật để chọn người tấn công và mục tiêu.
//   + Thực hiện logic trừ HP.
//   + Thông báo: Nếu HP <= 0, nhân vật mục tiêu bị hạ gục.
// - Menu(): Vòng lặp chạy chương trình chính.

using Baitapclassvainterface;

Character[] characters = new Character[100];
int Count = 0;

void AddWarrior()
{
    Console.WriteLine("Nhap ten nhan vat:");
    string name = Console.ReadLine();
    Console.WriteLine("Nhap Hp:");
    int hp = int.Parse(Console.ReadLine());
    Console.WriteLine("Nhap chi so tan cong:");
    int attack =  int.Parse(Console.ReadLine());
    characters[Count++] = new Warrior(Count, name, hp, attack);
}

void AddArcher()
{
    Console.WriteLine("Nhap ten nhan vat:");
    string name = Console.ReadLine();
    Console.WriteLine("Nhap Hp:");
    int hp = int.Parse(Console.ReadLine());
    Console.WriteLine("Nhap chi so tan cong:");
    int attack =  int.Parse(Console.ReadLine());
    characters[Count++] = new Archer(Count, name, hp, attack);
}

void ShowAll()
{
    if (Count == 0)
    {
        Console.WriteLine("Danh sách trong");
        return;
    }

    for (int i = 0; i < Count; i++)
    {
        Console.Write($"{i + 1}. ");
        characters[i].ShowInfo();
    }
}

void Battle()
{
    if (Count < 2)
    {
        Console.WriteLine("Can 2 nhan vat de thuc hien chien dau");
        return;
    }
    ShowAll();
    Console.WriteLine("Chon nhan vat de tan cong:");
    int nguoiTanCong =  int.Parse(Console.ReadLine()) - 1;
    Console.WriteLine("Chon muc tieu tan cong:");
    int mucTieuTanCong = int.Parse(Console.ReadLine()) - 1;
    if (nguoiTanCong < 0 || nguoiTanCong >= Count || mucTieuTanCong < 0 || mucTieuTanCong >= Count)
    {
        Console.WriteLine("Vui long nhap lua chon hop le!");
        return;
    }
    if (nguoiTanCong == mucTieuTanCong)
    {
        Console.WriteLine("Khong the tan cong chinh minh");
        return;
    }
    Character attacker = characters[nguoiTanCong];
    Character target = characters[mucTieuTanCong];
    ((IAttack)attacker).Attack(target);
}
do
{
    Console.WriteLine("Nhap lua chon cua ban:");
    Console.WriteLine("1. Them Warrior");
    Console.WriteLine("2. Them Archer");
    Console.WriteLine("3. Hien thi danh sách");
    Console.WriteLine("4. Tan cong");
    Console.WriteLine("5. Thoat");
    string choice = Console.ReadLine();
    if (choice == "1")
    {
        AddWarrior();
    }
    else if (choice == "2")
    {
        AddArcher();
    }
    else if (choice == "3")
    {
        ShowAll();
    }
    else if (choice == "4")
    {
        Battle();
    }
    else if (choice == "5")
    {
        break;
    }
} while (true);