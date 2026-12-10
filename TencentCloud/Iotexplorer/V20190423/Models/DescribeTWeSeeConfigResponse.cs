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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class DescribeTWeSeeConfigResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否开启视频摘要
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableSummary")]
        public bool? EnableSummary{ get; set; }

        /// <summary>
        /// 是否开启视频搜索
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableSearch")]
        public bool? EnableSearch{ get; set; }

        /// <summary>
        /// 配置参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public string Config{ get; set; }

        /// <summary>
        /// 摘要配置参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SummaryConfig")]
        public VisionSummaryConfig SummaryConfig{ get; set; }

        /// <summary>
        /// 云存事件 ID 过滤规则配置项
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventIdFilterConfig")]
        public SeeEventIdFilterConfig EventIdFilterConfig{ get; set; }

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
            this.SetParamSimple(map, prefix + "EnableSummary", this.EnableSummary);
            this.SetParamSimple(map, prefix + "EnableSearch", this.EnableSearch);
            this.SetParamSimple(map, prefix + "Config", this.Config);
            this.SetParamObj(map, prefix + "SummaryConfig.", this.SummaryConfig);
            this.SetParamObj(map, prefix + "EventIdFilterConfig.", this.EventIdFilterConfig);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

