using SharkAttack.Domain;
using SharkAttack.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharkAttack.Application
{
    public class SharkAttackService
    {
        DapperRepository _dapperRepo = new DapperRepository();

        public int GetTotalAttacks()
        {
            return _dapperRepo.GetTotalAttacks();
        }

        public double GetFatalityRate()
        {
            return _dapperRepo.GetFatalityRate();
        }

        public Dictionary<int, int> GetAttacksByYear()
        {
            return _dapperRepo.GetAttacksByYear();
        }

        public Dictionary<string, int> GetAttacksByActivity()
        {
            return _dapperRepo.GetAttacksByActivity();
        }

        public IEnumerable<string> GetAllCountries()
        {
            return _dapperRepo.GetAllCountries();
        }

        public IEnumerable<Attack> GetAllAttacksByCountryName(string country)
        {
            return _dapperRepo.GetAllAttacksByCountryName(country);
        }
    }
}
