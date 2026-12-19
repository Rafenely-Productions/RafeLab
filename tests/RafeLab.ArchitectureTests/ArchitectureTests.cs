using System.Reflection;
using System.Xml.Linq;
using RafeLab.Client;
using RafeLab.Core.Common;

namespace RafeLab.ArchitectureTests;

/// <summary>
/// Pruebas de arquitectura obligatorias desde Fase 1 para validar las fronteras
/// de Clean Architecture y las reglas de UI Foundation en RafeLab.
/// </summary>
public sealed class ArchitectureTests
{
    private const string ProjectPrefix = "RafeLab";

    /// <summary>
    /// Verifica que RafeLab.Core no declare paquetes NuGet externos ni referencias de proyecto.
    /// </summary>
    [Fact]
    public void Core_MustHaveZeroExternalNuGetPackagesAndZeroProjectReferences()
    {
        string csprojPath = GetSourceProjectPath("Core");
        Assert.True(File.Exists(csprojPath), $"Falta el proyecto obligatorio: {csprojPath}");

        XDocument document = XDocument.Load(csprojPath);
        string[] packageReferences = GetPackageReferences(document);
        string[] projectReferences = GetProjectReferences(document);

        Assert.Empty(packageReferences);
        Assert.Empty(projectReferences);
    }

    /// <summary>
    /// Verifica en tiempo de ejecución que el ensamblado RafeLab.Core solo referencie la BCL de .NET,
    /// permitiendo explícitamente la fachada <c>netstandard</c> inyectada en memoria por Coverlet.
    /// </summary>
    [Fact]
    public void CoreAssembly_MustHaveZeroExternalReferences()
    {
        Assembly coreAssembly = typeof(Result).Assembly;
        string[] nonBclReferences = coreAssembly
            .GetReferencedAssemblies()
            .Select(name => name.Name ?? string.Empty)
            .Where(name => !IsAllowedCoreRuntimeAssembly(name))
            .ToArray();

        Assert.True(
            nonBclReferences.Length == 0,
            $"RafeLab.Core solo puede depender de la BCL de .NET (y fachada 'netstandard' de Coverlet). Referencias no permitidas: {string.Join(", ", nonBclReferences)}");
    }

    /// <summary>
    /// Verifica que, si se añaden capas opcionales (Contracts o Application) en iteraciones futuras,
    /// cumplan estrictamente las fronteras de Clean Architecture.
    /// </summary>
    [Fact]
    public void OptionalContractsAndApplication_WhenPresent_MustRespectCleanArchitectureBoundaries()
    {
        string contractsPath = GetSourceProjectPath("Contracts");
        if (File.Exists(contractsPath))
        {
            XDocument contractsDoc = XDocument.Load(contractsPath);
            Assert.Empty(GetPackageReferences(contractsDoc));
            AssertNoForbiddenReferences(
                "Contracts",
                GetProjectReferences(contractsDoc),
                [
                    $"{ProjectPrefix}.Application",
                    $"{ProjectPrefix}.Infrastructure",
                    $"{ProjectPrefix}.Client",
                    $"{ProjectPrefix}.App",
                    "Rafenely.UI.Foundation"
                ]);
        }

        string applicationPath = GetSourceProjectPath("Application");
        if (File.Exists(applicationPath))
        {
            XDocument applicationDoc = XDocument.Load(applicationPath);
            AssertNoForbiddenReferences(
                "Application",
                GetProjectReferences(applicationDoc),
                [
                    $"{ProjectPrefix}.Infrastructure",
                    $"{ProjectPrefix}.Client",
                    $"{ProjectPrefix}.App",
                    "Rafenely.UI.Foundation"
                ]);
        }
    }

    /// <summary>
    /// Verifica que Client apunte a net11.0 (testable con bUnit en Linux CI),
    /// consuma Rafenely.UI.Foundation por ruta relativa, referencie únicamente Core y UI Foundation,
    /// y tenga cero dependencias a Microsoft.Maui.*.
    /// </summary>
    [Fact]
    public void Client_MustTargetNet11_ConsumeUiFoundationByRelativePath_AndHaveZeroMauiDependencies()
    {
        string csprojPath = GetSourceProjectPath("Client");
        Assert.True(File.Exists(csprojPath), $"Falta el proyecto obligatorio: {csprojPath}");

        XDocument document = XDocument.Load(csprojPath);
        string? targetFramework = document
            .Descendants()
            .FirstOrDefault(e => e.Name.LocalName == "TargetFramework")
            ?.Value
            .Trim();

        Assert.Equal("net11.0", targetFramework);

        string? useMaui = document
            .Descendants()
            .FirstOrDefault(e => e.Name.LocalName == "UseMaui")
            ?.Value
            .Trim();

        Assert.False(
            string.Equals(useMaui, "true", StringComparison.OrdinalIgnoreCase),
            "RafeLab.Client no debe activar UseMaui.");

        string[] packageReferences = GetPackageReferences(document);
        AssertNoForbiddenReferences("Client (NuGet)", packageReferences, ["Microsoft.Maui"]);

        string[] projectReferences = GetProjectReferences(document);
        AssertNoForbiddenReferences(
            "Client",
            projectReferences,
            [$"{ProjectPrefix}.Infrastructure", $"{ProjectPrefix}.App"]);

        bool hasCoreRef = projectReferences.Any(reference =>
            reference.Contains($"{ProjectPrefix}.Core.csproj", StringComparison.OrdinalIgnoreCase));
        Assert.True(hasCoreRef, "RafeLab.Client debe referenciar RafeLab.Core.");

        bool hasRelativeUiFoundationRef = projectReferences.Any(reference =>
            reference.Equals("$(RafenelyUiFoundationProject)", StringComparison.Ordinal) ||
            (reference.Contains("Rafenely.UI.Foundation.csproj", StringComparison.OrdinalIgnoreCase) &&
             !Path.IsPathRooted(reference)));

        Assert.True(
            hasRelativeUiFoundationRef,
            "Client debe referenciar Rafenely.UI.Foundation por ruta relativa (../../../Rafenely.UI.Foundation/src/Rafenely.UI.Foundation/Rafenely.UI.Foundation.csproj).");

        Assert.Equal(2, projectReferences.Length);
    }

    /// <summary>
    /// Verifica en tiempo de ejecución que el ensamblado RafeLab.Client no referencie Microsoft.Maui.*.
    /// </summary>
    [Fact]
    public void ClientAssembly_MustNotReferenceMicrosoftMaui()
    {
        Assembly clientAssembly = typeof(RafeLabClientServiceCollectionExtensions).Assembly;
        string[] mauiReferences = clientAssembly
            .GetReferencedAssemblies()
            .Select(name => name.Name ?? string.Empty)
            .Where(name => name.StartsWith("Microsoft.Maui", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        Assert.Empty(mauiReferences);
    }

    /// <summary>
    /// Verifica que no exista ningún MainLayout.razor propio ni archivos o enlaces de Bootstrap en Client o App.
    /// </summary>
    [Fact]
    public void UiProjects_MustNotContainCustomMainLayoutOrBootstrap()
    {
        string repoRoot = FindRepositoryRoot();
        string[] uiFolders =
        [
            Path.Combine(repoRoot, "src", $"{ProjectPrefix}.Client"),
            Path.Combine(repoRoot, "src", $"{ProjectPrefix}.App")
        ];

        foreach (string folder in uiFolders.Where(Directory.Exists))
        {
            string[] forbiddenFiles = Directory
                .EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                .Where(path =>
                    !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) &&
                    !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase))
                .Where(path =>
                {
                    string fileName = Path.GetFileName(path);
                    return fileName.Equals("MainLayout.razor", StringComparison.OrdinalIgnoreCase) ||
                           fileName.Contains("bootstrap", StringComparison.OrdinalIgnoreCase);
                })
                .ToArray();

            Assert.Empty(forbiddenFiles);
        }

        string indexHtmlPath = Path.Combine(repoRoot, "src", $"{ProjectPrefix}.App", "wwwroot", "index.html");
        if (File.Exists(indexHtmlPath))
        {
            string indexHtml = File.ReadAllText(indexHtmlPath);
            Assert.DoesNotContain("bootstrap", indexHtml, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("rafenely-tokens.css", indexHtml, StringComparison.OrdinalIgnoreCase);
        }
    }

    /// <summary>
    /// Verifica que el host MAUI use net11.0-maccatalyst por defecto, mantenga net11.0-android como opt-in,
    /// declare net11.0-windows10.0.19041.0 condicional en Windows y configure los slots de canal RafeChannel.
    /// </summary>
    [Fact]
    public void MauiHost_MustDefaultToMacCatalyst_KeepAndroidOptIn_AndConfigureChannelSlots()
    {
        string csprojPath = GetSourceProjectPath("App");
        Assert.True(File.Exists(csprojPath), $"Falta el proyecto obligatorio: {csprojPath}");

        XDocument document = XDocument.Load(csprojPath);
        XElement[] tfmElements = document
            .Descendants()
            .Where(e => e.Name.LocalName is "TargetFramework" or "TargetFrameworks")
            .ToArray();

        Assert.Contains(tfmElements, e =>
            e.Attribute("Condition") is null &&
            e.Value.Contains("net11.0-maccatalyst", StringComparison.OrdinalIgnoreCase) &&
            !e.Value.Contains("net11.0-android", StringComparison.OrdinalIgnoreCase));

        Assert.Contains(tfmElements, e =>
            (e.Attribute("Condition")?.Value.Contains("IncludeAndroidTarget", StringComparison.Ordinal) ?? false) &&
            e.Value.Contains("net11.0-android", StringComparison.OrdinalIgnoreCase));

        Assert.Contains(tfmElements, e =>
            e.Value.Contains("net11.0-windows10.0.19041.0", StringComparison.OrdinalIgnoreCase));

        XElement[] appIds = document
            .Descendants()
            .Where(e => e.Name.LocalName == "ApplicationId")
            .ToArray();

        Assert.Contains(appIds, e => e.Value.Trim().Equals("com.rafestudios.rafelab", StringComparison.Ordinal));
        Assert.Contains(appIds, e => e.Value.Trim().Equals("com.rafestudios.rafelab.dev", StringComparison.Ordinal));
    }

    private static bool IsAllowedCoreRuntimeAssembly(string assemblyName)
    {
        return assemblyName.Equals("System", StringComparison.Ordinal) ||
               assemblyName.StartsWith("System.", StringComparison.Ordinal) ||
               assemblyName.Equals("mscorlib", StringComparison.Ordinal) ||
               assemblyName.Equals("netstandard", StringComparison.Ordinal);
    }

    private static string[] GetPackageReferences(XDocument document)
    {
        return document
            .Descendants()
            .Where(e => e.Name.LocalName == "PackageReference")
            .Select(e => e.Attribute("Include")?.Value ?? e.Attribute("Update")?.Value ?? "<unknown>")
            .ToArray();
    }

    private static string[] GetProjectReferences(XDocument document)
    {
        return document
            .Descendants()
            .Where(e => e.Name.LocalName == "ProjectReference")
            .Select(e => e.Attribute("Include")?.Value ?? string.Empty)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .ToArray();
    }

    private static void AssertNoForbiddenReferences(string sourceLayer, string[] references, string[] forbiddenTokens)
    {
        string[] violations = references
            .Where(reference => forbiddenTokens.Any(token => reference.Contains(token, StringComparison.OrdinalIgnoreCase)))
            .ToArray();

        Assert.True(
            violations.Length == 0,
            $"Violación de Clean Architecture en {sourceLayer}. Referencias prohibidas encontradas: {string.Join(", ", violations)}");
    }

    private static string GetSourceProjectPath(string layer)
    {
        string repoRoot = FindRepositoryRoot();
        return Path.Combine(repoRoot, "src", $"{ProjectPrefix}.{layer}", $"{ProjectPrefix}.{layer}.csproj");
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "Directory.Build.props")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new InvalidOperationException("No se encontró Directory.Build.props al buscar la raíz del repositorio.");
    }
}
