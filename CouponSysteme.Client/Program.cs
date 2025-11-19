using DiscountServer;
using Grpc.Net.Client;
using System.Diagnostics;


const string ServerAddress = "http://localhost:5177";
const int ConcurrencyAttempts = 100;

try
{
    var handler = new HttpClientHandler();

    handler.ServerCertificateCustomValidationCallback =
        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

    using var channel = GrpcChannel.ForAddress(ServerAddress, new GrpcChannelOptions
    {

        HttpClient = new HttpClient(handler)
    });

    var client = new DiscountService.DiscountServiceClient(channel);
    string codeToTest = "";


    Console.WriteLine("--- 1. GENERATION DE CODES ---");

    uint count = 1500;
    uint length = 8;

    Console.WriteLine($"Tentative de génération de {count} codes de longueur {length}...");

    var generateResponse = await client.GenerateCodesAsync(new GenerateRequest { Count = count, Length = length });
    Console.WriteLine($"Résultat : {(generateResponse.Result ? "SUCCÈS" : "ÉCHEC")}");

    if (generateResponse.Result)
    {
        codeToTest = GetFirstCodeFromDatabase();
    }
    else
    {
        Console.WriteLine("La génération a échoué. Arrêt des tests.");
        return;
    }


    Console.WriteLine("\n--- 2. TESTS D'UTILISATION STANDARD ---");


    Console.WriteLine($"A. Utilisation réussie du code {codeToTest}...");
    var resp1 = await client.UseCodeAsync(new UseCodeRequest { Code = codeToTest });
    Console.WriteLine($"Résultat : {resp1.Result} (0: Succès, 1: Inconnu, 2: Déjà utilisé)");


    Console.WriteLine($"B. Tentative d'utilisation (2ème fois)...");
    var resp2 = await client.UseCodeAsync(new UseCodeRequest { Code = codeToTest });
    Console.WriteLine($"Résultat : {resp2.Result}");


    Console.WriteLine("C. Tentative d'utilisation d'un code inconnu...");
    var resp3 = await client.UseCodeAsync(new UseCodeRequest { Code = "NONEXIST" });
    Console.WriteLine($"Résultat : {resp3.Result}");



    Console.WriteLine("\n--- 3. TEST DE CONCURRENCE ET ATOMICITÉ ---");

    uint lengthAtomic = 8;

    var generateRequestAtomic = new GenerateRequest
    {
        Count = 1,
        Length = lengthAtomic
    };

    var generateResponseAtomic = await client.GenerateCodesAsync(generateRequestAtomic);

    string atomicCode = GetFirstUnusedCodeFromDatabase();

    Console.WriteLine($"Lancement de {ConcurrencyAttempts} requêtes simultanées sur le code unique {atomicCode}...");


    var stopwatch = Stopwatch.StartNew();

    var tasks = Enumerable.Range(0, ConcurrencyAttempts).Select(i =>
        client.UseCodeAsync(new UseCodeRequest { Code = atomicCode }).ResponseAsync
    ).ToList();

    var results = await Task.WhenAll(tasks);
    stopwatch.Stop();

    // Analyse des résultats
    int successCount = results.Count(r => r.Result == 0);
    int usedCount = results.Count(r => r.Result == 2);

    Console.WriteLine($"Temps total écoulé : {stopwatch.ElapsedMilliseconds}ms");
    Console.WriteLine($"Succès (Résultat 0) : {successCount} (Attendu : 1)");
    Console.WriteLine($"Échecs (Résultat 2) : {usedCount} (Attendu : {ConcurrencyAttempts - 1})");

    Console.WriteLine("\n--- 4. TEST DE PERSISTANCE ---");
    Console.WriteLine("Veuillez maintenant ARRÊTER le serveur, puis le RELANCER.");
    Console.WriteLine($"Ensuite, réessayez d'utiliser le code {codeToTest} ou {atomicCode} pour vérifier qu'il est toujours 'Déjà utilisé' (Résultat 2).");


}
catch (Exception ex)
{
    Console.WriteLine($"Erreur : {ex.Message}");
    Console.WriteLine("Vérifiez que le serveur est lancé sur la bonne adresse et que le protocole est HTTP (non sécurisé).");
}



static string GetFirstCodeFromDatabase()
{
    return "TEST0001";
}

static string GetFirstUnusedCodeFromDatabase()
{
    return "TESTATOM";
}