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

    public class DescribeLiveDomainPlayInfoListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据时间，格式为yyyy-mm-dd HH:MM:SS。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public string Time{ get; set; }

        /// <summary>
        /// 实时总带宽。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalBandwidth")]
        public float? TotalBandwidth{ get; set; }

        /// <summary>
        /// 实时总流量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalFlux")]
        public float? TotalFlux{ get; set; }

        /// <summary>
        /// 总请求数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalRequest")]
        public ulong? TotalRequest{ get; set; }

        /// <summary>
        /// 实时总连接数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalOnline")]
        public ulong? TotalOnline{ get; set; }

        /// <summary>
        /// 分域名的数据情况。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainInfoList")]
        public DomainInfoList[] DomainInfoList{ get; set; }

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
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "TotalBandwidth", this.TotalBandwidth);
            this.SetParamSimple(map, prefix + "TotalFlux", this.TotalFlux);
            this.SetParamSimple(map, prefix + "TotalRequest", this.TotalRequest);
            this.SetParamSimple(map, prefix + "TotalOnline", this.TotalOnline);
            this.SetParamArrayObj(map, prefix + "DomainInfoList.", this.DomainInfoList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

