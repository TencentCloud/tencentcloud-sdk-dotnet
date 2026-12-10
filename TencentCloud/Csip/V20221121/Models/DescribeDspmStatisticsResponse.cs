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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeDspmStatisticsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>资产统计信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetCount")]
        public DspmAssetCount AssetCount{ get; set; }

        /// <summary>
        /// <p>访问Ip统计信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpCount")]
        public DspmIpCount IpCount{ get; set; }

        /// <summary>
        /// <p>用户账号统计信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserCount")]
        public DspmAccountCount UserCount{ get; set; }

        /// <summary>
        /// <p>风险统计信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskCount")]
        public DspmRiskCount RiskCount{ get; set; }

        /// <summary>
        /// <p>资产安全分析统计信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalyseAssetStatusCount")]
        public DspmSecurityAnalyseStatusCount AnalyseAssetStatusCount{ get; set; }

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
            this.SetParamObj(map, prefix + "AssetCount.", this.AssetCount);
            this.SetParamObj(map, prefix + "IpCount.", this.IpCount);
            this.SetParamObj(map, prefix + "UserCount.", this.UserCount);
            this.SetParamObj(map, prefix + "RiskCount.", this.RiskCount);
            this.SetParamObj(map, prefix + "AnalyseAssetStatusCount.", this.AnalyseAssetStatusCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

