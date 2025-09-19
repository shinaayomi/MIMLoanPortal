using LoanApplicationPortal.Models;

namespace LoanApplicationPortal.Services
{
  public interface ILoanService
  {
    Task<List<LoanApplication>> GetApplicationsAsync();
    Task<LoanApplication?> GetApplicationAsync(int id);
    Task AddApplicationAsync(LoanApplication application);
    Task UpdateApplicationAsync(LoanApplication application);
    Task DeleteApplicationAsync(int id);
  }
}