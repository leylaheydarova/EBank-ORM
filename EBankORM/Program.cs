using EBankORM.Contexts;
using EBankORM.Models;

EBankDbContext context = new EBankDbContext();
string Create(string name, string description)
{
    var type = new CreditType()
    {
        Name = name,
        Description = description
    };
    context.Add(type);
    var saveCount = context.SaveChanges();
    if (saveCount == 0) return "Adding failed";
    return "Added successfully!";
}

CreditType GetById(int id)
{
    var query = context.CreditTypes.AsQueryable();
    var type = query.FirstOrDefault(c => c.Id == id);
    if (type is null) throw new Exception("Not found!");
    return type;
}

string Delete(int id)
{
    var type = GetById(id);
    context.CreditTypes.Remove(type);
    var saveCount = context.SaveChanges();
    if (saveCount == 0) return "Deleting failed";
    return "Deleted successfully!";
}

List<CreditType> GetAll(int page, int size)
{
    var query = context.CreditTypes.Skip(page * size).Take(size).AsQueryable();
    return query.ToList();
}

Console.WriteLine(Create("ipoteka", "dasinmaz emlak ipotekasi"));
//Create
//Delete
//GetAll 
//GetById
//Update