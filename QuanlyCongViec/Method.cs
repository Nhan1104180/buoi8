public class Method
{
    public static void HienThiChucNang()
    {
        Console.WriteLine($@"
            ------------- Hãy chọn 1 trong những chức năng sau của TodoApp -----------------
            1. Thêm công việc vào danh sách
            2. Hiển thị danh sách công việc
            3. Cập nhật thông tin công việc (tên, giữ nguyên trạng thái)
            4. Xóa công việc theo **mã**
            5. Tìm kiếm công việc theo **tên** (không phân biệt hoa/thường)
            6. Đánh dấu (tick) hoàn thành công việc theo **mã**
            7. Sắp xếp và hiển thị **các công việc CHƯA hoàn thành** theo thứ tự (tùy chọn:
            theo tên hoặc theo mã)
            9. Thoát        
        ");
    }

    public static void ThemCongViecVaoDanhSach(ref List<object> lstCongViec)
    {
        //thêm maCongViec (int),tenCongViec (string),trangThai : false
        Console.Write("Nhập mã công việc: ");
        int maCongViec = Convert.ToInt32(Console.ReadLine());
        
       //Tìm ra object trong list dựa  vào mã
        var kiemtramacongviec = lstCongViec.FindIndex((dynamic item) => item.maCongViec == maCongViec);
        if (kiemtramacongviec == -1)
        {
        Console.Write("Nhập tên công việc: ");
        string tenCongViec = Console.ReadLine();
        bool trangThai = false;
            //đã có 3 thông tin đưa vào list
            var newCongViec = new
            {
                maCongViec = maCongViec,
                tenCongViec = tenCongViec,
                trangThai = trangThai
            };
            //Đưa object công việc vào list
            lstCongViec.Add(newCongViec);
        }
        else
        {
            Console.WriteLine("thông báo lỗi và không thêm");
        }        
    }
    public static void hienThiCongViec(List<object> lstCongViec)
    {
        foreach (dynamic item in lstCongViec)
        {
            Console.WriteLine($@"{item.maCongViec} - {item.tenCongViec} - {item.trangThai}");
        }
    }
    public static void capNhatThongTin(ref List<object> lstCongViec)
    {
        Console.Write("Nhập mã công việc thay đổi:");
        int maCongViecUpdate = Convert.ToInt32(Console.ReadLine());
        //Tìm ra object trong list dựa  vào mã
        int indexUpdate = lstCongViec.FindIndex((dynamic item) => item.maCongViec == maCongViecUpdate);
        if (indexUpdate != 1)
        {
            //Cập nhập bằng cách lấy ra index của người dùng nhập để tìm phần tử trong list và gán nó lại = phần tử khác
            bool trangThai = ((dynamic)lstCongViec[indexUpdate]).trangThai;
            Console.WriteLine($@"Nhập tên công việc cần thay đổi");
            lstCongViec[indexUpdate] = new
            {
                maCongViec = maCongViecUpdate,
                tenCongViec = Console.ReadLine(),
                trangThai = trangThai
            };
        }
        else
        {
            Console.Write("Không tìm thấy mã tương ứng");
        }
    }
    public static void xoaCongViec(ref List<object> lstCongViec)
    {
        Console.Write("Nhập mã công việc cần xóa:");
        int maCongViecCanXoa = Convert.ToInt32(Console.ReadLine());
        //Tìm ra object trong list dựa  vào mã
        int indexUpdate = lstCongViec.FindIndex((dynamic item) => item.maCongViec == maCongViecCanXoa) ;
        if (indexUpdate != -1)
        {
            lstCongViec.Remove(maCongViecCanXoa);
            Console.Write("Xóa thành công");
        }
        else
        {
            Console.WriteLine($@"Không tìm thấy ");
        }
    }
    public static void timKiemCongViecTheoTen(List<object> lstCongViec)
    {
        Console.WriteLine($@"Nhập tên công việc cần tìm:");
        string tuKhoa = Console.ReadLine();
        List<object> lstCongViecTimKiem = lstCongViec.FindAll((dynamic item) => item.tenCongViec.ToString().ToLower().Contains(tuKhoa));
        if (lstCongViecTimKiem.Count() > 0)
        {
            foreach (dynamic item in lstCongViecTimKiem)
            {
                Console.WriteLine($@"{item.maCongViec} - {item.tenCongViec} - {item.trangThai}");
            }
        }
        else
        {
            Console.WriteLine($@"Không tìm thấy chữ {tuKhoa}");
        }
    }

    public static void tickHoanThanhCongViec(ref List<object> lstCongViec)
    {
        Console.Write("Nhập mã công việc hoàn thành:");
        int maCongViecHoanThanh = Convert.ToInt32(Console.ReadLine());
        //Tìm ra object trong list dựa  vào mã
        int indexHoanThanh = lstCongViec.FindIndex((dynamic item) => item.maCongViec == maCongViecHoanThanh);
        if (indexHoanThanh != 1)
        {
            //Cập nhập bằng cách lấy ra index của người dùng nhập để tìm phần tử trong list và gán nó lại = phần tử khác
            lstCongViec[indexHoanThanh] = new
            {
                maCongViec = maCongViecHoanThanh,
                tenCongViec = ((dynamic)lstCongViec[indexHoanThanh]).tenCongViec,
                trangThai = true
            };
        }
        else
        {
            Console.Write("Không tìm thấy mã tương ứng");
        }
    }
    public static void sapXepChuaHoanThanh(List<object> lstCongViec)
    {
        Console.Write("Chọn tiêu chí sắp xếp(a:tên, b:mã): ");
        string chon = Console.ReadLine(); ;

        if(chon == "a")
        {
            var lstTodoOrderTenCongViec = lstCongViec
            .Where((dynamic item) => item.trangThai == false)    // Lọc các công việc chưa hoàn thành
            .OrderBy((dynamic item) => item.tenCongViec)                         // Sắp xếp theo tên tăng dần
            .ToList();
            foreach (dynamic item in lstTodoOrderTenCongViec)
            {
                Console.WriteLine($@"{item.maCongViec} - {item.tenCongViec} - {item.trangThai}");
            }
        }else if (chon == "b")
        {
                var lstTodoOrderTheoMa = lstCongViec
                .Where((dynamic item) => item.trangThai == false)    // Lọc các công việc chưa hoàn thành
                .OrderBy((dynamic item) => item.maCongViec)          // Sắp xếp theo tên tăng dần
                .ToList();
            foreach (dynamic item in lstTodoOrderTheoMa)
            {
                Console.WriteLine($@"{item.maCongViec} - {item.tenCongViec} - {item.trangThai}"); 
            }
        }
        else
        {
            Console.WriteLine("Lỗi ! chỉ Chọn  sắp xếp(a:tên, b:mã):");
        }       
    } 
    

}