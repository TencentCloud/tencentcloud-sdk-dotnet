/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class DescribePlayErrorCodeSumInfoListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 分省份分运营商错误码为2或3或4或5开头的状态码数据信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProIspInfoList")]
        public ProIspPlayCodeDataInfo[] ProIspInfoList{ get; set; }

        /// <summary>
        /// 所有状态码的加和的次数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCodeAll")]
        public ulong? TotalCodeAll{ get; set; }

        /// <summary>
        /// 状态码为4开头的总次数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCode4xx")]
        public ulong? TotalCode4xx{ get; set; }

        /// <summary>
        /// 状态码为5开头的总次数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCode5xx")]
        public ulong? TotalCode5xx{ get; set; }

        /// <summary>
        /// 各状态码的总次数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCodeList")]
        public PlayCodeTotalInfo[] TotalCodeList{ get; set; }

        /// <summary>
        /// 页号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNum")]
        public ulong? PageNum{ get; set; }

        /// <summary>
        /// 每页大小。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public ulong? PageSize{ get; set; }

        /// <summary>
        /// 总页数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalPage")]
        public ulong? TotalPage{ get; set; }

        /// <summary>
        /// 总记录数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalNum")]
        public ulong? TotalNum{ get; set; }

        /// <summary>
        /// 状态码为2开头的总次数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCode2xx")]
        public ulong? TotalCode2xx{ get; set; }

        /// <summary>
        /// 状态码为3开头的总次数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCode3xx")]
        public ulong? TotalCode3xx{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "ProIspInfoList.", this.ProIspInfoList);
            this.SetParamSimple(map, prefix + "TotalCodeAll", this.TotalCodeAll);
            this.SetParamSimple(map, prefix + "TotalCode4xx", this.TotalCode4xx);
            this.SetParamSimple(map, prefix + "TotalCode5xx", this.TotalCode5xx);
            this.SetParamArrayObj(map, prefix + "TotalCodeList.", this.TotalCodeList);
            this.SetParamSimple(map, prefix + "PageNum", this.PageNum);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "TotalPage", this.TotalPage);
            this.SetParamSimple(map, prefix + "TotalNum", this.TotalNum);
            this.SetParamSimple(map, prefix + "TotalCode2xx", this.TotalCode2xx);
            this.SetParamSimple(map, prefix + "TotalCode3xx", this.TotalCode3xx);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

