namespace PowerGrid
{
    public class Bateria
    {
        private int _porcentajeCarga;

        public int PorcentajeCarga
        {
            get { return _porcentajeCarga; }
            set
            {
                if (value < 0)
                    _porcentajeCarga = 0;
                else if (value > 100)
                    _porcentajeCarga = 100;
                else
                    _porcentajeCarga = value;
            }
        }

        public Bateria(int porcentajeCarga)
        {
            PorcentajeCarga = porcentajeCarga;
        }

        public virtual string ConsumirEnergia(int puntos)
        {
            PorcentajeCarga -= puntos;
            return $"Carga restante: {PorcentajeCarga}%";
        }
    }

    public class BateriaLitio : Bateria
    {
        private bool ahorroEnergia = false;

        public BateriaLitio(int porcentajeCarga)
        : base(porcentajeCarga)
        {
        }

        public override string ConsumirEnergia(int puntos)
        {
            if (ahorroEnergia)
            {
                puntos /= 2;
                ahorroEnergia = false;
            }

            PorcentajeCarga -= puntos;

            if (PorcentajeCarga == 0)
            {
                ahorroEnergia = true;
                return "Batería agotada. Modo ahorro de energía activado.";
            }

            return $"Batería Litio Carga restante: {PorcentajeCarga}% ";
        }
    }
    public class BateriaSolar : Bateria
    {
        public int EficienciaPanel { get; set; }

        public BateriaSolar(int porcentajeCarga, int eficienciaPanel)
        : base(porcentajeCarga)
        {
            EficienciaPanel = eficienciaPanel;
        }

        public override string ConsumirEnergia(int puntos)
        {
            PorcentajeCarga -= puntos;
            PorcentajeCarga += EficienciaPanel;

            int gastoReal = puntos - EficienciaPanel;
            if (gastoReal < 0)
                gastoReal = 0;
            return $"Batería Solar Gasto neto: {gastoReal}% | Carga restante: {PorcentajeCarga}% ";
        }
    } 
}