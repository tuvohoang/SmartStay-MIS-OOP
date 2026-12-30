using System;

namespace SmartStay.NgoaiLe
{
    /// <summary>
    /// Lớp ngoại lệ nghiệp vụ gốc của hệ thống SmartStay MIS (Custom Exception Hierarchy).
    /// </summary>
    public class SmartStayDomainException : Exception
    {
        public string MaQuyTac { get; }

        public SmartStayDomainException(string maQuyTac, string message)
            : base(message)
        {
            MaQuyTac = maQuyTac;
        }
    }
}
