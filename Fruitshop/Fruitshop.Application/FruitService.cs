using Fruitshop.Domain;
using Fruitshop.Infrastructure;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fruitshop.Application
{
    public class FruitService
    {
        FruitRepository _repository = new FruitRepository();

        public IEnumerable<Fruit> GetAllFruits()
        {
            return _repository.LoadAllFruits();
        }

        public bool Delete(int id)
        {
            return _repository.Delete(id);
        }

        public bool Add(Fruit fruit)
        {
            if(fruit.Season == "Winter" && DateTime.Now > DateTime.Parse("12:00:00"))
            {
                throw new InvalidDataException("Winterfruit mag enkel in de voormiddag toegevoegd worden.");
            }
            if (fruit.Season == "Zomer" && DateTime.Now < DateTime.Parse("12:00:00"))
            {
                throw new InvalidDataException("Zomerfruit mag enkel in de namiddag toegevoegd worden.");
            }
            return _repository.Add(fruit);
        }

        public bool Update(Fruit fruit)
        {
            return _repository.Update(fruit);
        }
    }
}
