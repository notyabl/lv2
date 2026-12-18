using System;
using System.Runtime.CompilerServices;
using static System.Math;


namespace ПИ32_Семенов_NUM4.NeuroNet
{
    class Neuron
    {
        private NeuronType type;
        private double[] weights; // weights[0] — порог (bias), далее веса входов
        private double[] inputs;

        private double output;
        private double derivative;

        // private double a = 0.01d;

        public double[] Weights { get => weights; set => weights = value; }
        public double[] Inputs { get => inputs; set => inputs = value; }
        public double Output { get => output; }
        public double Derivative { get => derivative; }

        public Neuron(double[] memoryWeights, NeuronType typeNeuron)
        {
            type = typeNeuron;
            weights = memoryWeights;
        }

        public void Activator(double[] i)
        {
            inputs = i; // передача вектора входного сигнала в массив входных данных нейрона

            double sum = weights[0]; // инициализация суммой порога 

            // Цикл вычисления индуцированного поля нейрона (линейные преобразования входных сигналов)
            for (int j = 0; j < inputs.Length; j++)
            {
                sum += inputs[j] * weights[j + 1];
            }
            switch (type)
            {
                case NeuronType.Hidden:
                    Logistic(sum);
                    break;
                case NeuronType.Output:
                    double clamped = sum < -45.0 ? -45.0 : (sum > 45.0 ? 45.0 : sum);
                    output = Exp(clamped); // числитель Softmax
                    break;
            }
        }
        // Константы для защиты от переполнения экспоненты
        // Константы — встраиваются в машинный код, не занимают память
        private const double LOGISTIC_MIN = -45.0;
        private const double LOGISTIC_MAX = 45.0;

        // Метод ничего не возвращает и не создаёт локальных переменных.
        // Результат пишется напрямую в поля класса output и derivative,
        // которые создаются один раз при инициализации нейрона.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Logistic(double sum)
        {
            // Безветвленное ограничение диапазона
            sum = Math.Max(LOGISTIC_MIN, Math.Min(LOGISTIC_MAX, sum));

            // Результат сразу в поле output — локальная переменная y не создаётся
            output = 1.0 / (1.0 + Math.Exp(-sum));

            // Производная сразу в поле derivative — локальная переменная deriv не создаётся
            derivative = output * (1.0 - output);
        }
    }
}
