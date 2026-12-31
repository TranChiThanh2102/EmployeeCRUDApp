using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace EmployeeComponent.Data
{
    /// <summary>
    /// Đại diện cho một nhân viên trong hệ thống quản lý/CRUD.
    /// Giữ đóng gói (encapsulation) bằng cách dùng private field + property tường minh.
    /// </summary>
    public class Employee
    {
        // Bộ đếm dùng chung cho toàn bộ class để sinh ID tăng dần (thread-safe).
        private static int _nextId = 0;

        // Các field nội bộ (private) - chỉ truy cập trực tiếp bên trong class.
        private int _id = 0;
        private string _name = string.Empty;
        private decimal _annualSalary = 0;
        private char _gender = '\0';
        private bool _isManager = false;

        /// <summary>
        /// Mã định danh duy nhất của nhân viên (chỉ cho đọc, không cho sửa từ bên ngoài).
        /// </summary>
        public int Id
        {
            get
            {
                return _id;
            }
        }

        /// <summary>
        /// Tên nhân viên; tự chuẩn hóa null thành chuỗi rỗng để tránh NullReferenceException.
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value ?? string.Empty;
            }
        }

        /// <summary>
        /// Lương năm của nhân viên.
        /// </summary>
        public decimal AnnualSalary
        {
            get
            {
                return _annualSalary;
            }
            set
            {
                _annualSalary = value;
            }
        }

        /// <summary>
        /// Giới tính (ký tự đại diện, ví dụ 'M', 'F').
        /// </summary>
        public char Gender
        {
            get
            {
                return _gender;
            }
            set
            {
                _gender = value;
            }
        }

        /// <summary>
        /// Cờ đánh dấu có phải quản lý hay không.
        /// </summary>
        public bool IsManager
        {
            get
            {
                return _isManager;
            }
            set
            {
                _isManager = value;
            }
        }

        // Constructor không tham số: tự cấp ID nguyên tử (atomic) bằng Interlocked.
        public Employee() => _id = Interlocked.Increment(ref _nextId);

        // Constructor có tham số: gọi : this() trước để luôn được cấp ID, sau đó gán dữ liệu.
        public Employee(string Name, decimal AnnualSalary, char Gender, bool IsManager) : this()
        {
            _name = Name ?? string.Empty;
            _annualSalary = AnnualSalary;
            _gender = Gender;
            _isManager = IsManager;
        }

        /// <summary>
        /// Trả về chuỗi thông tin nhân viên đã căn lề để in ra console.
        /// </summary>
        public string GetEmployeeInformation()
        {
            // Căn trái theo độ rộng cố định (-6, -15, ...) để giảm lệch cột khi in.
            string EmployeeInformation = $"{Id,-6}\t" +
                $"{Name,-15}\t" +
                $"{AnnualSalary,-15}\t" +
                $"{Gender,-7}\t" +
                $"{IsManager,-6}";
            return EmployeeInformation;
        }
    }
}