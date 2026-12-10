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

namespace TencentCloud.Workbuddyenterprise.V20260709.Models
{
    using System.Collections.Generic;

    public class ModifyAgentMemoryEvolutionChangeResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 修正后的该条变更
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Change")]
        public MemoryEvolutionChange Change{ get; set; }

        /// <summary>
        /// 修正后这一轮仍未确认的冲突组数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnconfirmedConflictGroupCount")]
        public long? UnconfirmedConflictGroupCount{ get; set; }

        /// <summary>
        /// 修正后这一轮被单条驳回的变更数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RejectedChangeCount")]
        public long? RejectedChangeCount{ get; set; }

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
            this.SetParamObj(map, prefix + "Change.", this.Change);
            this.SetParamSimple(map, prefix + "UnconfirmedConflictGroupCount", this.UnconfirmedConflictGroupCount);
            this.SetParamSimple(map, prefix + "RejectedChangeCount", this.RejectedChangeCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

