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

namespace TencentCloud.Vcube.V20220410.Models
{
    using System.Collections.Generic;

    public class DescribeLicenseListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>临期license数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public ulong? Count{ get; set; }

        /// <summary>
        /// <p>正式license总览统计数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Overview")]
        public Overview Overview{ get; set; }

        /// <summary>
        /// <p>临期license列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseList")]
        public OverviewLicense[] LicenseList{ get; set; }

        /// <summary>
        /// <p>测试license总览统计数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrialOverview")]
        public Overview TrialOverview{ get; set; }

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
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamObj(map, prefix + "Overview.", this.Overview);
            this.SetParamArrayObj(map, prefix + "LicenseList.", this.LicenseList);
            this.SetParamObj(map, prefix + "TrialOverview.", this.TrialOverview);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

