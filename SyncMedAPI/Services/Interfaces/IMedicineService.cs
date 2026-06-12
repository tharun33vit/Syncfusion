using SyncMedAPI.Models;

namespace SyncMedAPI.Services.Interfaces;

public interface IMedicineService
{
    (bool, string, List<MedicineDetails>) GetAllMedicines();
    (bool, string, MedicineDetails?) GetMedicineById(int id);
    (bool, string) AddMedicine(MedicineDetails medicine);
    (bool, string) UpdateMedicine(int id, MedicineDetails medicine);
    (bool, string) DeleteMedicine(int id);
    (bool, string, List<MedicineDetails>) GetExpiry();
}
