using LoanApplicationPortal.Models;
using LoanApplicationPortal.Data;
using Microsoft.EntityFrameworkCore;

namespace LoanApplicationPortal.Services
{
  public class LoanService : ILoanService
  {
    private readonly ApplicationDbContext _context;

    public LoanService(ApplicationDbContext context)
    {
      _context = context;
    }

    public async Task<List<LoanApplication>> GetApplicationsAsync()
    {
      return await _context.LoanApplications.ToListAsync();
    }

    public async Task<LoanApplication?> GetApplicationAsync(int id)
    {
      return await _context.LoanApplications.FindAsync(id);
    }

    public async Task AddApplicationAsync(LoanApplication application)
    {
      _context.LoanApplications.Add(application);
      await _context.SaveChangesAsync();
    }

    public async Task UpdateApplicationAsync(LoanApplication application)
    {
      _context.LoanApplications.Update(application);
      await _context.SaveChangesAsync();
    }

    public async Task DeleteApplicationAsync(int id)
    {
      var application = await _context.LoanApplications.FindAsync(id);
      if (application != null)
      {
        _context.LoanApplications.Remove(application);
        await _context.SaveChangesAsync();
      }
    }
  }
}