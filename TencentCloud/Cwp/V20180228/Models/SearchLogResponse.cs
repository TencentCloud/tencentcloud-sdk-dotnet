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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class SearchLogResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>匹配检索条件的原始日志的数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public long? Count{ get; set; }

        /// <summary>
        /// <p>透传本次接口返回的Context值，可获取后续更多日志，过期时间1小时</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Context")]
        public string Context{ get; set; }

        /// <summary>
        /// <p>符合检索条件的日志是否已全部返回，如未全部返回可使用Context参数获取后续更多日志</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListOver")]
        public bool? ListOver{ get; set; }

        /// <summary>
        /// <p>返回的是否为统计分析（即SQL）结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Analysis")]
        public bool? Analysis{ get; set; }

        /// <summary>
        /// <p>匹配检索条件的原始日志</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public LogInfo[] Data{ get; set; }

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
            this.SetParamSimple(map, prefix + "Context", this.Context);
            this.SetParamSimple(map, prefix + "ListOver", this.ListOver);
            this.SetParamSimple(map, prefix + "Analysis", this.Analysis);
            this.SetParamArrayObj(map, prefix + "Data.", this.Data);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

