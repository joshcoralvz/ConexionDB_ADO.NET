using PastelcaseApp.Models;
using PastelcaseApp.Repository;

namespace PastelcaseApp.Services;
public class PastelService(PastelRepository pastelRepository) {

  private readonly PastelRepository _pastelRepository = pastelRepository;

  public List<Pastel> FindAll() {
    return _pastelRepository.FindAll();
  }

  public bool ExistOne() {
    return _pastelRepository.ExistOne();
  }
  public int Delete(int id) {
    return _pastelRepository.Delete(id);
  }
  public int Create(string name, string description, int price) {
    return _pastelRepository.Create(name, description, price);
  }

  public int Update(int id, string name, string description, int price) {
    return _pastelRepository.Update(id, name, description, price);
  }
}