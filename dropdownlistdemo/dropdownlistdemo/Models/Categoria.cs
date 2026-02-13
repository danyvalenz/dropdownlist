namespace dropdownlistdemo.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        //llave foranea con Sucursal
        public int SucursalId { get; set; }

        //Propiedad de navegacion
        public Sucursal Sucursal { get; set; }

        //Relacion de uno a muchos con Producto
        public List<Producto> Productos { get; set; }
    }
}
