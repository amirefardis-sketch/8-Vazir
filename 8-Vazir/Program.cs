// Amir Malmir - Masale 8 Vazir Ba Zhenetic
class Program
{
    static Random rnd = new Random();
    static int populationSize = 100;
    static int chromosomeLength = 8;
    static double mutationRate = 0.05;
    static int maxGenerations = 10000;

    static void Main()
    {
        List<int[]> population = new List<int[]>();
        for (int i = 0; i < populationSize; i++)
        {
            population.Add(RandomChromosome());
        }

        int[] bestChromosome = null;
        int bestFitness = -1;

        for (int generation = 1; generation <= maxGenerations; generation++)
        {
            int[] fitnesses = new int[populationSize];
            for (int i = 0; i < populationSize; i++)
            {
                fitnesses[i] = Fitness(population[i]);
                if (fitnesses[i] > bestFitness)
                {
                    bestFitness = fitnesses[i];
                    bestChromosome = population[i];
                }
            }
            List<int[]> newPopulation = new List<int[]>();
            newPopulation.Add(bestChromosome);

            while (newPopulation.Count < populationSize)
            {
                int[] parent1 = SelectParent(population, fitnesses);
                int[] parent2 = SelectParent(population, fitnesses);
                int[] child = Crossover(parent1, parent2);
                Mutate(child);
                newPopulation.Add(child);
            }

            population = newPopulation;
        }
        PrintBoard(bestChromosome);
    }

    static int[] RandomChromosome()
    {
        int[] chromosome = new int[chromosomeLength];
        for (int i = 0; i < chromosomeLength; i++)
        {
            chromosome[i] = rnd.Next(0, chromosomeLength);
        }
        return chromosome;
    }

    static int Fitness(int[] chromosome)
    {
        int nonAttacking = 0;
        for (int i = 0; i < chromosomeLength; i++)
        {
            for (int j = i + 1; j < chromosomeLength; j++)
            {
                if (chromosome[i] != chromosome[j] && Math.Abs(chromosome[i] - chromosome[j]) != j - i)
                {
                    nonAttacking++;
                }
            }
        }
        return nonAttacking;
    }

    static int[] SelectParent(List<int[]> population, int[] fitnesses)
    {
        int sum = 0;
        for (int i = 0; i < fitnesses.Length; i++)
        {
            sum += fitnesses[i];
        }

        int threshold = rnd.Next(0, sum + 1);
        int runningSum = 0;
        for (int i = 0; i < population.Count; i++)
        {
            runningSum += fitnesses[i];
            if (runningSum >= threshold)
            {
                return population[i];
            }
        }
        return population[population.Count - 1];
    }

    static int[] Crossover(int[] parent1, int[] parent2)
    {
        int point = rnd.Next(1, chromosomeLength - 1);
        int[] child = new int[chromosomeLength];
        for (int i = 0; i < chromosomeLength; i++)
        {
            child[i] = i < point ? parent1[i] : parent2[i];
        }
        return child;
    }

    static void Mutate(int[] chromosome)
    {
        for (int i = 0; i < chromosomeLength; i++)
        {
            if (rnd.NextDouble() < mutationRate)
            {
                chromosome[i] = rnd.Next(0, chromosomeLength);
            }
        }
    }

    static void PrintBoard(int[] chromosome)
    {
        for (int row = 0; row < chromosomeLength; row++)
        {
            for (int col = 0; col < chromosomeLength; col++)
            {
                if (chromosome[row] == col)
                {
                    Console.Write("Q ");
                }
                else
                {
                    Console.Write(". ");
                }
            }
            Console.WriteLine();
        }
    }
}