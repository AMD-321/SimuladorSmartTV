using System;

namespace SimuladorSmartTV
{
    public class SmartTV
    {

        private string _marca;
        private int _pulgadas;
        private bool _encendido;
        private int _canalActual;
        private int _volumen;
        private bool _esPremium;


        public SmartTV(string marca, int pulgadas, bool esPremium)
        {
            Marca = marca;
            Pulgadas = pulgadas;
            EsPremium = esPremium;

            Encendido = false;
            CanalActual = 1;
            Volumen = 0;
        }

        public string Marca
        {
            get { return _marca; }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _marca = value;
                }
                else
                {
                    _marca = "Generica";
                }
            }
        }


        public int Pulgadas
        {
            get { return _pulgadas; }

            set
            {
                if (value > 0)
                {
                    _pulgadas = value;
                }
                else
                {
                    _pulgadas = 32;
                }
            }
        }


        public bool Encendido
        {
            get { return _encendido; }

            set
            {
                _encendido = value;
            }
        }


        public int CanalActual
        {
            get { return _canalActual; }

            set
            {
                int canalMaximo;

                if (EsPremium)
                {
                    canalMaximo = 500;
                }
                else
                {
                    canalMaximo = 100;
                }

                if (value < 1)
                {
                    _canalActual = 1;
                }
                else if (value > canalMaximo)
                {
                    _canalActual = canalMaximo;
                }
                else
                {
                    _canalActual = value;
                }
            }
        }


        public int Volumen
        {
            get { return _volumen; }

            set
            {
                if (value < 0)
                {
                    _volumen = 0;
                }
                else if (value > 100)
                {
                    _volumen = 100;
                }
                else
                {
                    _volumen = value;
                }
            }
        }


        public bool EsPremium
        {
            get { return _esPremium; }

            set
            {
                _esPremium = value;
            }
        }

        public string CodigoConfig
        {
            get
            {
                string tipo;

                if (EsPremium)
                {
                    tipo = "PREM";
                }
                else
                {
                    tipo = "STD";
                }

                return $"{Marca.ToUpper()}-{Pulgadas}-{tipo}";
            }
        }
        public string Power()
        {
            Encendido = !Encendido;

            if (Encendido)
            {
                return "TV encendida";
            }
            else
            {
                return "TV apagada";
            }
        }

        public string CambiarCanal() => CambiarCanal(CanalActual + 1);

        public string CambiarCanal(int canal)
        {
            if (!Encendido)
            {
                return "La TV esta apagada";
            }

            CanalActual = canal;

            return $"Canal actual: {CanalActual}";
        }

        public string RegularVolumen(bool subir)
        {
            if (!Encendido)
            {
                return "La TV esta apagada";
            }

            if (subir)
            {
                Volumen += 2;
            }
            else
            {
                Volumen -= 2;
            }

            if (Volumen == 0)
            {
                return "MUTE";
            }

            return $"Volumen actual: {Volumen}";
        }
    }
}