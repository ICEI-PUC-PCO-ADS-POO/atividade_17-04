namespace ExerciciosPOO.Exercicio3
{
    public class CastingExemplo
    {
        public int Dividir(int a, float b)
        {
            float resultado = a / b;
            return (int)resultado;
        }

        public string Transformar(object valor)
        {
            try
            {
                return (string)valor;
            }
            catch
            {
                return "Erro ao converter para string";
            }
        }
    }
}