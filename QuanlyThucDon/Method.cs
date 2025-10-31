public class Method
{
    public static void HienThiMenuChucNang()
    {
        Console.WriteLine($@"
        1/ Thêm món ăn
        2/ Hiển thị menu
        3/ Xoá món ăn
        4/ Cập nhật món ăn (đổi TÊN và/hoặc GIÁ theo MÃ)
        5/ Sắp xếp & hiển thị theo TÊN (tăng dần)
        6/ Sắp xếp & hiển thị theo GIÁ (tăng dần)
        7/ Thoát
        ");
    }

    public static void ThemMonAn(ref List<object> dsMon)
    {
        Console.Write("Nhập mã: ");
        
        int maMonAn = Convert.ToInt32(Console.ReadLine());
        Console.Write("Nhập tên món: ");
        string tenMon = Console.ReadLine();
        Console.Write($@"Nhập đơn giá: ");
        int Gia = Convert.ToInt32(Console.ReadLine());

        //Kiểm tra mã có trùng ko
        // Kiểm tra trùng tên (không phân biệt hoa thường)
        var monTrung = dsMon.Find(m =>
            ((dynamic)m).maMonAn == maMonAn ||
            ((dynamic)m).tenMon.Equals(tenMon, StringComparison.OrdinalIgnoreCase)
        );

        if (monTrung != null)
        {
            Console.WriteLine(" Lỗi: Món ăn bị trùng mã hoặc trùng tên!");
        }
        else
        {
            //đã có 3 thông tin đưa vào List
            int i = 0;
            var obThucdon = new
            {
                i = i + 1,
                maMonAn = maMonAn,
                tenMon = tenMon,
                Gia = Gia,
                
            };
            //Thêm thông tin
            dsMon.Add(obThucdon);
            Console.Write("Thêm thánh công");
        }
    }
    public static void HienThiMenu(List<object> dsMon)
    {
        foreach(dynamic item in dsMon)
        {
            Console.WriteLine($@"{item.i}{"/"} [{item.maMonAn}] {item.tenMon} - {item.Gia}");
        }
    }
    public static void XoaMonAn(ref List<object> dsMon)
    {
        Console.Write("Nhập chỉ số cần xóa (CHỈ SỐ): ");
        int chisocanXoa = Convert.ToInt32(Console.ReadLine());

        //Nếu tìm thấy thì index sẽ khác -1
        for(int i = 1 ; i < dsMon.Count();i++)
        {
            if (1 < chisocanXoa && chisocanXoa < dsMon.Count() )
        { 
            Console.WriteLine($@"Xóa thành công");
            dsMon.RemoveAt(chisocanXoa -1);
            break;   
        }
        else
        {
            Console.WriteLine($@"báo lỗi, không xoá");
            break;
        }
        }
        
    }
    public static void CapNhatMonAn(ref List<object> dsMon)
    {
        Console.Write("Nhập MÃ cần cập nhật:");
        int maCapNhat = Convert.ToInt32(Console.ReadLine());
        //Dùng hàm find index để tìm ra index công việc cần xóa
        int indexUpdate = dsMon.FindIndex((dynamic item) => item.maMonAn == maCapNhat);
        if (indexUpdate != -1)
        {
            Console.Write("Tên mới (bỏ trống nếu giữ nguyên): ");
            string tenMon = Console.ReadLine();
            Console.Write("Tên mới (bỏ trống nếu giữ nguyên): ");
            string Gia = Console.ReadLine();

            // Lấy thông tin cũ
        dynamic monCu = dsMon[indexUpdate];

        // Nếu người dùng nhập tên rỗng hoặc chỉ khoảng trắng → giữ nguyên
        if (string.IsNullOrWhiteSpace(tenMon))
            tenMon = monCu.tenMon;

        // Nếu người dùng nhập giá rỗng → giữ nguyên
        int giaMoi;
        if (string.IsNullOrWhiteSpace(Gia))
            giaMoi = monCu.Gia;
        else
        {
            // Kiểm tra nếu người dùng nhập không phải số
            if (int.TryParse(Gia, out int gia))
                giaMoi = gia;
            else
            {
                Console.WriteLine("Giá không hợp lệ, giữ nguyên giá cũ.");
                giaMoi = monCu.Gia;
            }
        }

        // Cập nhật lại món ăn
        dsMon[indexUpdate] = new
        {
            i = monCu.i,
            maMonAn = maCapNhat,
            tenMon = giaMoi,
            Gia = giaMoi
        };

        Console.WriteLine("✅ Cập nhật thành công!");
    }

        else
        {
            Console.WriteLine(" Không tìm thấy món ăn có mã này!");
        }
    }
    public static void SapXepTheoTen(List<object> dsMon)
    {
        Console.WriteLine($@"=> Danh sách (theo TÊN)");
        var ds = dsMon.OrderBy((dynamic item) => item.tenMon).ToList();
        foreach(dynamic item in ds)
        {
            Console.WriteLine($@"{item.i}{"/"} [{item.maMonAn}] {item.tenMon} - {item.Gia}");
        }
    }
    public static void SapXepTheoGia(List<object> dsMon)
    {
        Console.WriteLine($@"=> Danh sách (theo GIÁ)");
        var ds = dsMon.OrderBy((dynamic item) => item.Gia).ToList();
        foreach(dynamic item in ds)
        {
            Console.WriteLine($@"{item.i}{"/"} [{item.maMonAn}] {item.tenMon} - {item.Gia}");
        }
    }
}