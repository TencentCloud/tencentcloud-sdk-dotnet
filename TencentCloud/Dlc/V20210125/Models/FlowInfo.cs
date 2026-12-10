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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class FlowInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>流程ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowId")]
        public long? FlowId{ get; set; }

        /// <summary>
        /// <p>流程编码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkFlowCode")]
        public string WorkFlowCode{ get; set; }

        /// <summary>
        /// <p>流程状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FlowId", this.FlowId);
            this.SetParamSimple(map, prefix + "WorkFlowCode", this.WorkFlowCode);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

