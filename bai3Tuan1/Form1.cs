namespace bai3Tuan1

{
    public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    // Sự kiện khi Form được tải lên lần đầu
    private void Form1_Load(object sender, EventArgs e)
    {
        // Yêu cầu: con trỏ đặt tại Textbox
        txtNhapSo.Focus();
    }

    // Sự kiện khi nhấn nút "Cập nhật" (hoặc nhấn Enter)
    private void btnCapNhat_Click(object sender, EventArgs e)
    {
        int so;
        // Yêu cầu: kiểm tra dữ liệu nhập
        if (int.TryParse(txtNhapSo.Text, out so))
        {
            // Thêm số vừa nhập vào ComboBox
            cboSo.Items.Add(so);
            // Xóa nội dung Textbox
            txtNhapSo.Clear();
            // Đặt con trỏ lại Textbox
            txtNhapSo.Focus();
        }
        else
        {
            // Báo lỗi nếu dữ liệu không hợp lệ
            MessageBox.Show("Vui lòng nhập một số nguyên hợp lệ!", "Lỗi Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtNhapSo.SelectAll();
            txtNhapSo.Focus();
        }
    }

    // Sự kiện khi chọn 1 số trên Combobox
    private void cboSo_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Xóa danh sách ước số cũ trong ListBox
        lstUocSo.Items.Clear();

        // Nếu không có mục nào được chọn thì dừng lại
        if (cboSo.SelectedItem == null) return;

        // Lấy số đang được chọn
        int soDaChon = (int)cboSo.SelectedItem;

        // Tìm và hiển thị các ước số vào ListBox
        for (int i = 1; i <= soDaChon; i++)
        {
            if (soDaChon % i == 0)
            {
                lstUocSo.Items.Add(i);
            }
        }
    }

    // Sự kiện khi nhấn nút "Tổng các ước số"
    private void btnTong_Click(object sender, EventArgs e)
    {
        int tong = 0;
        // Yêu cầu: dựa vào các ước số trên Listbox
        foreach (int uocSo in lstUocSo.Items)
        {
            tong += uocSo;
        }
        MessageBox.Show("Tổng các ước số là: " + tong, "Thông Báo");
    }

    // Sự kiện khi nhấn nút "Số lượng các ước số chẵn"
    private void btnSoChan_Click(object sender, EventArgs e)
    {
        int dem = 0;
        // Yêu cầu: dựa vào các ước số trên Listbox
        foreach (int uocSo in lstUocSo.Items)
        {
            if (uocSo % 2 == 0)
            {
                dem++;
            }
        }
        MessageBox.Show("Số lượng các ước số chẵn là: " + dem, "Thông Báo");
    }

    // Hàm phụ để kiểm tra số nguyên tố
    private bool KiemTraSoNguyenTo(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0) return false;
        }
        return true;
    }

    // Sự kiện khi nhấn nút "Số lượng các ước số nguyên tố"
    private void btnSoNguyenTo_Click(object sender, EventArgs e)
    {
        int dem = 0;
        // Yêu cầu: dựa vào các ước số trên Listbox
        foreach (int uocSo in lstUocSo.Items)
        {
            if (KiemTraSoNguyenTo(uocSo))
            {
                dem++;
            }
        }
        MessageBox.Show("Số lượng các ước số nguyên tố là: " + dem, "Thông Báo");
    }

    // Sự kiện khi nhấn nút "Thoát"
    private void btnThoat_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
}
