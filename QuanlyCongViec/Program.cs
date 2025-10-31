using System.Text.Json;

List<object> lstTodo = new List<object>();


while (true)
{
    Method.HienThiChucNang();
    Console.Write("Nhập 1 chức năng: ");
    int chucnang = Convert.ToInt32(Console.ReadLine());
    switch (chucnang)
    {
        case 1:
            {
                Method.ThemCongViecVaoDanhSach(ref lstTodo);
            }
            ; break;

        case 2:
            {
                Method.hienThiCongViec(lstTodo);
            }
            ; break;

        case 3:
            {
                Method.capNhatThongTin(ref lstTodo);
            }
            ; break;

        case 4:
            {
                Method.xoaCongViec(ref lstTodo);
            }
            ; break;

        case 5:
            {
                Method.timKiemCongViecTheoTen(lstTodo);
            }
            ; break;

        case 6:
            {
                Method.tickHoanThanhCongViec(ref lstTodo);
            }
            ; break;

        case 7:
            {
                Method.sapXepChuaHoanThanh(lstTodo);
            }
            ; break;
        default:
            {
                Console.WriteLine("Bạn có muốn thoát? . Nhập số 9 để thoát?");
                chucnang = Convert.ToInt32(Console.ReadLine());
            }
            ; break;
    }
    
    if(chucnang == 9)
    {
        break;
    }
}