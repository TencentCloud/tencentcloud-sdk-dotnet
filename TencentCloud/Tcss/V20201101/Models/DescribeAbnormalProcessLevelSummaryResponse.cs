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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class DescribeAbnormalProcessLevelSummaryResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 异常进程高危待处理事件数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLevelEventCount")]
        public long? HighLevelEventCount{ get; set; }

        /// <summary>
        /// 异常进程中危待处理事件数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediumLevelEventCount")]
        public long? MediumLevelEventCount{ get; set; }

        /// <summary>
        /// 异常进程低危待处理事件数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowLevelEventCount")]
        public long? LowLevelEventCount{ get; set; }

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
            this.SetParamSimple(map, prefix + "HighLevelEventCount", this.HighLevelEventCount);
            this.SetParamSimple(map, prefix + "MediumLevelEventCount", this.MediumLevelEventCount);
            this.SetParamSimple(map, prefix + "LowLevelEventCount", this.LowLevelEventCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

