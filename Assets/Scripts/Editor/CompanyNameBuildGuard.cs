using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public class CompanyAndProductNameChecker : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    // Allowed company names
    private static readonly string[] allowedCompanyNames =
    {
        "VeneraIO",
        "NavidGames"
    };

    // Allowed product names
    private static readonly string[] allowedProductNames =
    {
        "Galaxy War",
        "جنگ کهکشانی"
    };

    static CompanyAndProductNameChecker()
    {
        ValidateNames();
    }

    private static void ValidateNames()
    {
        string currentCompany = PlayerSettings.companyName;
        string currentProduct = PlayerSettings.productName;

        bool companyAllowed = IsAllowed(currentCompany, allowedCompanyNames);
        bool productAllowed = IsAllowed(currentProduct, allowedProductNames);

        if (!companyAllowed || !productAllowed)
        {
            string errorMessage = $"Current Company Name is '{currentCompany}' (allowed: {string.Join(", ", allowedCompanyNames)})\n" +
                                  $"Current Product Name is '{currentProduct}' (allowed: {string.Join(", ", allowedProductNames)})\n\n" +
                                  "Changing these will reset PlayerPrefs and user progress.";

            // Popup dialog
            EditorUtility.DisplayDialog("Name Validation Error", errorMessage, "OK");

            // Console error
            Debug.LogError(errorMessage);
        }
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        string currentCompany = PlayerSettings.companyName;
        string currentProduct = PlayerSettings.productName;

        bool companyAllowed = IsAllowed(currentCompany, allowedCompanyNames);
        bool productAllowed = IsAllowed(currentProduct, allowedProductNames);

        if (!companyAllowed || !productAllowed)
        {
            throw new BuildFailedException(
                $"Build blocked: Company Name is '{currentCompany}' (allowed: {string.Join(", ", allowedCompanyNames)}), " +
                $"Product Name is '{currentProduct}' (allowed: {string.Join(", ", allowedProductNames)}). " +
                $"Refer to CompanyAndProductNameChecker.cs for validation rules."
            );
        }
    }

    private static bool IsAllowed(string value, string[] allowedValues)
    {
        foreach (string allowed in allowedValues)
        {
            if (value == allowed)
                return true;
        }
        return false;
    }
}