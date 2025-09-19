using LoanApplicationPortal.Models;

namespace LoanApplicationPortal.Data
{
  public static class SeedData
  {
    public static void Initialize(ApplicationDbContext context)
    {
      if (!context.LoanApplications.Any())
      {
        var applications = new LoanApplication[]
        {
                    new LoanApplication
                    {
                        Name = "John Doe",
                        DateOfBirth = new DateTime(1985, 5, 15),
                        Email = "john.doe@example.com",
                        Address = "123 Main Street, Lagos, Nigeria",
                        IsHomeOwner = true,
                        LoanAmount = 45000,
                        Status = ApplicationStatus.InProgress,
                        SubmissionDate = DateTime.Now.AddDays(-2)
                    },
                    new LoanApplication
                    {
                        Name = "Jane Smith",
                        DateOfBirth = new DateTime(1990, 12, 22),
                        Email = "jane.smith@example.com",
                        Address = "456 Oak Avenue, Abuja, Nigeria",
                        IsHomeOwner = false,
                        LoanAmount = 30000,
                        Status = ApplicationStatus.Approved,
                        SubmissionDate = DateTime.Now.AddDays(-5)
                    },
                    new LoanApplication
                    {
                        Name = "Michael Johnson",
                        DateOfBirth = new DateTime(1982, 3, 8),
                        Email = "michaelj@example.com",
                        Address = "789 Palm Road, Port Harcourt, Nigeria",
                        IsHomeOwner = true,
                        LoanAmount = 50000,
                        Status = ApplicationStatus.Declined,
                        SubmissionDate = DateTime.Now.AddDays(-7)
                    }
        };

        context.LoanApplications.AddRange(applications);
        context.SaveChanges();
      }
    }
  }
}