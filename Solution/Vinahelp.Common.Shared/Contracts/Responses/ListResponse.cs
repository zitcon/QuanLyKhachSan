using Newtonsoft.Json;
using System.Collections.Generic;

namespace Vinahelp.Common.Shared.Contracts.Responses
{
    public class ListResponse<T>
        where T : class
    {
        #region Properties

        public ResultResponse Result { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? PageIndex { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? PageSize { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? TotalRecord { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public decimal? TotalMoney { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? TotalPage
        {
            get { return CalcTotalPage(); }
        }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<T> Data { get; set; }

        #endregion


        #region Constructors

        public ListResponse()
        {
            Result = new ResultResponse();
        }

        #endregion


        #region Public Methods

        public void CorrectPageIndex()
        {
            if(PageIndex.HasValue && TotalPage.HasValue)
            {
                if (PageIndex > TotalPage)
                {
                    PageIndex = TotalPage;
                    if (PageIndex == 0)
                    {
                        PageIndex = 1;
                    }
                }
            }               
        }

        #endregion


        #region Helper Methods

        private int? CalcTotalPage()
        {
            if (PageSize.HasValue && TotalRecord.HasValue)
            {
                if (PageSize == 0)
                {
                    return 0;
                }

                int totalPage = TotalRecord.Value / PageSize.Value;
                if (TotalRecord.Value % PageSize.Value > 0)
                {
                    totalPage++;
                }
                return totalPage;
            }
            return null;
               
        }

        #endregion

    }
}

