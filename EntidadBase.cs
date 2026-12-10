namespace ControlPrestamosVideojuegos
{
    public abstract class EntidadBase
    {
        public int Id { get; protected set; }

        protected EntidadBase(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID debe ser un número positivo.", nameof(id));

            Id = id;
        }

        public abstract string MostrarResumen();

        public override string ToString() => MostrarResumen();
    }
}