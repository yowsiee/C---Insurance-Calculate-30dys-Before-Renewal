namespace WorkflowActivity.Scripting.CalculateBeforeRenewal
{
    using System;

    public class Script1 : ScriptClass90
    {
        protected override void Execute()
        {
            // Try to get token value
            object rawToken = GetTokenValue("RetrieveallPremiumDueDate_PremiumDueDate");

            if (rawToken == null)
            {
                WorkflowApi.TrackError("Token 'RetrieveallPremiumDueDate_PremiumDueDate' is null or not set.");
                return; // Stop script execution
            }

            string tokenValue = rawToken.ToString();

            DateTime premiumDueDate;
            if (!DateTime.TryParse(tokenValue, out premiumDueDate))
            {
                WorkflowApi.TrackError("Token value '{tokenValue}' is not a valid DateTime.");
                return;
            }

            // Subtract 60 days
            DateTime resultDate = premiumDueDate.AddDays(-60);

            // Log result in YYYY-MM-DD format
            WorkflowApi.TrackInformation("60 days before due date: " + resultDate.ToString("yyyy-MM-dd"));

            // Save result to a new token
            SetTokenValue("SixtyDaysBeforePremiumDueDate", resultDate.ToString("yyyy-MM-dd"));
        }
    }
}
