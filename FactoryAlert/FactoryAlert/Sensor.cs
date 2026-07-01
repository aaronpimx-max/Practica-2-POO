namespace FactoryAlert
{
    public class Sensor
    {
        private string _id;
        private string _estado;

        public string Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Estado
        {
            get { return _estado; }
            set { _estado = value; }
        }

        public Sensor(string id)
        {
            Id = id;
            Estado = "Ok";
        }

        public virtual string EvaluarLectura(double valor)
        {
            return $"Sensor {Id} | Lectura: {valor} | Estado: {Estado}";
        }
    }

    public class SensorTemperatura : Sensor
    {
        public double LimiteCritico { get; set; }

        public SensorTemperatura(string id, double limite) 
        : base(id)
        {
            LimiteCritico = limite;
        }

        public override string EvaluarLectura(double valor)
        {
            if (valor > LimiteCritico)
            {
                Estado = "Peligro";
                return $"SENSOR {Id}: TEMPERATURA CRÍTICA  ESTADO: {Estado}".ToUpper();
            }
            return base.EvaluarLectura(valor);
        }
    }

    public class SensorPresion : Sensor
    {
        public List<double> HistorialLecturas { get; set; }

        public SensorPresion(string id) 
        : base(id)
        {
            HistorialLecturas = new List<double>();
        }

        public override string EvaluarLectura(double valor)
        {
            HistorialLecturas.Add(valor);

            if (HistorialLecturas.Count >= 3)
            {
                int i = HistorialLecturas.Count-1;
                if (HistorialLecturas[i] > HistorialLecturas[i-1] && HistorialLecturas[1] > HistorialLecturas[i-2])
                {
                    return $"Sensor {Id}: Tendencia inestable.";
                }
            }
            return $"Sensor {Id} | Lectura: {valor} | Estado: {Estado}";
        }
    } 
}
