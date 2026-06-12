using SyncMedAPI.Data;
using SyncMedAPI.Models;
using SyncMedAPI.Services.Interfaces;

namespace SyncMedAPI.Services;

public class MedicineService : IMedicineService
{
    private readonly AppDbContext _context;

    public MedicineService(AppDbContext context)
    {
        _context = context;
    }

    public (bool, string, List<MedicineDetails>) GetAllMedicines()
    {
        var medicines = _context.Medicines.Where(x => x.IsActive).ToList();

        if (!medicines.Any())
            return (false, "No medicines found", new List<MedicineDetails>());

        return (true, "Medicines fetched successfully", medicines);
    }

    public (bool, string, MedicineDetails?) GetMedicineById(int id)
    {
        var medicine = _context.Medicines.FirstOrDefault(x =>x.MedicineId == id && x.IsActive);

        if (medicine == null)
            return (false, "Medicine not found", null);

        return (true, "Medicine fetched successfully", medicine);
    }

    public (bool, string) AddMedicine(MedicineDetails medicine)
    {
        if (_context.Medicines.Any(m =>m.Name.ToLower() == medicine.Name.ToLower() && m.IsActive))
            return (false, "Medicine already exists");

        if (medicine.ExpiryDate.Date <= DateTime.Now.Date)
            return (false, "Invalid Expiry Date");

        if (medicine.QuantityAvailable <= 0)
            return (false, "Invalid Count");

        if (medicine.UnitPrice <= 0)
            return (false, "Invalid Price");

        medicine.MedicineId = _context.Medicines.Count + 1;
        medicine.IsActive = true;

        _context.Medicines.Add(medicine);

        return (true, "Medicine added successfully");
    }

    public (bool, string) UpdateMedicine(int id, MedicineDetails medicine)
    {
        var existing = _context.Medicines.FirstOrDefault(x => x.MedicineId == id);

        if (existing == null)
            return (false, "Medicine not found");

        if (medicine.ExpiryDate.Date <= DateTime.Now.Date)
            return (false, "Invalid Expiry Date");

        if (medicine.QuantityAvailable <= 0)
            return (false, "Invalid Count");

        if (medicine.UnitPrice <= 0)
            return (false, "Invalid Price");

        existing.Name = medicine.Name;
        existing.Photo = medicine.Photo;
        existing.QuantityAvailable = medicine.QuantityAvailable;
        existing.ExpiryDate = medicine.ExpiryDate;
        existing.UnitPrice = medicine.UnitPrice;

        return (true, "Medicine updated successfully");
    }

    public (bool, string) DeleteMedicine(int id)
    {
        var med = _context.Medicines.FirstOrDefault(x => x.MedicineId == id);

        if (med == null)
            return (false, "Medicine not found");

        med.IsActive = false;

        return (true, "Medicine deleted successfully");
    }

    public (bool, string, List<MedicineDetails>) GetExpiry()
    {
        var expired = _context.Medicines
            .Where(m => m.ExpiryDate < DateTime.Now && m.IsActive)
            .ToList();

        if (!expired.Any())
            return (false, "No expired medicines", new List<MedicineDetails>());

        return (true, "Expired medicines fetched successfully", expired);
    }
}
