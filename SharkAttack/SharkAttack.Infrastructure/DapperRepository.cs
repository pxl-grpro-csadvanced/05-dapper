using Dapper;
using Microsoft.Data.SqlClient;
using SharkAttack.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace SharkAttack.Infrastructure
{
    public class DapperRepository
    {
        private const string ConnectionString = "Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=SharkAttacks;Data Source=.\\sqlexpress;TrustServerCertificate=True";

        #region 1.OverallStats
        public int GetTotalAttacks()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                return conn.ExecuteScalar<int>("SELECT COUNT(*) FROM SharkAttacks");
            }
        }

        public double GetFatalityRate()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                int fatalCount = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM SharkAttacks WHERE Fatal = 'Y'");
                int totalCount = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM SharkAttacks");
                double fatalRate = (fatalCount / (double)totalCount) * 100;
                return fatalRate;
            }
        }
        #endregion

        #region 2.YearlySharkAttacks
        /// <summary>
        /// GetAttacksByYear geeft een Dictionary terug met key-value pair van jaar-hoeveelheid
        /// </summary>
        /// <returns>Alle jaartallen met de hoeveelheid aanvallen per jaar</returns>
        public Dictionary<int, int> GetAttacksByYear()
        {
            Dictionary<int, int> attacksByYear = new();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                foreach (var item in conn.Query("SELECT Year, COUNT(*) AS AttackCount FROM SharkAttacks GROUP BY Year HAVING Year <> 0 ORDER BY Year"))
                {
                    attacksByYear.Add(item.Year, item.AttackCount);
                }
            }
            return attacksByYear;
        }
        #endregion

        #region DangerousActivities
        /// <summary>
        /// GetAttacksByActivity geeft een Dictionary terug met key-value pair van activiteit-hoeveelheid
        /// </summary>
        /// <returns>Alle activiteiten met de hoeveelheid gerelateerde aanvallen</returns>
        public Dictionary<string, int> GetAttacksByActivity()
        {
            Dictionary<string, int> attacksByActivities = new();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                foreach (var item in conn.Query("SELECT Activity, COUNT(*) AS AttackCount FROM SharkAttacks GROUP BY Activity ORDER BY AttackCount DESC"))
                {
                    attacksByActivities.Add(item.Activity, item.AttackCount);
                }
            }
            return attacksByActivities;
        }
        #endregion

        #region AttacksByCountry
        public IEnumerable<string> GetAllCountries()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                return conn.Query<string>("SELECT DISTINCT country FROM SharkAttacks ORDER BY COUNTRY");
            }
        }

        public IEnumerable<Attack> GetAllAttacksByCountryName(string country)
        {
            List<Attack> sharkAttacks = new();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                return conn.Query<Attack>("SELECT * FROM SharkAttacks WHERE COUNTRY = @Country ORDER BY DATE DESC", new { Country = country });
            }
        }
        #endregion
    }
}