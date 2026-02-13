namespace dropdownlistdemo.Models
{
    public class Sucursal
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }

        // Relacion de uno a muchos con Categoria
        public List<Categoria> Categorias { get; set; }
    }
}
