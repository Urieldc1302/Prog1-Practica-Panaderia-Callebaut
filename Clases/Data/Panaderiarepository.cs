using Panaderia;
using Newtonsoft.Json;

namespace Panaderia.Data;

public class PanaderiaRepository
{
    private readonly string _rutaArchivo;

    public PanaderiaRepository(string rutaArchivo)
    {
        _rutaArchivo = rutaArchivo;
    }

    public List<Pedidos> ObtenerTodos()
    {
        if (!File.Exists(_rutaArchivo))
            return new List<Pedidos>();

        var json = File.ReadAllText(_rutaArchivo);

        if (string.IsNullOrWhiteSpace(json))
            return new List<Pedidos>();

        return JsonConvert.DeserializeObject<List<Pedidos>>(json)
               ?? new List<Pedidos>();
    }

    public void GuardarTodos(List<Pedidos> tickets)
    {
        var json = JsonConvert.SerializeObject(tickets, Formatting.Indented);

        File.WriteAllText(_rutaArchivo, json);
    }
}