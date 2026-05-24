namespace Vinahelp.Common.Blazor.Client.Core.Utils
{
    public class AppState
    {
        #region Properties

        public event Action OnUpdateIndicate;

        public bool ShowWarningChangePassword { get; set; } = true;

        #endregion


        #region Methods

        //public void UpdateIndicate()
        //{
        //    //NotifyStateChangedIndicate();

        //    OnUpdateIndicate.Invoke();
        //}

        #endregion



        #region Helper Method

        private void NotifyStateChangedIndicate()
        {
            OnUpdateIndicate.Invoke();
        }

        #endregion
    }
}

