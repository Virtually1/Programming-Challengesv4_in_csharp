using System.Runtime.InteropServices;

public class BellmanFordSimulation
{
    // HOW TO TEST IT OUT FIRSTLY IT WILL BE UNDER THIS FORMAT
    // NUMBER OF NODES
    // NUMBER ARCHES _ ARCH ORIGIN,ARCH DESTINATION,WEIGHT
    //1_1,3,2 REPRESENTS A SINGLE ARCH THAT STARTS FROM NODE[1] AND GOES TO NODE[3] WITH A WEIGHT OF 2
    //2_4,1,-4
    //2_4,3,-1
    // MEANS 2 ARCHES THAT START FROM NODE[4] AND GO TO NODE[1] WITH A WEIGHT OF -4 AND TO NODE[3] WITH A WEIGHT OF -1
    public struct node
    {
        public int id;
        public arches[] edges;
    }
    public struct arches
    {
        public int from;
        public int to;
        public int weight;
    }
    public static string graphpath = "C:\\Users\\Virtual\\Documents\\GitHub\\Programming-Challengesv4_in_csharp\\Bellman Ford Simulation #135\\Bellman Ford Simulation #135\\Graph.txt";
    public static int Main()
    {
        
        Random rng1 = new Random();
        int totalnodes = 0;
        int amountofgraphs = 0;
        int archs=-1;
        node[] nod = new node[amountofgraphs];
        int numernodes = rng1.Next(5, 10);
        using (StreamReader sr = new StreamReader(graphpath))
        {
            
            string line;
            totalnodes = int.Parse(sr.ReadLine());
            Array.Resize(ref nod, totalnodes);
            while ((line = sr.ReadLine()) != null)
            {
                string[] part = line.Split("_");
                string[] sets = part[0].Split(',');
                string[] parts = part[1].Split(',');
                if (archs == -1)
                {
                    archs = int.Parse(part[0])-1;
                    nod[int.Parse(parts[0])].edges = new arches[0];
                    Array.Resize(ref nod[int.Parse(parts[0])].edges, archs + 1);
                }
                

                if (parts.Length == 3)
                {
                    int from = int.Parse(parts[0]);
                    int to = int.Parse(parts[1]);
                    int weight = int.Parse(parts[2]);
                    nod[from].id = from;
                    nod[from].edges[archs].from = from;
                    nod[from].edges[archs].to = to;
                    nod[from].edges[archs].weight = weight;
                    Console.WriteLine($"From {archs}  : {from}, To: {to}, Weight: {weight}");
                }
                if(archs!=-1)
                {
                    archs--;
                }
            }
        }
        foreach (node n in nod)
        {
            Console.WriteLine("Node ID: " + n.id);
            if(n.edges==null)
            {
                Console.WriteLine("No edges for this node.");
                continue;
            }
            foreach (arches a in n.edges)
            {
                Console.WriteLine("Edge from: " + a.from + " to: " + a.to + " weight: " + a.weight);
            }
        }
        int[] weightvector = new int[nod.Length];
        System.Array.Fill(weightvector, int.MaxValue);
        weightvector[0] = 0;
        int error = 5;
        bool check = false;
        for (int i = 0; i < nod.Length+error; i++)
        {
            foreach (node n in nod)
            {
                if(n.edges == null)
                {
                    continue;
                }
                if (weightvector[n.id] == int.MaxValue)
                {
                    continue;
                }
                foreach (arches a in n.edges)
                {
                    if (weightvector[a.to] > weightvector[a.from] + a.weight)
                    {
                        check = true;
                        if(weightvector[a.from] != int.MaxValue)
                        {
                            weightvector[a.to] = weightvector[a.from] + a.weight;
                        }

                    }
                }
                
            }
            if (check == false)
            {
                error--;
                check = false;
            }
            else
            {
                check = false;
                error++;
            }
            Console.WriteLine("Iteration: " + i + ": " + string.Join(", ", weightvector.Select(w => w == int.MaxValue ? "∞" : w.ToString())));
            Console.ReadKey();
            Console.Clear();
        }
        return 0;
    }
}