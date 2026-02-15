using System.Collections.Generic;
using System.Threading.Tasks;
using HamzaGamesData;
using HamzaGamesData.DTOs;

namespace HamzaGamesBusiness
{
    public class clsPackages
    {
        clsPackagesData _PackagesData;
        public clsPackages(clsPackagesData packagesData)
        {
            _PackagesData = packagesData;
        }

        public   async Task<List<PackageDTO>> GetAllAsync()
        {
            return await _PackagesData.GetAllAsync();
        }

        public async Task<List<PackageDTO>> GetByGameIdAsync(int gameId)
        {
            return await _PackagesData.GetByGameIdAsync(gameId);
        }
         

        public async Task<PackageDTO> GetPackageByPackageIDAsync(int TelegramID)
        {
            return await _PackagesData.GetPackageByPackageIDAsync(TelegramID);
        }

        public async Task<PackageDTO> GetByIDAsync(int PackageID)
        {
            return await _PackagesData.GetByPackageIDAsync(PackageID);
        }
         

        public async Task<int> AddAsync(PackageDTO package)
        {
            return await _PackagesData.AddAsync(package);
        }

        public async Task<bool> UpdateAsync(int packageId, UpdatePackageDTO package)
        {
            return await _PackagesData.UpdateAsync(packageId, package);
        }

        public async Task<bool> DeleteAsync(int packageId)
        {
            return await _PackagesData.DeleteAsync(packageId);
        }

        public async Task<List<PackageDTO>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            return await _PackagesData.GetByPriceRangeAsync(minPrice, maxPrice);
        }

        public async Task<bool> CheckPackageExistsAsync(int packageid)
        {
            return await _PackagesData.CheckPackageExistsAsync(packageid);
        }

        public async Task<decimal> GetPackagePriceAsync(int packageId)
        {
            return await _PackagesData.GetPackagePriceAsync(packageId);
        }

        // Convenience methods
        public   async Task<List<PackageDTO>> GetAffordablePackagesAsync(decimal userBalance)
        {
            return await _PackagesData.GetByPriceRangeAsync(0, userBalance);
        }

        public   async Task<PackageDTO> GetCheapestPackageForGameAsync(int gameId)
        {
            var packages = await _PackagesData.GetByGameIdAsync(gameId);
            if (packages == null || packages.Count == 0)
                return null;

            return packages.OrderBy(p => p.PackagePrice).First();
        }

        public   async Task<PackageDTO> GetMostExpensivePackageForGameAsync(int gameId)
        {
            var packages = await _PackagesData.GetByGameIdAsync(gameId);
            if (packages == null || packages.Count == 0)
                return null;

            return packages.OrderByDescending(p => p.PackagePrice).First();
        }
    }
}