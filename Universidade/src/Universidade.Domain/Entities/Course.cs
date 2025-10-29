using System;

namespace Universidade.Domain.Entities
{
    public class Course
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Name { get; private set; } = "";
        public string Code { get; private set; } = ""; // ex.: INF-101
        public int Credits { get; private set; }
        public string Department { get; private set; } = "";

        public Course(string name, string code, int credits, string department)
        {
            Update(name, code, credits, department);
        }

        public void Update(string name, string code, int credits, string department)
        {
            Name = name?.Trim() ?? "";
            Code = code?.Trim() ?? "";
            Credits = credits;
            Department = department?.Trim() ?? "";
        }
    }
}
