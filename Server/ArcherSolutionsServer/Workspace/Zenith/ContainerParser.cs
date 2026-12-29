using ArcherSolutionsServer.Misc.Extensions;
using System.Diagnostics;
using System.Drawing;
using System.Text.RegularExpressions;

namespace ArcherSolutionsServer.Workspace.Zenith
{
    public static partial class ContainerParser
    {
        private static readonly string[] CommonContainerPatterns = [@"^([a-zA-Z]){3,4}(\d*)$", @"^\d*$", @"^([a-zA-Z ]+)$", @"^([a-zA-Z]+)(\d*)-?([ND]+)?$"];
        private static readonly string[] AlternateContainerPatterns = [@"^([a-zA-Z]+)(\d*)$"];
        private static readonly string[] ListOfPossibleOwners = ["BYD", "IMA", "TEF", "BIO", "BL", "IMG", "BWI", "ADJMI", "LPR", "PLU", "RAIN"];

        /// <summary>
        /// Attempts to form multiple containers from a given string, optionally treats them to only return those that match known container patterns.
        /// </summary>
        /// <param name="text"></param>
        /// <param name="separators"></param>
        /// <param name="treatContainers"></param>
        /// <returns></returns>
        public static IList<PendingContainer> ParseMultipleFromText(string text, string[] separators, bool treatContainers = false)
        {
            var pendingContainers = new List<PendingContainer>();
            var lines = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                var pendingContainer = ParseSingleFromText(line);
                if (pendingContainer != null && !pendingContainers.Any(x => x.Receipt == pendingContainer.Receipt))
                {
                    pendingContainers.Add(pendingContainer);
                }
            }
            if (treatContainers)
            {
                Debug.WriteLine(string.Join(", ", pendingContainers.Select(x => x.Receipt).ToList()));
                var validReceipts = FindAndTreatReceiptMatches([.. pendingContainers.Select(x => x.Receipt)]);
                Debug.WriteLine(string.Join(", ", validReceipts));
                pendingContainers = [.. pendingContainers.Where(x => validReceipts?.Contains(x.Receipt) ?? false)];
            }
            return pendingContainers;
        }
        /// <summary>
        /// Attempts to form a container from a given string.
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static PendingContainer? ParseSingleFromText(string text)
        {
            var pendingContainer = new PendingContainer();
            var containerId = ContainerIdRegex().Match(text);

            if (containerId.Success)
            {
                Debug.WriteLine($"Found container id: {containerId.Groups[3].Value.Trim()}");
                pendingContainer.Receipt = containerId.Groups[3].Value.Trim();
            }
            var owner = OwnerRegex().Match(text);

            if (owner.Success)
            {
                Debug.WriteLine("Found owner");
                var ownerValue = owner.Groups[3].Value.Trim().ToUpper();
                if (ListOfPossibleOwners.Contains(ownerValue))
                {
                    pendingContainer.Owner = ownerValue;
                }
                else
                {
                    pendingContainer.Owner = FigureInvalidOwnerOut(ownerValue);
                }
            }

            var release = ReleaseRegex().Match(text);

            if (release.Success)
            {
                Debug.WriteLine("Found release");
                pendingContainer.Releases.Add(release.Groups[3].Value.Trim());
            }

            if (string.IsNullOrWhiteSpace(pendingContainer.Receipt) ||
                string.IsNullOrWhiteSpace(pendingContainer.Owner) ||
                pendingContainer.Releases.Count == 0)
            {
                Debug.WriteLine($"Container: {pendingContainer.Receipt}, owner: {pendingContainer.Owner}, releases: {string.Join(", ", pendingContainer.Releases)} failed matches for line:\n{text}");
                return null;
            }

            return pendingContainer;
        }

        private static string TreatReceiptId(string receipt)
        {
            var stringnumbers = receipt.StripStringsFromNumber().ToString();
            return $"{receipt.Substring(0, 4)}{stringnumbers}";
        }

        private static string FigureInvalidOwnerOut(string owner)
        {
            foreach (var possibleOwner in ListOfPossibleOwners)
            {
                var cosineSimilarity = StringExtensions.CosineSimilarity(owner, possibleOwner);
                if (cosineSimilarity > 0.90)
                    return possibleOwner;
            }
            return string.Empty;
        }

        private static List<string>? FindAndTreatReceiptMatches(List<string> receiptIdCollection)
        {
            var validReceipts = new List<string>();
            foreach (var pattern in CommonContainerPatterns)
            {
                foreach (var receipt in receiptIdCollection)
                {
                    var regex = new Regex(pattern);
                    var matchingReceipt = regex.Match(receipt);

                    if (matchingReceipt.Success)
                        validReceipts.Add(receipt);
                }
            }
            foreach (var altPattern in AlternateContainerPatterns)
            {
                foreach (var receipt in receiptIdCollection)
                {
                    var regex = new Regex(altPattern);
                    var matchingReceipt = regex.Match(receipt);

                    if (matchingReceipt.Success)
                        validReceipts.Add(receipt);
                }
            }


            return validReceipts;

        }

        [GeneratedRegex(@"(Owner(:))(\s*\d*[a-zA-Z-]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
        private static partial Regex OwnerRegex();
        [GeneratedRegex(@"(Release(:))(\s*\d*[a-zA-Z0-9-]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
        private static partial Regex ReleaseRegex();
        [GeneratedRegex(@"(Receipt(:))(\s*\d*[a-zA-Z0-9-]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
        private static partial Regex ContainerIdRegex();
    }
}
