List<object> lstThucDon = new List<object>();

while (true)
{
    Method.HienThiMenuChucNang();
    Console.Write("Chọn chức năng: ");
    int chon = Convert.ToInt32(Console.ReadLine());
    switch (chon)
    {
        case 1:
            {
                Method.ThemMonAn(ref lstThucDon);
            }
            ; break;
        case 2:
            {
                Method.HienThiMenu(lstThucDon);
            }
            ; break;
        case 3:
            {
                Method.XoaMonAn(ref lstThucDon);
            }
            ; break;
        case 4:
            {
                Method.CapNhatMonAn(ref lstThucDon);
            }
            ; break;
        case 5:
            {
                Method.SapXepTheoTen(lstThucDon);
            }
            ; break;
        case 6:
            {
                Method.SapXepTheoGia(lstThucDon);
            }
            ; break;

        default:
            {
                Console.Write($@"Bạn có muốn thoát? Bấm phím 7 để thoát: ");
                chon = Convert.ToInt32(Console.ReadLine());
            }
            ; break;
    }
    
    if(chon == 7)
    {
        break;
    }
}