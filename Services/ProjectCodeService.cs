using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.Models;

namespace QuanLyDuAn.API.Services
{
    public class ProjectCodeService
    {
        private readonly QuanLyDuAnDbContext _context;

        public ProjectCodeService(QuanLyDuAnDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateNextProjectCodeAsync(Project project)
        {
            var rules = await _context.ProjectCodeRules.OrderBy(r => r.SortOrder).ToListAsync();
            if (!rules.Any())
            {
                // Fallback nếu không có rule nào được định nghĩa
                return $"PROJ-{DateTime.Now:yyyyMMddHHmmss}";
            }

            var codeParts = new List<string>();
            var customer = await _context.Customers.FindAsync(project.CustomerId);
            var projectType = await _context.ProjectTypes.FindAsync(project.ProjectTypeId);

            foreach (var rule in rules)
            {
                switch (rule.ElementType)
                {
                    case "CustomerType":
                        if (customer != null && customer.CustomerType == rule.ElementKey)
                        {
                            codeParts.Add(rule.ElementValue);
                        }
                        break;
                    case "ProjectType":
                        if (projectType != null && projectType.Name == rule.ElementKey)
                        {
                            codeParts.Add(rule.ElementValue);
                        }
                        break;
                    case "Year":
                        codeParts.Add(DateTime.Now.Year.ToString());
                        break;
                    case "Separator":
                        codeParts.Add(rule.ElementValue);
                        break;
                }
            }

            string prefix = string.Join("", codeParts);

            // Tìm số thứ tự tiếp theo
            var latestProject = await _context.Projects
                .Where(p => p.ProjectCode.StartsWith(prefix))
                .OrderByDescending(p => p.ProjectCode)
                .FirstOrDefaultAsync();

            int nextSequence = 1;
            if (latestProject != null)
            {
                // Tách phần cuối cùng của mã dự án để lấy số thứ tự
                var lastPart = latestProject.ProjectCode.Substring(prefix.Length);
                if (int.TryParse(lastPart, out int lastSequence))
                {
                    nextSequence = lastSequence + 1;
                }
            }

            return $"{prefix}{nextSequence:D3}"; // D3 để đảm bảo có 3 chữ số, vd: 001, 002
        }
    }
}

